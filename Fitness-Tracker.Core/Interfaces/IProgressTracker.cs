
namespace Fitness_Tracker.Core.Interfaces
{
    public interface IProgressTracker
    {
        event EventHandler<double> GoalReached;
        void UpdateProgress(double currentCalories);
        void Reset();
    }
}
