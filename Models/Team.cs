using System.ComponentModel.DataAnnotations;

namespace Fo4SquadBuilder.Models;

public class Team
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nhập tên đội hình.")]
    [StringLength(100)]
    [Display(Name = "Tên đội hình")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Chọn sơ đồ.")]
    [StringLength(20)]
    [Display(Name = "Sơ đồ")]
    public string Formation { get; set; } = "4-3-3";

    [Range(100, 500, ErrorMessage = "Quỹ lương từ 100–500.")]
    [Display(Name = "Quỹ lương")]
    public int MaxSalary { get; set; } = 315;

    [Display(Name = "Ngày tạo")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<TeamPlayer> TeamPlayers { get; set; } = new List<TeamPlayer>();
}
