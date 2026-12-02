using NuGet.Packaging.Signing;
using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models;



public class UserItem : System.ComponentModel.DataAnnotations.ValidationAttribute
{
    
    public int Id { get; set; }
    public string? authentication_code { get; set; }
    //[ScaffoldColumn(true)]
    //[StringLength(4, ErrorMessage = "The ThumbnailPhotoFileName value cannot exceed 4 characters. ")]
    //[StringLength(20, ErrorMessage = "ERROR ERROR YOU HAVE AN ERROR OH MY GOODDDD THER E IS AN ERROR")]
    public string? username { get; set; }
    public string? email { get; set; }
    public string?  password_hash { get; set; }
    public DateTime created_at { get; set; }
    public DateTime updated_at { get; set; }
    public DateTime deleted_at { get; set; }
    public bool is_deleted { get; set; }

    public string  validate()
    {
        if(this.username.Length>50) return "Név túl hosszú";
        if(this.username.Length<3) return "Név túl rövid";
        if(this.email.Length>255) return "email túl hosszú";
        if(this.email.Length<3) return "email túl rövid";
        //if(this.password_hash.Length>255) return "Jelszó túl hosszú";
        //if(this.authentication_code.Length>50) return "Jelszó túl hosszú";
        
        return null;
    }
   

}