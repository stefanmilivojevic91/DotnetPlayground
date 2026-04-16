using API.Application.Common;
using API.Application.CreateProject;
using API.Application.CreateUser;
using API.Application.GetUsers;
using API.Domain.Repositories;
using API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using ProjectManagementSystemAPI.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString)
);

builder.Services.AddSingleton<IEndpoint, CreateUserEndpoint>();
builder.Services.AddSingleton<IEndpoint, GetUsersEndpoint>();
builder.Services.AddSingleton<IEndpoint, CreateProjectEndpoint>();

builder.Services.AddScoped<CreateUserService>();
builder.Services.AddScoped<CreateProjectService>();
builder.Services.AddScoped<GetUsersService>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IGetUsersQuery, GetUsersQuery>();

var app = builder.Build();

var endpoints = app.Services.GetServices<IEndpoint>();

foreach (var endpoint in endpoints)
    endpoint.Map(app);

app.UseHttpsRedirection();

app.Run();
