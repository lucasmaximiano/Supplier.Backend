using FluentValidation;
using Supplier.Application;
using Supplier.Application.DTOs;
using Supplier.Application.Interfaces;
using Supplier.Application.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddOpenApi();

builder.Services.AddScoped<IUsersApplication, UsersApplication>();
builder.Services.AddScoped<IAuthApplication, AuthApplication>();

builder.Services.AddScoped<IValidator<CreateUserRequest>, CreateUserValidator>();
builder.Services.AddScoped<IValidator<AuthRequest>, AuthValidator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();