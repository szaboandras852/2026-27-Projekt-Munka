using NuGet.Packaging.Signing;

namespace TodoApi.Models;

public class UserStats
{
    public int Id { get; set; }
    public int user_Id { get; set; }
    public DateTime recorded_at { get; set; }
    public int weight_kg { get; set; }
    public string? body_fat_percentage { get; set; }
    public DateTime created_at { get; set; }
    public DateTime updated_at { get; set; }
    public DateTime deleted_at { get; set; }
    public bool is_deleted { get; set; }

}