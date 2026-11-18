using NuGet.Packaging.Signing;

namespace TodoApi.Models;

public class UserProfile
{
    public int Id { get; set; }
    public int user_Id { get; set; }
    public int height_cm { get; set; }
    public int target_weight_kg { get; set; }
    public string? unit_system { get; set; }
    public string? theme { get; set; }
    public DateTime created_at { get; set; }
    public DateTime updated_at { get; set; }
    public DateTime deleted_at { get; set; }
    public bool is_deleted { get; set; }

}