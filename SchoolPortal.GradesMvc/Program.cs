using Microsoft.EntityFrameworkCore;
using SchoolPortal.GradesMvc.Clients;
using SchoolPortal.GradesMvc.Data;
using SchoolPortal.GradesMvc.Repositories;
using SchoolPortal.GradesMvc.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(10),
                errorNumbersToAdd: null);
        }));


builder.Services.AddScoped<IGradeRepository, GradeRepository>();
builder.Services.AddScoped<IGradeService, GradeService>();

builder.Services.AddHttpClient<IStudentsClient, StudentsClient>(client =>
{
    var baseUrl = builder.Configuration["StudentsService:BaseUrl"]
                  ?? throw new InvalidOperationException("StudentsService:BaseUrl is not configured.");

    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(5);
});



// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

await ApplyDatabaseMigrationsAsync(app);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();


static async Task ApplyDatabaseMigrationsAsync(WebApplication app)
{
    var shouldApplyMigrations = app.Configuration.GetValue<bool>("DatabaseSettings:ApplyMigrationsOnStartup");

    if (!shouldApplyMigrations)
    {
        return;
    }

    using var scope = app.Services.CreateScope();

    var logger = scope.ServiceProvider
        .GetRequiredService<ILoggerFactory>()
        .CreateLogger("DatabaseMigration");

    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    const int maxAttempts = 10;

    for (var attempt = 1; attempt <= maxAttempts; attempt++)
    {
        try
        {
            logger.LogInformation("Applying database migrations. Attempt {Attempt}/{MaxAttempts}", attempt, maxAttempts);

            await dbContext.Database.MigrateAsync();

            logger.LogInformation("Database migrations applied successfully.");
            return;
        }
        catch (Exception exception) when (attempt < maxAttempts)
        {
            logger.LogWarning(
                exception,
                "Database migration failed on attempt {Attempt}/{MaxAttempts}. Retrying in 5 seconds...",
                attempt,
                maxAttempts);

            await Task.Delay(TimeSpan.FromSeconds(5));
        }
    }

    logger.LogError("Database migration failed after {MaxAttempts} attempts.", maxAttempts);
    throw new InvalidOperationException("Database migration failed after multiple attempts.");
}