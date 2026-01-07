using Grpc.Net.Client;
using GRPCClient;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/SayHello", () =>
    {
        var channel = GrpcChannel.ForAddress("http://localhost:5000");
        var client = new Greeter.GreeterClient(channel);

        var response = client.SayHello(
                new HelloRequest
                {
                    Name = "Tom",
                    Age = "18"
                });
        
        Console.WriteLine($"SayHello Response: {response.Message}");
    })
    .WithName("SayHello");

app.Run();