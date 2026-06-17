using Fitness_Tracker.Core.enums;

namespace Fitness_Tracker.Core.Workout
{
    public class StrengthWorkout : Workout
    {
        public int Sets { get; }
        public int Reps { get; }
        public double WeightKg { get; }
        public double IntensityFactor { get; }

        public StrengthWorkout(TimeSpan duration, int sets, int reps, double weightKg, double intensityFactor) : base(duration)
        {
            Sets = sets;
            Reps = reps;
            WeightKg = weightKg;
            IntensityFactor = intensityFactor;
        }

        public override double CalculateCalories()
        {
            return Sets * Reps * WeightKg * IntensityFactor;
        }

        public double CalculateEstimatedCalories(int currentSets, int currentReps)
        {
            return currentSets * currentReps * WeightKg * IntensityFactor;
        }

        protected override WorkoutType GetTypeOfWorkout() => WorkoutType.Strength;
    }
}
