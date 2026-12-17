var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var inFlight = 0;
var peak = 0;

app.MapGet("/{id:int}", async (int id) =>
{
    var now = Interlocked.Increment(ref inFlight);
    int seen;

    while (now > (seen = Volatile.Read(ref peak)) && Interlocked.CompareExchange(ref peak, now, seen) != seen)
    {
    }

    try
    {
        await Task.Delay(10 + id % 90); // Задержка от 10 до 99 мс.

        // Падает каждый 50-ый.
        var result = id % 50 == 0
            ? Results.InternalServerError()
            : Results.Text(new string('*', 4096));

        return result;
    }
    finally
    {
        Interlocked.Decrement(ref inFlight);
    }
});

app.MapGet("/peak", () => peak);
app.MapPost("/reset", () => { Interlocked.Exchange(ref peak, 0); });

app.Run("http://localhost:5000");