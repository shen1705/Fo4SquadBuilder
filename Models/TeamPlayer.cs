using System.ComponentModel.DataAnnotations;

namespace Fo4SquadBuilder.Models;

public class TeamPlayer
{
    public int TeamId { get; set; }
    public Team? Team { get; set; }

    public int PlayerId { get; set; }
    public Player? Player { get; set; }

    [Required]
    [Display(Name = "Vị trí xếp đá")]
    public int AssignedPositionId { get; set; }
    public Position? AssignedPosition { get; set; }

    [Range(1, 8, ErrorMessage = "Mức thẻ từ +1 đến +8.")]
    [Display(Name = "Mức thẻ")]
    public int EnhancementLevel { get; set; } = 5;

    [Display(Name = "Đá chính")]
    public bool IsStarter { get; set; } = true;
}
