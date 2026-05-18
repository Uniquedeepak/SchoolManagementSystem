using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using SMS.API.Middleware;
using SMS.API.Services;
using SMS.Application.Interfaces;
using SMS.Application.Mapping;
using SMS.Application.Schedular;
using SMS.Application.Services;
using SMS.Domain.Entities.Identity;
using SMS.Infrastructure.Data;
using SMS.Infrastructure.Identity;
using SMS.Infrastructure.Repositories;
using SMS.Infrastructure.Seed;
using SMS.Infrastructure.UnitOfWork;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// ================= DB =================
builder.Services.AddDbContext<SchoolDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// ================= IDENTITY =================
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<SchoolDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = 401;
        return Task.CompletedTask;
    };

    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = 403;
        return Task.CompletedTask;
    };
});

// ================= JWT =================
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// ================= UNIT OF WORK =================
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ================= SERVICES =================
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<ReceiptPdfService>();
builder.Services.AddScoped<DashboardService>();

builder.Services.AddScoped<FeeCollectionService>();
builder.Services.AddScoped<FeeGenerationService>();
builder.Services.AddScoped<FeeRuleEngine>();
builder.Services.AddScoped<FeeCalculationEngine>();
builder.Services.AddScoped<ConcessionEngineService>();
builder.Services.AddScoped<LateFeeEngine>();
builder.Services.AddScoped<StudentService>();
builder.Services.AddScoped<ClassService>();
builder.Services.AddScoped<AcademicSessionService>();
builder.Services.AddScoped<AppSettingService>();

builder.Services.AddHostedService<MonthlyFeeScheduler>();

// ================= IDENTITY WRAPPERS =================
builder.Services.AddScoped<ApplicationUserManager>();
builder.Services.AddScoped<ApplicationRoleManager>();

// ================= Services =================
builder.Services.AddScoped<IStudentService,StudentService>();
builder.Services.AddScoped<IClassService, ClassService>();

// ================= IDENTITY WRAPPERS =================
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// ================= CONTROLLERS =================
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter()
        );
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy
                .AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

// ================= SWAGGER =================
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SMS API",
        Version = "v1"
    });

    // JWT AUTH in Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter: Bearer {your token}"
    });

    // Enabling Bearer token security globally
    //options.AddSecurityRequirement(new OpenApiSecurityRequirement
    //{
    //    {
    //        new OpenApiSecurityScheme
    //        {
    //            Reference = new OpenApiReference
    //            {
    //                Type = ReferenceType.SecurityScheme,
    //                Id = "Bearer"
    //            }
    //        },
    //        new string[] {}
    //    }
    //});
});

var app = builder.Build();

// ================= SEED DATA =================
using (var scope = app.Services.CreateScope())
{
    try
    {
        var services = scope.ServiceProvider;
        await DbSeeder.SeedAsync(services);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Seeding failed: {ex.Message}");
    }
}

// ================= PIPELINE =================
app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseCors("AllowAll"); // Enable CORS globally
app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles();

app.MapControllers();
app.Run();