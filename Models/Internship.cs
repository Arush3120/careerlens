using System.ComponentModel.DataAnnotations;

namespace CareerLens.Models;

public class Internship
{
    public int Id { get; set; }

    [Required]
    [StringLength(80, MinimumLength = 2)]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(80, MinimumLength = 2)]
    [Display(Name = "Company")]
    public string Company { get; set; } = string.Empty;

    [Required]
    [StringLength(60, MinimumLength = 2)]
    [Display(Name = "Location")]
    public string Location { get; set; } = string.Empty;

    [Required]
    [StringLength(500, MinimumLength = 10)]
    [Display(Name = "Short description")]
    public string Description { get; set; } = string.Empty;

    [StringLength(24, MinimumLength = 2)]
    [Display(Name = "Work arrangement")]
    public string WorkMode { get; set; } = "Hybrid";

    [StringLength(40, MinimumLength = 2)]
    [Display(Name = "Program length")]
    public string Duration { get; set; } = "10–12 weeks";

    [StringLength(50, MinimumLength = 2)]
    [Display(Name = "Focus area")]
    public string FocusArea { get; set; } = "Engineering";
}

