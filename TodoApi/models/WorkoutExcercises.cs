using NuGet.Packaging.Signing;

namespace TodoApi.Models;

public class WorkoutExcercises
{
    public int Id { get; set; }
    public int workout_id { get; set; }
    public int excercise_id { get; set; }
    public int order_index { get; set; }
    public DateTime created_at { get; set; }
    public DateTime updated_at { get; set; }
    public DateTime deleted_at { get; set; }
    public bool is_deleted { get; set; }
    public ExcerciseSet[] exercise_sets { get; set; }

}