using ProfileAPI.Interfaces;
using ProfileAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();

// ? Keep Swashbuckle for Swagger UI
builder.Services.AddEndpointsApiExplorer(); // Required by Swashbuckle
builder.Services.AddSwaggerGen();

// Register HTTP client for CatFactService
builder.Services.AddHttpClient<ICatFactService, CatFactService>();

var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // Now you get /swagger UI
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();