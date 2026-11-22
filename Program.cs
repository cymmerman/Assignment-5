var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var courses = new List<Course>
{
    new(1, "CMPS150", "Intro to Programming", 3, "Professor Adams", "Computer Science"),
    new(2, "CMPS260", "Data Structures", 4, "Professor Lee", "Computer Science"),
    new(3, "CMPS360", "Web Programming", 3, "Professor Smith", "Computer Science"),
    new(4, "MATH210", "Discrete Mathematics", 3, "Professor Nguyen", "Mathematics"),
    new(5, "NETW220", "Network Fundamentals", 3, "Professor Brown", "Networking"),
    new(6, "CYBR310", "Security Essentials", 3, "Professor Carter", "Cybersecurity")
};
var nextId = courses.Max(c => c.Id) + 1;

app.MapGet("/api/courses", () => Results.Ok(courses));

app.MapGet("/api/courses/{id:int}", (int id) =>
{
    var course = courses.FirstOrDefault(c => c.Id == id);
    return course is null
        ? Results.NotFound(new { error = $"Course {id} was not found." })
        : Results.Ok(course);
});

app.MapGet("/api/courses/department/{department}", (string department) =>
{
    var matches = courses
        .Where(c => c.Department.Equals(department, StringComparison.OrdinalIgnoreCase))
        .OrderBy(c => c.Code)
        .ToList();
    return Results.Ok(matches);
});

app.MapPost("/api/courses", (CourseRequest request) =>
{
    var errors = Validate(request);
    if (errors.Count > 0)
    {
        return Results.BadRequest(new { errors });
    }

    var course = new Course(nextId++, request.Code!.Trim(), request.Title!.Trim(), request.Credits,
        request.Instructor!.Trim(), request.Department!.Trim());
    courses.Add(course);
    return Results.Created($"/api/courses/{course.Id}", course);
});

app.MapPut("/api/courses/{id:int}", (int id, CourseRequest request) =>
{
    var index = courses.FindIndex(c => c.Id == id);
    if (index < 0)
    {
        return Results.NotFound(new { error = $"Course {id} was not found." });
    }

    var errors = Validate(request);
    if (errors.Count > 0)
    {
        return Results.BadRequest(new { errors });
    }

    var updated = new Course(id, request.Code!.Trim(), request.Title!.Trim(), request.Credits,
        request.Instructor!.Trim(), request.Department!.Trim());
    courses[index] = updated;
    return Results.Ok(updated);
});

app.MapDelete("/api/courses/{id:int}", (int id) =>
{
    var removed = courses.RemoveAll(c => c.Id == id);
    return removed == 0
        ? Results.NotFound(new { error = $"Course {id} was not found." })
        : Results.NoContent();
});

app.Run();

static List<string> Validate(CourseRequest request)
{
    var errors = new List<string>();

    if (string.IsNullOrWhiteSpace(request.Code))
    {
        errors.Add("Code is required.");
    }

    if (string.IsNullOrWhiteSpace(request.Title))
    {
        errors.Add("Title is required.");
    }

    if (string.IsNullOrWhiteSpace(request.Instructor))
    {
        errors.Add("Instructor is required.");
    }

    if (string.IsNullOrWhiteSpace(request.Department))
    {
        errors.Add("Department is required.");
    }

    if (request.Credits < 1 || request.Credits > 6)
    {
        errors.Add("Credits must be between 1 and 6.");
    }

    return errors;
}

record Course(int Id, string Code, string Title, int Credits, string Instructor, string Department);

record CourseRequest(string? Code, string? Title, int Credits, string? Instructor, string? Department);
