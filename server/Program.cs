using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WorkZenApi.Models;
using WorkZenApi.Services;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Threading.Tasks;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

// configuration
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

// Load .env file into environment variables (optional)
var dotEnvPath = Path.Combine(builder.Environment.ContentRootPath, ".env");
if (File.Exists(dotEnvPath))
{
    foreach (var line in File.ReadAllLines(dotEnvPath))
    {
        var l = line.Trim();
        if (string.IsNullOrEmpty(l) || l.StartsWith("#")) continue;
        var idx = l.IndexOf('=');
        if (idx <= 0) continue;
        var envKey = l.Substring(0, idx).Trim();
        var envVal = l.Substring(idx + 1).Trim().Trim('"', '\'');
        Environment.SetEnvironmentVariable(envKey, envVal);
    }
}

// MongoDb settings (prefer env `MONGODB_URL` or env vars MongoDb__ConnectionString/MongoDb__DatabaseName)
var envMongo = Environment.GetEnvironmentVariable("MONGODB_URL") ?? builder.Configuration.GetSection("MongoDb").GetValue<string>("ConnectionString");
var envMongoDbName = Environment.GetEnvironmentVariable("MONGODB_DB") ?? builder.Configuration.GetSection("MongoDb").GetValue<string>("DatabaseName") ?? "WorkZen";

builder.Services.Configure<MongoDbSettings>(opts =>
{
    opts.ConnectionString = envMongo;
    opts.DatabaseName = envMongoDbName;
});

builder.Services.AddSingleton<MongoDbService>();

// JWT
var jwtSection = builder.Configuration.GetSection("Jwt");
var key = Environment.GetEnvironmentVariable("JWT_SECRET") ?? jwtSection.GetValue<string>("Key");
var issuer = jwtSection.GetValue<string>("Issuer");
var audience = jwtSection.GetValue<string>("Audience");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key ?? string.Empty)),
        ValidateIssuerSigningKey = true
    };
});

builder.Services.AddAuthorization();
builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

var client = new MongoClient(envMongo);
var db = client.GetDatabase(envMongoDbName);

try
{
    var collections = db.ListCollectionNames().ToList();
    Console.WriteLine("✅ MongoDB Connected! Collections: " + string.Join(",", collections));
}
catch (Exception ex)
{
    Console.WriteLine("❌ MongoDB Connection Failed: " + ex.Message);
}

// Ensure required collections exist (create if missing)
try
{
    var existing = db.ListCollectionNames().ToList();
    var required = new[] { "users", "departments", "employees", "leaves", "salaries", "attendances" };
    foreach (var name in required)
    {
        if (!existing.Contains(name))
        {
            db.CreateCollection(name);
            Console.WriteLine($"Created missing collection: {name}");
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine("Warning: could not ensure collections: " + ex.Message);
}

app.UseCors();
// Development fallback: echo Origin header for CORS to ensure preflight and credentialed requests succeed
if (app.Environment.IsDevelopment())
{
    app.Use(async (context, next) =>
    {
        var origin = context.Request.Headers["Origin"].ToString();
        if (!string.IsNullOrEmpty(origin))
        {
            context.Response.Headers["Access-Control-Allow-Origin"] = origin;
            context.Response.Headers["Access-Control-Allow-Credentials"] = "true";
            context.Response.Headers["Access-Control-Allow-Headers"] = "Authorization, Content-Type, Accept";
            context.Response.Headers["Access-Control-Allow-Methods"] = "GET, POST, PUT, DELETE, OPTIONS";
        }

        if (string.Equals(context.Request.Method, "OPTIONS", StringComparison.OrdinalIgnoreCase))
        {
            context.Response.StatusCode = 200;
            await context.Response.CompleteAsync();
            return;
        }

        await next();
    });
}
app.UseAuthentication();
app.UseAuthorization();

// serve uploads from root
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "wwwroot")),
    RequestPath = ""
});

app.MapControllers();

// ensure there is an admin user seeded
using (var scope = app.Services.CreateScope())
{
    var mongo = scope.ServiceProvider.GetRequiredService<MongoDbService>();
    var users = mongo.Users;
    try
    {
        var existing = users.Find(_ => true).FirstOrDefault();
        if (existing == null)
        {
            var admin = new User { Name = "admin", Email = "admin@gmail.com", Password = "admin123", Role = "admin" };
            users.InsertOne(admin);
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("Warning: could not seed admin user at startup: " + ex.Message);
    }
}

app.Run("http://localhost:5000");
