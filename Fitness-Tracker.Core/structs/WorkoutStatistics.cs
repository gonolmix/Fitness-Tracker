using Fitness_Tracker.Core.enums;

namespace Fitness_Tracker.Core.structs
{
    public readonly record struct WorkoutStatistics(
        TimeSpan TotalDuration,
        double AverageCalories,
        double MaxCalories,
        Dictionary<WorkoutType, double> CaloriesByType
    );
}
