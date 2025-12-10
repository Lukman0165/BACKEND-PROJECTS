using StringAnalyzerApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<StringAnalysisService>();
builder.Services.AddSingleton<StringStorage>();

var app = builder.Build();

// Enable Swagger in all environments when using IIS Express
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "String Analyzer API V1");
    c.RoutePrefix = string.Empty; // Makes Swagger UI the default page at root
});

app.UseHttpsRedirection();

app.MapControllers();

app.Run();