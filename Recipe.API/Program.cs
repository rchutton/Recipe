using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Recipe.API.DbContexts;
using Recipe.API.Services;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .WriteTo.File("logs/recipeapi.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

var MyAllowAllOrigins = "_myAllowAllOrigins";

builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddControllers(options =>
{
    options.ReturnHttpNotAcceptable = true;
}).AddNewtonsoftJson()
.AddXmlDataContractSerializerFormatters(); 

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<RecipeInfoContext>(
    options => options.UseSqlite(builder.Configuration.GetConnectionString("RecipeInfoDbConnectionString")));

builder.Services.AddScoped<IRecipeRepository, RecipeRepository>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddTransient<LocalMailService>();

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new()
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Authentication:Issuer"],
            ValidAudience = builder.Configuration["Authentication:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Convert.FromBase64String(builder.Configuration["Authentication:SecretForKey"]))
        };
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy(MyAllowAllOrigins,
        policy =>
        {
            policy.WithOrigins(
                "http://localhost:5173",        //vite port
                "http://localhost:3000",        //create react app port
                "http://localhost:3001"         //alternative react app port
                )
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors(MyAllowAllOrigins);

app.UseAuthentication();

app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});


if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var userService = scope.ServiceProvider.GetRequiredService<IUserService>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        // Create admin user if it doesn't exist
        var existingAdmin = await userService.GetUserByUsernameAsync("admin");
        if (existingAdmin == null)
        {
            await userService.CreateUserAsync(
                username: "admin",
                password: "Admin123!",  // Use your desired admin password here
                firstName: "Admin",
                lastName: "User",
                email: "admin@recipeapi.com",
                role: "Admin"
            );
            logger.LogInformation("Admin user created successfully - admin / Admin123!");
        }
        else
        {
            logger.LogInformation("Admin user already exists.");
        }
        
        var existingUser = await userService.GetUserByUsernameAsync("testUser");

        if (existingUser == null)
        {
            await userService.CreateUserAsync(
                username: "testUser",
                password: "TestPassword123",
                firstName: "Test",
                lastName: "User",
                email: "test@example.com",
                role: "User"
            );
            logger.LogInformation("Test user created successfully - testUser / TestPassword123");
        }
        else
        {
            logger.LogInformation("Test user already exists.");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while creating the test user.");
    }
}


app.Run();
