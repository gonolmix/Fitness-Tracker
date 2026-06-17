using Fitness_Tracker.Core.enums;
using Fitness_Tracker.Core.Workout;

namespace Fitness_Tracker.Tests
{
    public class PolymorphismTests
    {
        [Fact]
        public void CardioWorkout_CalculateCalories_ReturnsCorrectValue()
        {
            var duration = TimeSpan.FromMinutes(30);
            var weightKg = 70.0;
            var metValue = 8.0;

            var workout = new CardioWorkout(duration, weightKg, metValue);
            var calories = workout.CalculateCalories();

            var expected = metValue * weightKg * duration.TotalHours;
            Assert.Equal(expected, calories, 1);
        }

        [Fact]
        public void StrengthWorkout_CalculateCalories_ReturnsCorrectValue()
        {
            var duration = TimeSpan.FromMinutes(45);
            var sets = 3;
            var reps = 10;
            var weightKg = 50.0;
            var intensityFactor = 0.03;

            var workout = new StrengthWorkout(duration, sets, reps, weightKg, intensityFactor);
            var calories = workout.CalculateCalories();

            var expected = sets * reps * weightKg * intensityFactor;
            Assert.Equal(expected, calories, 1);
        }

        [Fact]
        public void CardioWorkout_GetMetrics_ReturnsCorrectType()
        {
            var workout = new CardioWorkout(TimeSpan.FromMinutes(30), 70.0, 8.0);
            var metrics = workout.GetMetrics();

            Assert.Equal(WorkoutType.Cardio, metrics.Type);
        }

        [Fact]
        public void StrengthWorkout_GetMetrics_ReturnsCorrectType()
        {
            var workout = new StrengthWorkout(TimeSpan.FromMinutes(45), 3, 10, 50.0, 0.03);
            var metrics = workout.GetMetrics();

            Assert.Equal(WorkoutType.Strength, metrics.Type);
        }

        [Theory]
        [InlineData(60, 70, 8.0, 560.0)]
        [InlineData(30, 80, 6.0, 240.0)]
        [InlineData(45, 65, 10.0, 487.5)]
        public void CardioWorkout_CalculateCalories_MatchesFormula(
            int durationMinutes, double weight, double met, double expectedCalories)
        {
            var workout = new CardioWorkout(TimeSpan.FromMinutes(durationMinutes), weight, met);
            var calories = workout.CalculateCalories();

            Assert.Equal(expectedCalories, calories, 1);
        }

        [Theory]
        [InlineData(3, 10, 50, 0.03, 45.0)]
        [InlineData(4, 12, 60, 0.03, 86.4)]
        [InlineData(5, 8, 40, 0.03, 48.0)]
        public void StrengthWorkout_CalculateCalories_MatchesFormula(
            int sets, int reps, double weight, double factor, double expectedCalories)
        {
            var workout = new StrengthWorkout(TimeSpan.FromMinutes(30), sets, reps, weight, factor);
            var calories = workout.CalculateCalories();

            Assert.Equal(expectedCalories, calories, 1);
        }
    }
}