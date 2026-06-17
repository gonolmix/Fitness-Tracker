using Fitness_Tracker.Core.enums;

namespace Fitness_Tracker.Core.structs
{
    public readonly record struct WorkoutMetrics(
        Guid Id,
        DateTime Date,
        TimeSpan Duration,
        double Calories,
        WorkoutType Type
    );
}
