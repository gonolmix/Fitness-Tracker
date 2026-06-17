using Fitness_Tracker.Core.Interfaces;
using Fitness_Tracker.Core.Services;
using Fitness_Tracker.Core.Workout;
using Microsoft.AspNetCore.Mvc;

namespace WorkoutTracker.App.Controllers
{
    public class WorkoutController : Controller
    {
        private readonly IWorkoutStorage _storage;
        private readonly IProgressTracker _progressTracker;
        private readonly StatisticsService _statisticsService;

        public WorkoutController(
            IWorkoutStorage storage,
            IProgressTracker progressTracker,
            StatisticsService statisticsService)
        {
            _storage = storage;
            _progressTracker = progressTracker;
            _statisticsService = statisticsService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Cardio()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> FinishCardio(double weightKg, double metValue, int durationSeconds)
        {
            var duration = TimeSpan.FromSeconds(durationSeconds);
            var workout = new CardioWorkout(duration, weightKg, metValue);
            var metrics = workout.GetMetrics();

            var existing = await _storage.LoadAsync();
            var updated = existing.Append(metrics);
            await _storage.SaveAsync(updated);

            ViewBag.Duration = duration;
            ViewBag.Calories = metrics.Calories;

            return View("CardioResult");
        }

        public IActionResult Strength()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> FinishStrength(double weightKg, double intensityFactor, int durationSeconds, int sets, int totalReps)
        {
            var duration = TimeSpan.FromSeconds(durationSeconds);
            var workout = new StrengthWorkout(duration, sets, totalReps, weightKg, intensityFactor);
            var metrics = workout.GetMetrics();

            var existing = await _storage.LoadAsync();
            var updated = existing.Append(metrics);
            await _storage.SaveAsync(updated);

            ViewBag.Duration = duration;
            ViewBag.Sets = sets;
            ViewBag.TotalReps = totalReps;
            ViewBag.Calories = metrics.Calories;

            return View("StrengthResult");
        }

        public async Task<IActionResult> History()
        {
            var workouts = await _storage.LoadAsync();
            var statistics = _statisticsService.CalculateStatistics(workouts);

            ViewBag.Workouts = workouts.OrderByDescending(w => w.Date);
            ViewBag.Statistics = statistics;

            return View();
        }
    }
}