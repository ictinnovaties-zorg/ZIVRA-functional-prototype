using APITestAplication;
using APITestAplication.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Net.WebSockets;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<WebSocketHandler>();

// Add services to the container
builder.Services.AddControllers();
// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Add WebSocket middleware
app.UseWebSockets();

// Middleware for WebSocket connections
app.Map("/ws", async context =>
{
    // Get the WebSocketHandler via dependency injection
    var webSocketHandler = context.RequestServices.GetRequiredService<WebSocketHandler>();

    if (context.WebSockets.IsWebSocketRequest)
    {
        var socket = await context.WebSockets.AcceptWebSocketAsync();
        // Call the HandleWebSocket method via the injected webSocketHandler
        await webSocketHandler.HandleWebSocket(socket);
    }
    else
    {
        context.Response.StatusCode = 400;
        await context.Response.WriteAsync("Niet ondersteunde WebSocket request.");
    }
});



app.Run();