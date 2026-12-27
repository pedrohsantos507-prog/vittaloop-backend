using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using reaproveita_.Data;
using reaproveita_.Interfaces;
using reaproveita_.Security;
using reaproveita_.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. REGISTRO DOS SERVIÇOS
builder.Services.AddScoped<ITokenService, TokenService>();

// Configuração dos controllers
builder.Services.AddControllers();

// Configuração do Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.AddSecurityDefinition(
        "Bearer",
        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
        }
    );
    o.AddSecurityRequirement(
        new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Reference = new Microsoft.OpenApi.Models.OpenApiReference
                    {
                        Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                        Id = "Bearer",
                    },
                },
                Array.Empty<string>()
            },
        }
    );
});

// Padronização das respostas de erro
builder.Services.AddProblemDetails();

// Configuração do CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod();
    });
});

// Recupera a chave secreta armazenada no User Secrets
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("A chave JWT não foi configurada.");

// Configuração da autenticação JWT
builder
    .Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],

            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Convert.FromBase64String(jwtKey)),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
        };
    });

//configuração da autorização
builder.Services.AddAuthorization();

//registro do provedor dinâmico de políticas
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissaoPolicyProvider>();

//registro do manipulador de permissoes
builder.Services.AddSingleton<IAuthorizationHandler, PermissaoAuthorizationHandler>();

//registro do AppDbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("String de conexão não encontrada.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
);

// Construção da aplicação
var app = builder.Build();

// 2. CONFIGURAÇÃO DOS MIDDLEWARES

// Tratamento global de exceções
app.UseExceptionHandler();

// Padronização dos erros HTTP
app.UseStatusCodePages();

// Swagger disponível apenas em desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redirecionamento para HTTPS
if (!app.Environment.IsDevelopment())
    if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

// Configuração do roteamento
app.UseRouting();

// Aplicação da política CORS
app.UseCors("AngularPolicy");

//Autenticação
app.UseAuthentication();

// Autorização
app.UseAuthorization();

// Mapeamento dos controllers
app.MapControllers();

// Inicialização da aplicação
app.Run();
