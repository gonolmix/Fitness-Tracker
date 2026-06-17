using Fitness_Tracker.Core.Interfaces;
using Fitness_Tracker.Core.structs;
using Fitness_Tracker.Infrastructure.JsonConverter;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Fitness_Tracker.Infrastructure.Storage
{
    public class JsonWorkoutStorage : IWorkoutStorage
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _options;

        public JsonWorkoutStorage(string filePath)
        {
            _filePath = filePath;
            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Converters = { new JsonStringEnumConverter(), new TimeSpanConverter() }
            };
        }

        public async Task SaveAsync(IEnumerable<WorkoutMetrics> workouts)
        {
            var json = JsonSerializer.Serialize(workouts, _options);
            await File.WriteAllTextAsync(_filePath, json);
        }

        public async Task<IEnumerable<WorkoutMetrics>> LoadAsync()
        {
            if (!File.Exists(_filePath))
            {
                return Array.Empty<WorkoutMetrics>();
            }

            var json = await File.ReadAllTextAsync(_filePath);
            return JsonSerializer.Deserialize<IEnumerable<WorkoutMetrics>>(json, _options) ?? Array.Empty<WorkoutMetrics>();
        }
    }
}
