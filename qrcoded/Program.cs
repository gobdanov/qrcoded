using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using qrcoded.Classes;
using qrcoded.Services;
using System.Reflection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddSwaggerGen(options =>
{
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename), true);
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader(); 
    });
});

builder.Services.AddDbContext<AppDbContext>(options => options.UseMySql(
                        "server=127.0.1.16;port=3306;database=qrcoded;uid=root;pwd=;",
                        ServerVersion.AutoDetect("server=127.0.1.16;port=3306;database=qrcoded;uid=root;pwd=;")));

builder.Services.AddHttpClient();
builder.Services.AddHostedService<DailyDbUpdateService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    });

}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseCors("AllowAll");

builder.Services.AddAuthorization();

app.MapControllers();

app.Run();
