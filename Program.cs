using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Ensure configuration is available to middleware
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

var app = builder.Build();

// Middleware pipeline (order matters)
app.UseErrorHandling();          // 1. Global error handling
app.UseTokenAuthentication();    // 2. Token-based authentication
app.UseRequestResponseLogging(); // 3. Request/Response logging

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();