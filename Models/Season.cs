using System.ComponentModel.DataAnnotations;

namespace Fo4SquadBuilder.Models;

public class Season
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã mùa thẻ.")]
    [StringLength(16)]
    [Display(Name = "Mã mùa")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên mùa thẻ.")]
    [StringLength(100)]
    [Display(Name = "Tên mùa thẻ")]
    public string Name { get; set; } = string.Empty;

    public ICollection<Player> Players { get; set; } = new List<Player>();
}
