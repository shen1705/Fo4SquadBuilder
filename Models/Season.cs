using System.ComponentModel.DataAnnotations;

namespace Fo4SquadBuilder.Models;

public class Season
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nhập mã mùa.")]
    [StringLength(16)]
    [Display(Name = "Mã mùa")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nhập tên mùa thẻ.")]
    [StringLength(100)]
    [Display(Name = "Tên mùa thẻ")]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    [Display(Name = "Ảnh biểu tượng")]
    public string? IconUrl { get; set; }

    public ICollection<Player> Players { get; set; } = new List<Player>();
}
