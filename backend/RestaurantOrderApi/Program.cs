using Microsoft.EntityFrameworkCore;
using RestaurantOrderApi.Models;
using RestaurantOrderApi.Middleware;
using RestaurantOrderApi.Services;
using RestaurantOrderApi.Repositories;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Security.Claims;
// using RestaurantOrderApi.Services.JWT;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

// JWT Swagger configuration (commented out until JWT is enabled)
builder.Services.AddSwaggerGen(
    // c =>
// {
//     // Add JWT Authentication support in Swagger
//     c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
//     {
//         Name = "Authorization",
//         Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
//         Scheme = "Bearer",
//         BearerFormat = "JWT",
//         In = Microsoft.OpenApi.Models.ParameterLocation.Header,
//         Description = "JWT Authorization header using the Bearer scheme. Example: 'Bearer {token}'"
//     });

//     c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
//     {
//         {
//             new Microsoft.OpenApi.Models.OpenApiSecurityScheme
//             {
//                 Reference = new Microsoft.OpenApi.Models.OpenApiReference
//                 {
//                     Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
//                     Id = "Bearer"
//                 }
//             },
//             new string[] { }
//         }
//     });
// }
);

// Database configuration
builder.Services.AddDbContext<RestaurantDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register repositories
builder.Services.AddScoped<ITableRepository, TableRepository>();

// Register services
builder.Services.AddScoped<ITableService, TableService>();

// CORS configuratie voor frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy
            .WithOrigins("http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials(); // REQUIRED for cookies
    });
});

// Add authentication services
// builder.Services.AddAuthentication(options =>
// {
//     options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//     options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
// })
// .AddJwtBearer(options =>
// {
//     options.Events = new JwtBearerEvents
//     {
//         OnMessageReceived = context =>
//         {
//             // Look for token in cookie first
//             if (context.Request.Cookies.ContainsKey("jwt"))
//             {
//                 context.Token = context.Request.Cookies["jwt"];
//             }
//             return Task.CompletedTask;
//         }
//     };

//     options.TokenValidationParameters = new TokenValidationParameters
//     {
//         ValidateIssuer = true,
//         ValidateAudience = true,
//         ValidateLifetime = true,
//         ValidateIssuerSigningKey = true,
//         ValidIssuer = "RestaurantOrderApi",
//         ValidAudience = "RestaurantOrderApiClient",
//         IssuerSigningKey = new ECDsaSecurityKey(JwtKeyHelper.GetPublicKey()),
//         RoleClaimType = ClaimTypes.Role
//     };
// });


// builder.Services.AddAuthorization();



WebApplication app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Custom middleware (order matters!)
app.UseGlobalErrorHandler();    // 1. Catch all errors first
app.UseCorrelationId();          // 2. Add correlation ID for tracking
app.UseRequestTiming();          // 3. Measure request duration
app.UseRequestLogging();         // 4. Log requests and responses

// CORS moet voor UseAuthorization komen
app.UseCors("AllowReactApp");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Apply migrations and seed initial data
using (IServiceScope scope = app.Services.CreateScope())
{
    RestaurantDbContext context = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();
    
    // Apply pending migrations
    try
    {
        context.Database.Migrate();
    }
    catch (Exception ex)
    {
        // Log migration errors but don't crash the app
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating the database.");
    }
}

// using var ecdsa = ECDsa.Create(ECCurve.NamedCurves.nistP256);

// var privateKey = Convert.ToBase64String(ecdsa.ExportPkcs8PrivateKey());
// var publicKey  = Convert.ToBase64String(ecdsa.ExportSubjectPublicKeyInfo());

// Console.WriteLine("PRIVATE:");
// Console.WriteLine(privateKey);
// Console.WriteLine("PUBLIC:");
// Console.WriteLine(publicKey);


app.Run();

