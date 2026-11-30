using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceBlazor.Models;

[Table("Admins")]
public class Admin
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
    [StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mật khẩu không được để trống")]
    [StringLength(255)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}
