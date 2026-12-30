using System.ComponentModel.DataAnnotations;

namespace Fo4SquadBuilder.Models;

public class Position
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nhập mã vị trí.")]
    [StringLength(8)]
    [Display(Name = "Vị trí")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nhập tên vị trí.")]
    [StringLength(50)]
    [Display(Name = "Tên vị trí")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nhập tuyến.")]
    [StringLength(8)]
    [Display(Name = "Tuyến")]
    public string LineGroup { get; set; } = string.Empty;

    public ICollection<Player> MainPlayers { get; set; } = new List<Player>();
    public ICollection<TeamPlayer> AssignedTeamPlayers { get; set; } = new List<TeamPlayer>();
}
