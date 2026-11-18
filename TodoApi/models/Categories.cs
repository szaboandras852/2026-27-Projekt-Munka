using NuGet.Packaging.Signing;

namespace TodoApi.Models;

public class Categories
{
    public int id { get; set; }
    public string? name { get; set; }
    public string? icon { get; set; }
    public DateTime created_at { get; set; }
    public DateTime updated_at { get; set; }
    public DateTime deleted_at { get; set; }
    public bool is_deleted { get; set; }

}