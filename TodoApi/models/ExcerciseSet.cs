using NuGet.Packaging.Signing;

namespace TodoApi.Models;

public class ExcerciseSet
{
    public int id { get; set; }
    public int workout_exercise_id { get; set; }
    public int set_number  { get; set; }
    public decimal weight_kg   { get; set; }
    public int  reps  { get; set; }
    public int  rest_time_seconds  { get; set; }
    public DateTime created_at { get; set; }
    public DateTime updated_at { get; set; }
    public DateTime deleted_at { get; set; }
    public bool is_deleted { get; set; }

}