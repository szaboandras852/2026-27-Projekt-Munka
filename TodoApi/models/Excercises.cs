using NuGet.Packaging.Signing;

namespace TodoApi.Models;

public class Excercises
{
    public int id { get; set; }
    public int category_id { get; set; }
    public int created_by_user_id { get; set; }
    public string?  name { get; set; }
    public string?  description { get; set; }
    public bool? is_custom { get; set; }
    public DateTime created_at { get; set; }
    public DateTime updated_at { get; set; }
    public DateTime deleted_at { get; set; }
    public bool is_deleted { get; set; }

}