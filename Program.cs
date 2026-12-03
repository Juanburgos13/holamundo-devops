var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => "Hola Mundo! Mi primera aplicacion con Docker.");

app.Run();