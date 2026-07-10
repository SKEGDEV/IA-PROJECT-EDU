using IA_API_PROJECT_EDU.Application;
using IA_API_PROJECT_EDU.Middleware;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = ModelValidationHelper.CustomValidationResponse;
    });

builder.Services.AddOpenApi();

builder.Services.AddApplication(connectionString);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await DependencyInjection.InitializeDatabaseAsync(connectionString);

await app.RunAsync();
