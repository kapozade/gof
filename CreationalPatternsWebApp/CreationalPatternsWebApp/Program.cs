using CreationalPatternsWebApp;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles(); // this line, make index.html default page.
app.UseStaticFiles(); // HTML, CSS, JS files published by this line.

//Logger.Instance.Log("App is begun...");

// endpoint
app.MapPost("/api/shapes/area", (ShapeRequest request) =>
{
    try
    {
        if (string.IsNullOrWhiteSpace(request.ShapeType))
        {
            return Results.BadRequest(new { message = "ShapeType can not be empty..." });
        }

        IShape shape = ShapeFactory.CreateShape(request.ShapeType, request.Value1, request.Value2);
        double area = shape.Area();

        Logger.Instance.Log($"{request.ShapeType} is created. Area = {area}");

        return Results.Ok(new ShapeResponse
        {
            ShapeType = request.ShapeType,
            Area = area,
            Message = "Success..."
        });
    }
    catch (Exception ex)
    {
        Logger.Instance.Log($"Error: {ex.Message}");
        return Results.BadRequest(new { message = ex.Message });
    }
});

app.Run();