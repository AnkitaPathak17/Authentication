using AuthApi.data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificorigin", policy =>
    {
        policy.WithOrigins("https://localhost:7027")
        .AllowAnyMethod()
        .AllowAnyHeader();
    });


});

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<ApplicationDbContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

///identity configraution
builder.Services.AddIdentity<ApplicationUser,IdentityRole>(options =>
{ 
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 1;
    options.Password.RequiredUniqueChars = 0;
    
}).AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

//jwt Configrution
//below are declar which authcation we use 

builder.Services.AddAuthentication(options =>
   {
       options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
       options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

   }).AddJwtBearer(options =>
   {
       options.TokenValidationParameters = new TokenValidationParameters
       {
           ValidateIssuer = false,
           ValidateAudience = false,
           ValidateLifetime = true,
           ValidateIssuerSigningKey = true,
           ValidIssuer = builder.Configuration["jwt:Issuer"],
           ValidAudience = builder.Configuration["jwt:Audience"],
           IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.
           GetBytes(builder.Configuration["jwt:Key"]))
       };
   });



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    //we create swagger here bz by default not define
    // openapi / v1.json" we also use direct in crome
    app.UseSwaggerUI(Option =>
    {
        Option.SwaggerEndpoint("/openapi/v1.json", "AuthApi");
    });
}

app.UseCors("AllowSpecificorigin");
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
