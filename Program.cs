using backend_task.AppData;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

    



builder.Services.AddControllers();


builder.Services.AddDbContext<AppDbContext>(options =>
          options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];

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
        ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
                  ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey ?? ""))
    };
});

builder.Services.AddAuthorization(options =>
{
                     options.AddPolicy("ManagerOnly", policy => policy.RequireRole("MANAGER"));
    options.AddPolicy("SupportOrManager", policy => policy.RequireRole("SUPPORT", "MANAGER"));
});

    
builder.Services.AddEndpointsApiExplorer();


builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Support Ticket API", Version = "v1" });
                 c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
                      Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
                      In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
                             new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                           Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

        


if (app.Environment.IsDevelopment())
{
   
}
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Support Ticket API v1");
                
    c.RoutePrefix = "docs"; 
});

app.UseHttpsRedirection();

using (var scope = app.Services.CreateScope())
{
    var _db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
   
    
                _db.Database.EnsureDeleted();
    _db.Database.EnsureCreated();
}

        
                app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
