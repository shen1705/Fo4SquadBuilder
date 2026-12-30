using System.ComponentModel.DataAnnotations;

namespace Fo4SquadBuilder.Models;

public class Position
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã vị trí.")]
    [StringLength(8)]
    [Display(Name = "Mã vị trí")]
    public string Code { get; set; } = string.Empty; // GK, LB, CB, RB, CDM, CM, CAM, LW, RW, ST

    [Required(ErrorMessage = "Vui lòng nhập tên vị trí.")]
    [StringLength(50)]
    [Display(Name = "Tên vị trí")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tuyến.")]
    [StringLength(8)]
    [Display(Name = "Tuyến")]
    public string LineGroup { get; set; } = string.Empty; // GK, DF, MF, FW

    public ICollection<Player> MainPlayers { get; set; } = new List<Player>();
    public ICollection<TeamPlayer> AssignedTeamPlayers { get; set; } = new List<TeamPlayer>();
}
