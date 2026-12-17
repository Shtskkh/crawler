var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/{id:int}", async (int id) =>
{
    await Task.Delay(10 + id % 90); // Задержка от 10 до 99 мс.

    // Падает каждый 50-ый.
    var result = id % 50 == 0
        ? Results.InternalServerError()
        : Results.Text(new string('*', 4096));

    return result;
});

app.Run("http://localhost:5000");