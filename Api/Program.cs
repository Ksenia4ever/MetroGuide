using MetroGuide.Application.Interfaces;
using MetroGuide.Application.Services;
using MetroGuide.Infrastructure.Data;
using MetroGuide.Infrastructure.Data.Seed;
using MetroGuide.Infrastructure.Identity;
using MetroGuide.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<MetroGuideDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// Identity
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<MetroGuideDbContext>();

// Repositories
builder.Services.AddScoped<IMetroLineRepository, MetroLineRepository>();
builder.Services.AddScoped<IAttractionRepository, AttractionRepository>();
builder.Services.AddScoped<ITourThemeRepository, TourThemeRepository>();
builder.Services.AddScoped<ITourRepository, TourRepository>();

// Services
builder.Services.AddScoped<IMetroLineService, MetroLineService>();
builder.Services.AddScoped<IAttractionService, AttractionService>();
builder.Services.AddScoped<ITourThemeService, TourThemeService>();
builder.Services.AddScoped<ITourService, TourService>();

// Controllers
builder.Services.AddControllers();

// React frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Seed initial database data
using (var scope = app.Services.CreateScope())
{
    var dbContext =
        scope.ServiceProvider.GetRequiredService<MetroGuideDbContext>();

    await DbSeeder.SeedAsync(dbContext);
    await TourSeeder.SeedAsync(dbContext);
}

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseCors("Frontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();