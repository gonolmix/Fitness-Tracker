using Fitness_Tracker.Core.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fitness_Tracker.Core.Workout
{
    public class CardioWorkout : Workout
    {
        public double WeightKg { get; }
        public double MetValue { get; }

        public CardioWorkout(TimeSpan duration, double weightKg, double metValue) : base(duration)
        {
            WeightKg = weightKg;
            MetValue = metValue;
        }

        public override double CalculateCalories()
        {
            return MetValue * WeightKg * Duration.TotalHours;
        }

        public double CalculateEstimatedCalories(TimeSpan currentDuration)
        {
            return MetValue * WeightKg * currentDuration.TotalHours;
        }

        protected override WorkoutType GetTypeOfWorkout() => WorkoutType.Cardio;
    }
}
