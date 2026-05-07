using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using ProjectManagementAPI.Data;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// =============================================
// 1. DATABASE
// =============================================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// =============================================
// 2. CONTROLLERS + JSON OPTIONS
// =============================================
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

// =============================================
// 3. CORS — Allow frontend origins
// =============================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:3000",
                "http://localhost:3001",
                "http://localhost:5173",
                "http://localhost:4200"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .WithExposedHeaders(
                "X-Total-Count",
                "X-Page-Number",
                "X-Page-Size",
                "X-Total-Pages"
            );
    });
});

// =============================================
// 4. SWAGGER
// =============================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Project Management API",
        Description = "A REST API for managing projects and issues. " +
                      "Built with ASP.NET Core 10 + Entity Framework Core + SQLite.",
        Contact = new OpenApiContact
        {
            Name = "Your Name",
            Email = "your@email.com"
        }
    });

    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

// =============================================
// BUILD
// =============================================
var app = builder.Build();

// =============================================
// MIDDLEWARE PIPELINE — ORDER IS CRITICAL
// =============================================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Project Management API v1");
        options.RoutePrefix = string.Empty;
    });
}

// ✅ CORS first — before everything else
app.UseCors("FrontendPolicy");

// ❌ REMOVED app.UseHttpsRedirection() — it breaks CORS preflight in development

app.UseAuthorization();
app.MapControllers();

// =============================================
// AUTO-APPLY MIGRATIONS ON STARTUP
// =============================================
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.Run();