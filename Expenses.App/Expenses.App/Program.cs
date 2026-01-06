using Expenses.App.Data;
using Expenses.App.Models;
using Expenses.App.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var conn = builder.Configuration.GetConnectionString("Default");

// Add services to the container.*  accès au navigateeur d'afficher les datas de l'API
builder.Services.AddCors(opt => opt.AddPolicy("AllowAll",
    opt => opt.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin()));

//pour gérer l'authentification: ASp netcore utiliser le schéma d'authentification du porteur JWT
//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//        .AddJwtBearer(options =>
//        {
//            options.TokenValidationParameters = new TokenValidationParameters
//            {
//                ValidateIssuer = true,// à mettre à false au cas où j'obtient l'erreur 401
//                ValidateAudience = true,
//                ValidateLifetime = true,
//                ValidateActor = true,
//                ValidateIssuerSigningKey = true,

//                ValidIssuer = "dotenethow.net",
//                ValidAudience = "dotenethow.net",
//                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("your-very-secure-secret-key-32-chars-long"))
//            };
//        }); ;
// pour gérer l'eereur du 401
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = "dotenethow.net",
            ValidAudience = "dotenethow.net",

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("your-very-secure-secret-key-32-chars-long")
            ),

            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddScoped<PasswordHasher<User>>();

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(conn));

builder.Services.AddScoped<ITransactionsService, TransactionsService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

//builder.Services.AddSwaggerGen();

//pour gérer le statut 401 des requêes
// à commenter aussi builder.Services.AddSwaggerGen(); et décommenter celui qui est en bas
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Entrer : Bearer {votre_token}"
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//autoriser les requêtes d'appeler l'API
app.UseCors("AllowAll"); // AllowAll sera mis au niveau du controller des actions avec cette instruction [EnableCors("AllowAll")]

app.UseHttpsRedirection();

//à ajouter pour l'authentification
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
