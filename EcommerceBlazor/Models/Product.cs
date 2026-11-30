using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceBlazor.Models;

[Table("Products")]
public class Product
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    public int? CategoryId { get; set; }

    public int? SupplierId { get; set; }

    [StringLength(50)]
    public string? Unit { get; set; }

    [Required(ErrorMessage = "Giá bán không được để trống")]
    [Column(TypeName = "decimal(18,2)")]
    [Range(0, double.MaxValue, ErrorMessage = "Giá bán phải lớn hơn hoặc bằng 0")]
    public decimal SellingPrice { get; set; }

    [Required(ErrorMessage = "Giá vốn không được để trống")]
    [Column(TypeName = "decimal(18,2)")]
    [Range(0, double.MaxValue, ErrorMessage = "Giá vốn phải lớn hơn hoặc bằng 0")]
    public decimal CostPrice { get; set; }

    [Required(ErrorMessage = "Số lượng tồn kho không được để trống")]
    [Range(0, int.MaxValue, ErrorMessage = "Số lượng không thể là số âm")]
    public int StockQuantity { get; set; }

    public bool Status { get; set; } = true;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}
