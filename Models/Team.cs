using System.ComponentModel.DataAnnotations;

namespace Fo4SquadBuilder.Models;

public class Team
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên đội hình.")]
    [StringLength(100)]
    [Display(Name = "Tên đội hình")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập sơ đồ.")]
    [StringLength(20)]
    [Display(Name = "Sơ đồ chiến thuật")]
    public string Formation { get; set; } = "4-3-3";

    [Range(100, 500, ErrorMessage = "Quỹ lương tối đa từ 100 đến 500.")]
    [Display(Name = "Quỹ lương tối đa")]
    public int MaxSalary { get; set; } = 315;

    [Display(Name = "Ngày tạo")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // M-N Navigation
    public ICollection<TeamPlayer> TeamPlayers { get; set; } = new List<TeamPlayer>();
}
