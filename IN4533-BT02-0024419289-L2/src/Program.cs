using Npgsql;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Missing ConnectionStrings:Default");
builder.Services.AddNpgsqlDataSource(connectionString);
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

// GET /api/v1/courses/{courseId}/registrations
app.MapGet("/api/v1/courses/{courseId:int}/registrations", async (int courseId, NpgsqlDataSource db) =>
{
    await using var conn = await db.OpenConnectionAsync();

    if (!await CourseExists(conn, courseId))
        return NotFound($"Course {courseId} does not exist.");

    await using var cmd = new NpgsqlCommand(
        """
        SELECT r.id, r.member_id, m.full_name, r.course_id, r.status
        FROM registrations r
        JOIN members m ON m.id = r.member_id
        WHERE r.course_id = @courseId
        ORDER BY r.id
        """, conn);
    cmd.Parameters.AddWithValue("courseId", courseId);

    var list = new List<RegistrationDto>();
    await using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        list.Add(new RegistrationDto(
            reader.GetInt32(0), reader.GetInt32(1), reader.GetString(2),
            reader.GetInt32(3), reader.GetString(4)));
    }
    return Results.Ok(list);
});

// POST /api/v1/courses/{courseId}/registrations  -> 201 | 400 | 404 | 409
app.MapPost("/api/v1/courses/{courseId:int}/registrations",
    async (int courseId, CreateRegistrationRequest? body, NpgsqlDataSource db, HttpContext http) =>
{
    if (body is null || body.MemberId <= 0)
        return Results.Problem(statusCode: 400, title: "Invalid request",
            detail: "Body must be JSON like {\"memberId\": 5} with memberId > 0.");

    await using var conn = await db.OpenConnectionAsync();

    if (!await CourseExists(conn, courseId))
        return NotFound($"Course {courseId} does not exist.");

    try
    {
        await using var cmd = new NpgsqlCommand(
            """
            INSERT INTO registrations (member_id, course_id)
            VALUES (@memberId, @courseId)
            RETURNING id, status
            """, conn);
        cmd.Parameters.AddWithValue("memberId", body.MemberId);
        cmd.Parameters.AddWithValue("courseId", courseId);

        await using var reader = await cmd.ExecuteReaderAsync();
        await reader.ReadAsync();
        var created = new CreatedRegistrationDto(reader.GetInt32(0), body.MemberId, courseId, reader.GetString(1));
        return Results.Created($"/api/v1/registrations/{created.Id}", created);
    }
    catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
    {
        return Results.Problem(statusCode: 409, title: "Duplicate registration",
            detail: $"Member {body.MemberId} has already registered for course {courseId}.",
            instance: http.Request.Path);
    }
    catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.ForeignKeyViolation)
    {
        return NotFound($"Member {body.MemberId} does not exist.");
    }
});

// PATCH /api/v1/registrations/{id}  body {"status":"confirmed"}  -> 200 | 400 | 404 | 409
app.MapPatch("/api/v1/registrations/{id:int}",
    async (int id, UpdateStatusRequest? body, NpgsqlDataSource db) =>
{
    if (body?.Status != "confirmed")
        return Results.Problem(statusCode: 400, title: "Invalid request",
            detail: "Only {\"status\":\"confirmed\"} is supported.");

    await using var conn = await db.OpenConnectionAsync();

    // Chỉ cho xác nhận khi chưa bị huỷ; một câu UPDATE có điều kiện để tránh race condition.
    await using var cmd = new NpgsqlCommand(
        """
        UPDATE registrations SET status = 'confirmed'
        WHERE id = @id AND status <> 'cancelled'
        RETURNING id, member_id, course_id, status
        """, conn);
    cmd.Parameters.AddWithValue("id", id);

    await using (var reader = await cmd.ExecuteReaderAsync())
    {
        if (await reader.ReadAsync())
            return Results.Ok(new CreatedRegistrationDto(
                reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetString(3)));
    }

    // Không cập nhật được: không tồn tại (404) hay đã huỷ (409)?
    await using var check = new NpgsqlCommand("SELECT 1 FROM registrations WHERE id = @id", conn);
    check.Parameters.AddWithValue("id", id);
    return await check.ExecuteScalarAsync() is null
        ? NotFound($"Registration {id} does not exist.")
        : Results.Problem(statusCode: 409, title: "Registration cancelled",
            detail: $"Registration {id} was cancelled and cannot be confirmed.");
});

// DELETE /api/v1/registrations/{id}  -> 204 | 404   (xoá mềm: status = 'cancelled')
app.MapDelete("/api/v1/registrations/{id:int}", async (int id, NpgsqlDataSource db) =>
{
    await using var conn = await db.OpenConnectionAsync();
    await using var cmd = new NpgsqlCommand(
        "UPDATE registrations SET status = 'cancelled' WHERE id = @id", conn);
    cmd.Parameters.AddWithValue("id", id);

    return await cmd.ExecuteNonQueryAsync() == 0
        ? NotFound($"Registration {id} does not exist.")
        : Results.NoContent();
});

app.Run();

static async Task<bool> CourseExists(NpgsqlConnection conn, int courseId)
{
    await using var cmd = new NpgsqlCommand("SELECT 1 FROM courses WHERE id = @id", conn);
    cmd.Parameters.AddWithValue("id", courseId);
    return await cmd.ExecuteScalarAsync() is not null;
}

static IResult NotFound(string detail) =>
    Results.Problem(statusCode: 404, title: "Not found", detail: detail);

record RegistrationDto(int Id, int MemberId, string MemberName, int CourseId, string Status);
record CreatedRegistrationDto(int Id, int MemberId, int CourseId, string Status);
record CreateRegistrationRequest(int MemberId);
record UpdateStatusRequest(string? Status);
