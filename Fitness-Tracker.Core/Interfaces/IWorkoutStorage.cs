using Fitness_Tracker.Core.structs;

namespace Fitness_Tracker.Core.Interfaces
{
    public interface IWorkoutStorage
    {
        Task SaveAsync(IEnumerable<WorkoutMetrics> workouts);
        Task<IEnumerable<WorkoutMetrics>> LoadAsync();
    }
}
