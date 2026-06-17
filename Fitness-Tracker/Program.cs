using Fitness_Tracker.Core.Interfaces;
using Fitness_Tracker.Core.Services;
using Fitness_Tracker.Infrastructure.Storage;
using Fitness_Tracker.Infrastructure.Tracking;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<IWorkoutStorage>(new JsonWorkoutStorage("workouts.json"));
builder.Services.AddSingleton<IProgressTracker>(new ProgressTracker(500.0));
builder.Services.AddSingleton<StatisticsService>();
builder.Services.AddTransient<WorkoutSessionService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Workout}/{action=Index}/{id?}");

app.Run();