using Fitness_Tracker.Core.Interfaces;
using Fitness_Tracker.Core.Workout;

namespace Fitness_Tracker.Core.Services
{
    public class WorkoutSessionService
    {
        private readonly IProgressTracker _progressTracker;

        public WorkoutSessionService(IProgressTracker progressTracker)
        {
            _progressTracker = progressTracker;
        }

        public void FinishCardioSession(double weightKg, double metValue, TimeSpan duration)
        {
            _progressTracker.Reset();
            var workout = new CardioWorkout(duration, weightKg, metValue);
            var metrics = workout.GetMetrics();
            _progressTracker.UpdateProgress(metrics.Calories);
        }

        public void FinishStrengthSession(TimeSpan duration, int sets, int reps, double weightKg, double intensityFactor)
        {
            _progressTracker.Reset();
            var workout = new StrengthWorkout(duration, sets, reps, weightKg, intensityFactor);
            var metrics = workout.GetMetrics();
            _progressTracker.UpdateProgress(metrics.Calories);
        }
    }
}
