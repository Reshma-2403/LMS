using Microsoft.EntityFrameworkCore;
using LMS.Data;
using LMS.Repositories;
using LMS.Repositories.Interfaces;
using LMS.Services;
using LMS.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();  // Adds MVC controllers
builder.Services.AddEndpointsApiExplorer();  // Enables API exploration
builder.Services.AddSwaggerGen();  // Adds Swagger/OpenAPI documentation

// SQLite Database Configuration
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();

// Register Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();  // Redirects HTTP to HTTPS
app.UseAuthorization();  // Enables authorization middleware
app.MapControllers();  // Maps attribute-routed controllers

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.EnsureCreated();  // EnsureCreated() - Creates database if it doesn't exist
}

app.Run();