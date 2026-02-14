using Microsoft.EntityFrameworkCore;
using RandomQuoteApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Controllers (REST API)
builder.Services.AddControllers();

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS (so React can call the API)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        // For school projects it's often easiest to allow any origin.
        // If you want to lock it down, replace this with .WithOrigins("http://localhost:5173")
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

// EF Core + SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});

var app = builder.Build();

// Apply EF Core migrations automatically on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowReactApp");

app.MapControllers();

app.Run();
