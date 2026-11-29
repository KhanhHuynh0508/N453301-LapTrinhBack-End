using System.Data;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();

var connectionString = builder.Configuration.GetConnectionString("EduHubDb")
    ?? throw new InvalidOperationException("Missing ConnectionStrings:EduHubDb");

builder.Services.AddScoped<NpgsqlDataSource>(_ => NpgsqlDataSource.Create(connectionString));

var app = builder.Build();
app.UseExceptionHandler();

static IResult Problem(HttpContext ctx, int status, string title, string detail, string typeSlug) =>
    Results.Problem(
        type: $"https://eduhub.local/problems/{typeSlug}",
        title: title,
        statusCode: status,
        detail: detail,
        instance: ctx.Request.Path
    );

// 1. Xem danh sách đăng ký của một khóa học
app.MapGet("/api/v1/courses/{courseId:int}/registrations", async (
    int courseId,
    NpgsqlDataSource db,
    HttpContext ctx) =>
{
    if (courseId <= 0)
        return Problem(ctx, StatusCodes.Status400BadRequest, "Bad Request", "courseId must be a positive integer.", "invalid-course-id");

    await using var conn = await db.OpenConnectionAsync();

    await using (var checkCourse = new NpgsqlCommand("SELECT 1 FROM courses WHERE id = @courseId", conn))
    {
        checkCourse.Parameters.AddWithValue("courseId", courseId);
        var exists = await checkCourse.ExecuteScalarAsync();
        if (exists is null)
            return Problem(ctx, StatusCodes.Status404NotFound, "Not Found", $"Course {courseId} does not exist.", "course-not-found");
    }

    var items = new List<RegistrationDto>();
    await using var cmd = new NpgsqlCommand(
        """
        SELECT id, member_id, course_id, status
        FROM registrations
        WHERE course_id = @courseId
        ORDER BY id
        """, conn);
    cmd.Parameters.AddWithValue("courseId", courseId);

    await using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        items.Add(new RegistrationDto(
            reader.GetInt32(0),
            reader.GetInt32(1),
            reader.GetInt32(2),
            reader.GetString(3)
        ));
    }

    return Results.Ok(items);
});

// 2. Tạo đăng ký mới (mặc định status = "pending")
app.MapPost("/api/v1/courses/{courseId:int}/registrations", async (
    int courseId,
    CreateRegistrationRequest body,
    NpgsqlDataSource db,
    HttpContext ctx) =>
{
    if (courseId <= 0 || body.MemberId <= 0)
        return Problem(ctx, StatusCodes.Status400BadRequest, "Bad Request", "courseId and memberId must be positive integers.", "invalid-input");

    await using var conn = await db.OpenConnectionAsync();

    await using (var checkCourse = new NpgsqlCommand("SELECT 1 FROM courses WHERE id = @courseId", conn))
    {
        checkCourse.Parameters.AddWithValue("courseId", courseId);
        if (await checkCourse.ExecuteScalarAsync() is null)
            return Problem(ctx, StatusCodes.Status404NotFound, "Not Found", $"Course {courseId} does not exist.", "course-not-found");
    }

    await using (var checkMember = new NpgsqlCommand("SELECT 1 FROM members WHERE id = @memberId", conn))
    {
        checkMember.Parameters.AddWithValue("memberId", body.MemberId);
        if (await checkMember.ExecuteScalarAsync() is null)
            return Problem(ctx, StatusCodes.Status404NotFound, "Not Found", $"Member {body.MemberId} does not exist.", "member-not-found");
    }

    try
    {
        await using var insertCmd = new NpgsqlCommand(
            """
            INSERT INTO registrations (member_id, course_id, status)
            VALUES (@memberId, @courseId, 'pending')
            RETURNING id, member_id, course_id, status
            """, conn);
        insertCmd.Parameters.AddWithValue("memberId", body.MemberId);
        insertCmd.Parameters.AddWithValue("courseId", courseId);

        await using var reader = await insertCmd.ExecuteReaderAsync();
        await reader.ReadAsync();

        var created = new RegistrationDto(
            reader.GetInt32(0),
            reader.GetInt32(1),
            reader.GetInt32(2),
            reader.GetString(3)
        );

        return Results.Created($"/api/v1/registrations/{created.Id}", created);
    }
    catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
    {
        return Problem(
            ctx,
            StatusCodes.Status409Conflict,
            "Conflict",
            $"Member {body.MemberId} has already registered for course {courseId}.",
            "duplicate-registration"
        );
    }
});

// 3. Cập nhật trạng thái đăng ký (confirmed / cancelled)
app.MapPatch("/api/v1/registrations/{registrationId:int}", async (
    int registrationId,
    UpdateRegistrationStatusRequest body,
    NpgsqlDataSource db,
    HttpContext ctx) =>
{
    var nextStatus = body.Status?.Trim().ToLowerInvariant();
    if (registrationId <= 0 || nextStatus is not ("confirmed" or "cancelled"))
        return Problem(ctx, StatusCodes.Status400BadRequest, "Bad Request", "status must be 'confirmed' or 'cancelled'.", "invalid-status");

    await using var conn = await db.OpenConnectionAsync();

    string? currentStatus;
    await using (var selectCmd = new NpgsqlCommand("SELECT status FROM registrations WHERE id = @id", conn))
    {
        selectCmd.Parameters.AddWithValue("id", registrationId);
        var scalar = await selectCmd.ExecuteScalarAsync();
        if (scalar is null)
            return Problem(ctx, StatusCodes.Status404NotFound, "Not Found", $"Registration {registrationId} does not exist.", "registration-not-found");
        currentStatus = scalar.ToString();
    }

    if (currentStatus == "cancelled" && nextStatus == "confirmed")
        return Problem(ctx, StatusCodes.Status409Conflict, "Conflict", "Cannot confirm a cancelled registration.", "invalid-status-transition");

    await using var updateCmd = new NpgsqlCommand(
        """
        UPDATE registrations
        SET status = @status
        WHERE id = @id
        RETURNING id, member_id, course_id, status
        """, conn);
    updateCmd.Parameters.AddWithValue("id", registrationId);
    updateCmd.Parameters.AddWithValue("status", nextStatus);

    await using var reader = await updateCmd.ExecuteReaderAsync();
    await reader.ReadAsync();

    var updated = new RegistrationDto(
        reader.GetInt32(0),
        reader.GetInt32(1),
        reader.GetInt32(2),
        reader.GetString(3)
    );

    return Results.Ok(updated);
});

app.Run();

record RegistrationDto(int Id, int MemberId, int CourseId, string Status);
record CreateRegistrationRequest(int MemberId);
record UpdateRegistrationStatusRequest(string? Status);