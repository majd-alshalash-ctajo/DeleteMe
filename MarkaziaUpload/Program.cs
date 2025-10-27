using MarkaziaCoreEngin.CoreService;
using MarkaziaCoreEngin.CoreService.Servics;
using MarkaziaUpload.DB;
using MarkaziaUpload.Services;
using Microsoft.OpenApi.Models;
using System;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<DigitalOceanOptions>(
    builder.Configuration.GetSection("DigitalOcean"));

//builder.WebHost.UseUrls("http://0.0.0.0:5000");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Upload Api", Version = "v1" });
});
builder.Services.AddScoped<IUpload, Upload>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("corspolicy", builder =>
        builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseRouting();

// Enable Swagger
app.UseSwagger();

// Put Swagger at the root URL
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Upload API V1");
});

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.UseCors("corspolicy");
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.Run();
