using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuestPDF.Infrastructure;
using QuestPDF.Drawing;
using SIDIENE.Application.Interfaces;
using SIDIENE.Application.Services;
using SIDIENE.Application.Validators;
using SIDIENE.Domain.Interfaces;
using SIDIENE.Infrastructure.Data;
using SIDIENE.Infrastructure.Repositories;
using SIDIENE.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ===== QuestPDF =====
QuestPDF.Settings.License = LicenseType.Community;

// ===== DB =====
var connection = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string no configurada");

builder.Services.AddDbContext<SidiDbContext>(opt => opt.UseSqlServer(connection));

// ===== JWT =====
var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException("Jwt:Secret no configurado");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };

        // Debug: ver por qué falla un token
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = ctx =>
            {
                Console.WriteLine($"[JWT] Falló: {ctx.Exception.Message}");
                return Task.CompletedTask;
            }
        };
    });

// ===== POLICIES (RBAC) =====
builder.Services.AddAuthorization(options =>
{
    // Personal: solo directivo
    options.AddPolicy("SoloDirectivo", p => p.RequireRole("DIRECTIVO"));

    // Estudiantes, tutores: directivo + prefecto
    options.AddPolicy("GestionEscolar", p => p.RequireRole("DIRECTIVO", "PREFECTO"));

    // Expedientes: directivo + prefecto
    options.AddPolicy("AccesoExpedientes", p => p.RequireRole("DIRECTIVO", "PREFECTO"));

    // Incidencias: todos los roles
    options.AddPolicy("PersonalDocente", p => p.RequireRole("DOCENTE", "PREFECTO", "DIRECTIVO", "TRABAJADOR_SOCIAL"));

    // Canalizaciones: ver (todos los que pueden ver), gestionar (solo TS + directivo)
    options.AddPolicy("VerCanalizaciones", p => p.RequireRole("TRABAJADOR_SOCIAL", "PREFECTO", "DIRECTIVO"));
    options.AddPolicy("GestionarCanalizaciones", p => p.RequireRole("TRABAJADOR_SOCIAL", "DIRECTIVO"));
});

// ===== Repositorios =====
builder.Services.AddScoped<IEstudianteRepository, EstudianteRepository>();
builder.Services.AddScoped<IPersonalRepository, PersonalRepository>();
builder.Services.AddScoped<ITutorRepository, TutorRepository>();
builder.Services.AddScoped<IIncidenciaRepository, IncidenciaRepository>();
builder.Services.AddScoped<IExpedienteRepository, ExpedienteRepository>();
builder.Services.AddScoped<ICanalizacionRepository, CanalizacionRepository>();
builder.Services.AddScoped<IMotivoIncidenciaRepository, MotivoIncidenciaRepository>();

// ===== Unit of Work =====
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ===== Servicios =====
builder.Services.AddScoped<IFolioGenerator, FolioGenerator>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IPdfService, PdfService>();
builder.Services.AddScoped<IEstudianteService, EstudianteService>();
builder.Services.AddScoped<IPersonalService, PersonalService>();
builder.Services.AddScoped<ITutorService, TutorService>();
builder.Services.AddScoped<IIncidenciaService, IncidenciaService>();
builder.Services.AddScoped<IExpedienteService, ExpedienteService>();
builder.Services.AddScoped<ICanalizacionService, CanalizacionService>();
builder.Services.AddScoped<IVerificacionService, VerificacionService>();

// ===== FluentValidation =====
builder.Services.AddValidatorsFromAssemblyContaining<CrearPersonalValidator>();

// ===== Controllers + Swagger =====
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddScoped<IPasswordResetTokenRepository, PasswordResetTokenRepository>();
builder.Services.AddScoped<IPasswordRecoveryService, PasswordRecoveryService>();    

// ===== CORS =====
builder.Services.AddCors(o => o.AddPolicy("Dev", p =>
    p.WithOrigins("http://localhost:5173")
     .AllowAnyMethod()
     .AllowAnyHeader()
     .AllowCredentials()));

QuestPDF.Settings.License = LicenseType.Community;

// ===== Registrar fuentes personalizadas =====
var fontsPath = Path.Combine(AppContext.BaseDirectory, "Fonts");

if (Directory.Exists(fontsPath))
{
    foreach (var fontFile in Directory.GetFiles(fontsPath, "*.ttf"))
    {
        using var stream = File.OpenRead(fontFile);
        FontManager.RegisterFontFromStream(stream);
    }
}

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 1. CORS primero (para que los errores también tengan CORS)
app.UseCors("Dev");

// 2. Manejo de excepciones (atrapa todo lo de abajo)
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 3. Logging
app.UseMiddleware<RequestLoggingMiddleware>();

// 4. HTTPS
app.UseHttpsRedirection();

// 5. Autenticación (quién eres)
app.UseAuthentication();

// 6. Autorización (qué puedes hacer)
app.UseAuthorization();

// 7. Controllers
app.MapControllers();

app.Run();