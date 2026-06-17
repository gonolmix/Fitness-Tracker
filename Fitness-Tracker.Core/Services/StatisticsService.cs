using Fitness_Tracker.Core.enums;
using Fitness_Tracker.Core.structs;

namespace Fitness_Tracker.Core.Services
{
    public class StatisticsService
    {
        public WorkoutStatistics CalculateStatistics(IEnumerable<WorkoutMetrics> workouts)
        {
            var metricsList = workouts.ToList();

            if (!metricsList.Any())
            {
                return new WorkoutStatistics(TimeSpan.Zero, 0, 0, new Dictionary<WorkoutType, double>());
            }

            var result = metricsList.Aggregate(
                new
                {
                    TotalDuration = TimeSpan.Zero,
                    SumCalories = 0.0,
                    MaxCalories = 0.0,
                    Count = 0,
                    CaloriesByType = new Dictionary<WorkoutType, double>()
                },
                (acc, m) =>
                {
                    acc.CaloriesByType.TryGetValue(m.Type, out double typeCalories);
                    acc.CaloriesByType[m.Type] = typeCalories + m.Calories;

                    return new
                    {
                        TotalDuration = acc.TotalDuration + m.Duration,
                        SumCalories = acc.SumCalories + m.Calories,
                        MaxCalories = Math.Max(acc.MaxCalories, m.Calories),
                        Count = acc.Count + 1,
                        CaloriesByType = acc.CaloriesByType
                    };
                });

            var averageCalories = result.SumCalories / result.Count;

            return new WorkoutStatistics(
                result.TotalDuration,
                averageCalories,
                result.MaxCalories,
                result.CaloriesByType
            );
        }
    }
}
