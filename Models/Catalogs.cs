using System.ComponentModel.DataAnnotations;

namespace DemoMVC.Models;

public class Language
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    [Display(Name = "Ma ngoai ngu")]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(100)]
    [Display(Name = "Ten ngoai ngu")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Mo ta")]
    public string? Description { get; set; }

    [Display(Name = "Hoat dong")]
    public bool IsActive { get; set; } = true;

    public ICollection<LanguageLevel> Levels { get; set; } = new List<LanguageLevel>();
}

public class LanguageLevel
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    [Display(Name = "Ma trinh do")]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(100)]
    [Display(Name = "Ten trinh do")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Mo ta")]
    public string? Description { get; set; }

    [Display(Name = "Hoat dong")]
    public bool IsActive { get; set; } = true;

    public int LanguageId { get; set; }
    public Language? Language { get; set; }
}

public class ExamSkill
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    [Display(Name = "Ma ky nang")]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(100)]
    [Display(Name = "Ten ky nang")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Thu tu")]
    public int SortOrder { get; set; }

    [Display(Name = "Hoat dong")]
    public bool IsActive { get; set; } = true;
}

public class ExamScoreConfiguration
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    [Display(Name = "Ten cau hinh")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Bat dau ap dung")]
    [DataType(DataType.Date)]
    public DateTime EffectiveFrom { get; set; }

    [Display(Name = "Ket thuc ap dung")]
    [DataType(DataType.Date)]
    public DateTime? EffectiveTo { get; set; }

    [Display(Name = "So ky nang toi thieu")]
    public int RequiredSkillCount { get; set; } = 4;

    [Display(Name = "Diem toi thieu tung ky nang")]
    public decimal MinimumSkillScore { get; set; }

    [Display(Name = "Diem toi thieu tong")]
    public decimal MinimumTotalScore { get; set; }

    [Display(Name = "Thang diem tung ky nang")]
    public decimal MaximumSkillScore { get; set; } = 25;

    [Display(Name = "Thang diem tong")]
    public decimal MaximumTotalScore { get; set; } = 100;

    [StringLength(50)]
    [Display(Name = "Quy tac lam tron")]
    public string RoundingRule { get; set; } = "Khong lam tron";

    [Display(Name = "Dang kich hoat")]
    public bool IsActive { get; set; }
}

public class AchievementLevel
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    [Display(Name = "Ma muc dat")]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(100)]
    [Display(Name = "Ten muc dat")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Duoc xem la dat")]
    public bool IsPassed { get; set; }

    [Display(Name = "Diem toi thieu")]
    public decimal? MinimumTotalScore { get; set; }

    [Display(Name = "Diem toi da")]
    public decimal? MaximumTotalScore { get; set; }

    [Display(Name = "Hoat dong")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Thu tu")]
    public int SortOrder { get; set; }

    [Display(Name = "Du lieu DEMO")]
    public bool IsDemoData { get; set; }
}
