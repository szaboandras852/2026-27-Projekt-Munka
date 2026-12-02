using NuGet.Packaging.Signing;

namespace TodoApi.Models;

public class WorkOuts
{
    public int Id { get; set; }
    public int user_Id { get; set; }
    public string? title { get; set; }
    public DateTime workout_date { get; set; }
    public int duration_minutes { get; set; }
    public string? notes { get; set; }
    public DateTime created_at { get; set; }
    public DateTime updated_at { get; set; }
    public DateTime deleted_at { get; set; }
    public bool is_deleted { get; set; }
    public WorkoutExcercises[] WorkoutExercises { get; set; }

    public string validate()
    {
        if(this.WorkoutExercises.Count()>0) return "Nincsenek edzések";
        return "";
    }

}

