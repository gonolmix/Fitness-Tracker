using Fitness_Tracker.Core.Interfaces;

namespace Fitness_Tracker.Infrastructure.Tracking
{
    public class ProgressTracker : IProgressTracker
    {
        private readonly double _targetCalories;
        private bool _goalAlreadyReached;

        public event EventHandler<double> GoalReached;

        public ProgressTracker(double targetCalories)
        {
            _targetCalories = targetCalories;
            _goalAlreadyReached = false;
        }

        public void UpdateProgress(double currentCalories)
        {
            if (currentCalories >= _targetCalories && !_goalAlreadyReached)
            {
                _goalAlreadyReached = true;
                GoalReached?.Invoke(this, currentCalories);
            }
        }

        public void Reset()
        {
            _goalAlreadyReached = false;
        }
    }
}
