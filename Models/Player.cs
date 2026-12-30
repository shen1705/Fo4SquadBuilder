using System.ComponentModel.DataAnnotations;

namespace Fo4SquadBuilder.Models;

public class Player
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên cầu thủ.")]
    [StringLength(100)]
    [Display(Name = "Tên cầu thủ")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 150, ErrorMessage = "OVR phải từ 1 đến 150.")]
    public int OVR { get; set; }

    [Range(1, 40, ErrorMessage = "Lương phải từ 1 đến 40.")]
    [Display(Name = "Lương")]
    public int Salary { get; set; }

    [Range(1, 150)] public int PAC { get; set; }
    [Range(1, 150)] public int SHO { get; set; }
    [Range(1, 150)] public int PAS { get; set; }
    [Range(1, 150)] public int DRI { get; set; }
    [Range(1, 150)] public int DEF { get; set; }
    [Range(1, 150)] public int PHY { get; set; }

    [Range(150, 220, ErrorMessage = "Chiều cao từ 150 đến 220 cm.")]
    [Display(Name = "Chiều cao (cm)")]
    public int Height { get; set; } = 180;

    [Range(50, 120, ErrorMessage = "Cân nặng từ 50 đến 120 kg.")]
    [Display(Name = "Cân nặng (kg)")]
    public int Weight { get; set; } = 75;

    [StringLength(30)]
    [Display(Name = "Thể hình")]
    public string BodyType { get; set; } = "Trung bình";

    // Foreign Keys
    [Required(ErrorMessage = "Vui lòng chọn mùa thẻ.")]
    [Display(Name = "Mùa thẻ")]
    public int SeasonId { get; set; }
    public Season? Season { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn vị trí sở trường.")]
    [Display(Name = "Vị trí sở trường")]
    public int MainPositionId { get; set; }
    public Position? MainPosition { get; set; }

    // M-N Navigation
    public ICollection<TeamPlayer> TeamPlayers { get; set; } = new List<TeamPlayer>();
}
