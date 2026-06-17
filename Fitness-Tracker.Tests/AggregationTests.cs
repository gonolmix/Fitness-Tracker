using Fitness_Tracker.Core.enums;
using Fitness_Tracker.Core.Services;
using Fitness_Tracker.Core.structs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fitness_Tracker.Tests
{
    public class AggregationTests
    {
        [Fact]
        public void CalculateStatistics_EmptyCollection_ReturnsZeroValues()
        {
            var service = new StatisticsService();
            var workouts = Enumerable.Empty<WorkoutMetrics>();

            var stats = service.CalculateStatistics(workouts);

            Assert.Equal(TimeSpan.Zero, stats.TotalDuration);
            Assert.Equal(0, stats.AverageCalories);
            Assert.Equal(0, stats.MaxCalories);
            Assert.Empty(stats.CaloriesByType);
        }

        [Fact]
        public void CalculateStatistics_SingleWorkout_ReturnsCorrectValues()
        {
            var service = new StatisticsService();
            var workout = new WorkoutMetrics(
                Guid.NewGuid(),
                DateTime.UtcNow,
                TimeSpan.FromMinutes(30),
                300.0,
                WorkoutType.Cardio
            );

            var stats = service.CalculateStatistics(new[] { workout });

            Assert.Equal(TimeSpan.FromMinutes(30), stats.TotalDuration);
            Assert.Equal(300.0, stats.AverageCalories);
            Assert.Equal(300.0, stats.MaxCalories);
            Assert.Single(stats.CaloriesByType);
            Assert.Equal(300.0, stats.CaloriesByType[WorkoutType.Cardio]);
        }

        [Fact]
        public void CalculateStatistics_MultipleWorkouts_CalculatesCorrectStatistics()
        {
            var service = new StatisticsService();
            var workouts = new[]
            {
                new WorkoutMetrics(Guid.NewGuid(), DateTime.UtcNow, TimeSpan.FromMinutes(30), 300.0, WorkoutType.Cardio),
                new WorkoutMetrics(Guid.NewGuid(), DateTime.UtcNow, TimeSpan.FromMinutes(45), 450.0, WorkoutType.Cardio),
                new WorkoutMetrics(Guid.NewGuid(), DateTime.UtcNow, TimeSpan.FromMinutes(60), 200.0, WorkoutType.Strength),
                new WorkoutMetrics(Guid.NewGuid(), DateTime.UtcNow, TimeSpan.FromMinutes(20), 150.0, WorkoutType.Strength)
            };

            var stats = service.CalculateStatistics(workouts);

            Assert.Equal(TimeSpan.FromMinutes(155), stats.TotalDuration);
            Assert.Equal(275.0, stats.AverageCalories, 1);
            Assert.Equal(450.0, stats.MaxCalories, 1);

            Assert.Equal(2, stats.CaloriesByType.Count);
            Assert.Equal(750.0, stats.CaloriesByType[WorkoutType.Cardio], 1);
            Assert.Equal(350.0, stats.CaloriesByType[WorkoutType.Strength], 1);
        }

        [Fact]
        public void CalculateStatistics_GroupByType_AccumulatesCorrectly()
        {
            var service = new StatisticsService();
            var workouts = new[]
            {
                new WorkoutMetrics(Guid.NewGuid(), DateTime.UtcNow, TimeSpan.FromMinutes(30), 100.0, WorkoutType.Cardio),
                new WorkoutMetrics(Guid.NewGuid(), DateTime.UtcNow, TimeSpan.FromMinutes(30), 200.0, WorkoutType.Cardio),
                new WorkoutMetrics(Guid.NewGuid(), DateTime.UtcNow, TimeSpan.FromMinutes(30), 300.0, WorkoutType.Cardio)
            };

            var stats = service.CalculateStatistics(workouts);

            Assert.Equal(600.0, stats.CaloriesByType[WorkoutType.Cardio], 1);
        }
    }
}
