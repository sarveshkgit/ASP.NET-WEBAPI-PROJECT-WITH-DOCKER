using Amazon.S3;
using StudentManagementApp.Data;
using StudentManagementApp.Data.Repository;
using StudentManagementApp.Models.Interfaces;
using StudentManagementApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddScoped<IDapperDbContext, DapperDbContext>();

builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IStudentInterface, StudentService>();

builder.Services.AddControllers();

// Swagger Configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 1. Load AWS configuration (from appsettings.json, environment variables, etc.)
builder.Services.AddDefaultAWSOptions(builder.Configuration.GetAWSOptions());

// 2. Register the S3 client for Dependency Injection
builder.Services.AddAWSService<IAmazonS3>();

var app = builder.Build();

// Configure the HTTP request pipeline.

// Configure Swagger
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
