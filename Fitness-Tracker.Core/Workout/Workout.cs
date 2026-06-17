using Fitness_Tracker.Core.enums;
using Fitness_Tracker.Core.structs;

namespace Fitness_Tracker.Core.Workout
{
    public abstract class Workout
    {
        public Guid Id { get; protected set; } = Guid.NewGuid();
        public DateTime Date { get; protected set; } = DateTime.UtcNow;
        public TimeSpan Duration { get; protected set; }

        protected Workout(TimeSpan duration)
        {
            Duration = duration;
        }

        public abstract double CalculateCalories();

        public WorkoutMetrics GetMetrics()
        {
            return new WorkoutMetrics(Id, Date, Duration, CalculateCalories(), GetTypeOfWorkout());
        }

        protected abstract WorkoutType GetTypeOfWorkout();
    }
}
