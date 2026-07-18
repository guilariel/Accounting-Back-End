using Accounting;
using Accounting.Application.Dtos;
using Accounting.Application.FluentValidation.Validations;
using Accounting.Application.FluentValidation.Validators;
using Accounting.Application.Middlewares;
using Accounting.Application.Services.AccountServices;
using Accounting.Application.Services.LedgerServices;
using Accounting.Application.UseCases;
using Accounting.Application.UseCases.AccountHandlers;
using Accounting.Application.Validators;
using Accounting.Application.Validators.Validations;
using Accounting.Domain;
using Accounting.Infraestructure.EF;
using Accounting.Infraestructure.Repositories;
using AccountingDLL;
using AccountingDLL.DbEntities;
using AccountingDLL.Repositories;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy
                .WithOrigins("http://localhost:5173")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

// Add services to the container.
var jwtSecret = builder.Configuration["Jwt:Secret"];

if (string.IsNullOrWhiteSpace(jwtSecret))
    throw new InvalidOperationException("Jwt:Secret no configurado");

var key = Encoding.UTF8.GetBytes(jwtSecret);

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "miapp",

            ValidateAudience = true,
            ValidAudience = "miapp",

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

builder.Services.Configure<GoogleAuthSettings>(
    builder.Configuration.GetSection("GoogleAuth")
);

//DbContext

// Configurar DbContext manteniendo AddDbContext y AddDbContextFactory.
// Especificamos optionsLifetime = ServiceLifetime.Singleton para que
// DbContextOptions<AccountingDbContext> sea singleton y no cause conflicto
// con IDbContextFactory (registrado como singleton internamente).
builder.Services.AddDbContext<AccountingDbContext>(
    (sp, options) =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")),
    contextLifetime: ServiceLifetime.Scoped,
    optionsLifetime: ServiceLifetime.Singleton
);

builder.Services.AddScoped<DbContext>(sp => sp.GetRequiredService<AccountingDbContext>());

builder.Services.AddDbContextFactory<AccountingDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Repositories and Unit of Work
builder.Services.AddScoped<AccountingUnitOfWork>();
builder.Services.AddScoped<CompanyRepository>();    
builder.Services.AddScoped<UserBranchRepository>();
builder.Services.AddScoped<AccountRepository>();
builder.Services.AddScoped<UserRolesRepository>();
builder.Services.AddScoped<JournalEntriesRepository>();
builder.Services.AddScoped<JournalEntryLinesRepository>();
builder.Services.AddScoped<LedgerRepository>();
builder.Services.AddScoped<BalanceRepository>();
builder.Services.AddScoped<BalanceSnapshotRepository>();
builder.Services.AddScoped<BranchRepository>();

// Identity
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<AccountingDbContext>()
    .AddDefaultTokenProviders();

// MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly)
);

//Handlers

builder.Services.AddTransient<AddUserHandler>();
builder.Services.AddTransient<GetUserByEmailHandler>();
builder.Services.AddTransient<DeleteUserHandler>();

builder.Services.AddTransient<AddCompanyHandler>();
builder.Services.AddTransient<GetCompanyHandler>();
builder.Services.AddTransient<GetCompaniesByBranchesHandler>();
builder.Services.AddTransient<DeleteCompanyHandler>();
builder.Services.AddTransient<UpdateCompanyHandler>();
builder.Services.AddTransient<GetAllCompaniesHandler>();

builder.Services.AddTransient<AddBranchHandler>();
builder.Services.AddTransient<GetBranchHandler>();
builder.Services.AddTransient<GetAllBranchesByCompanyHandler>();
builder.Services.AddTransient<GetBranchesByUserBranchHandler>();
builder.Services.AddTransient<DeleteBranchHandler>();
builder.Services.AddTransient<UpdateBranchHandler>();

builder.Services.AddTransient<AddAccountHandler>();
builder.Services.AddTransient<GetAccountHandler>();
builder.Services.AddTransient<GetCompanyAccountsHandler>();
builder.Services.AddTransient<GetAllAccountsByUserAndBranchesDto>();
builder.Services.AddTransient<DeleteAccountHandler>();
builder.Services.AddTransient<UpdateAccountHandler>();
builder.Services.AddTransient<GetEntryLinesByAccountHandler>();
builder.Services.AddTransient<ChangeFundsAccountHandler>();
builder.Services.AddTransient<GetAccountBalanceHandler>();
builder.Services.AddTransient<GetAllBalancesHandler>();

builder.Services.AddTransient<AddUserBranchHandler>();
builder.Services.AddTransient<GetUserBranchHandler>();
builder.Services.AddTransient<GetUserBranchRoleHandler>();
builder.Services.AddTransient<DeleteUserBranchHandler>();
builder.Services.AddTransient<ChangeRoleHandler>();
builder.Services.AddTransient<AddRoleHandler>();

builder.Services.AddTransient<GetLedgerHandler>();
builder.Services.AddTransient<GetLedgerByDateHandler>();

builder.Services.AddTransient<GetGeneralBalaneBranchHandler>();
builder.Services.AddTransient<GetGeneralBalanceCompanyHandler>();
builder.Services.AddTransient<GetBalancesByBranchesHandler>();

builder.Services.AddTransient<GoogleOAuthHandler>();

//Services

builder.Services.AddScoped<GetServices>();
builder.Services.AddScoped<AccountQueryService>();
builder.Services.AddScoped<MapLedgerServices>();

//Specifications

builder.Services.AddScoped<ISpecification<Account>, AccountSpecification>();
builder.Services.AddScoped<ISpecification<JournalEntryLine>, JournalEntryLinesSpecification>();

// FluentValidation
builder.Services.AddValidatorsFromAssembly(typeof(StringValidation).Assembly);
builder.Services.AddValidatorsFromAssemblyContaining<AddUserCommandValidator>();

// Pipeline
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

// jwt service
builder.Services.AddSingleton<JwtService>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var secret = config["Jwt:Secret"];

    if (string.IsNullOrWhiteSpace(secret))
        throw new InvalidOperationException("Falta configurar Jwt:Secret.");

    return new JwtService(secret);
});

// HttpClient
builder.Services.AddHttpClient();

// Program.cs (antes de AddControllers)
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);

// alternativa que busca en todos los ensamblados cargados
// builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<ExceptionMiddleware>();
app.UseAuthentication();
app.UseCors("AllowFrontend");
app.UseAuthorization();

app.MapControllers();

app.Run();
