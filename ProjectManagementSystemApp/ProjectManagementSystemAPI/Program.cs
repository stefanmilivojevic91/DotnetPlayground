using Microsoft.EntityFrameworkCore;
using ProjectManagementSystemAPI.Features.Projects;
using ProjectManagementSystemAPI.Features.Projects.CreateProject;
using ProjectManagementSystemAPI.Features.Users;
using ProjectManagementSystemAPI.Features.Users.CreateUser;
using ProjectManagementSystemAPI.Features.Users.GetUsers;
using ProjectManagementSystemAPI.Infrastructure.Persistence;
using ProjectManagementSystemAPI.SharedKernel;
using ProjectManagementSystemApp.Features.Users.GetUsers;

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

builder.Services.AddScoped<IGetUsersQuery, GetUsersQuery>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();

var app = builder.Build();

var endpoints = app.Services.GetServices<IEndpoint>();

foreach (var endpoint in endpoints)
    endpoint.Map(app);

app.UseHttpsRedirection();

app.Run();
