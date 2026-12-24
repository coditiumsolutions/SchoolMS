using System.ComponentModel.DataAnnotations;

namespace SchoolMS.Models;

public class School
{
    public int SchoolId { get; set; }
    public string SchoolName { get; set; } = string.Empty;
    public string SchoolCode { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public string StatusLabel => IsActive ? "Active" : "Inactive";
}

public class SchoolListViewModel
{
    public string? Query { get; set; }
    public string? Status { get; set; }
    public List<School> Schools { get; set; } = [];
}

public class SchoolFormViewModel
{
    public int SchoolId { get; set; }

    [Required(ErrorMessage = "School name is required.")]
    [StringLength(200)]
    [Display(Name = "School Name")]
    public string SchoolName { get; set; } = string.Empty;

    [Required(ErrorMessage = "School code is required.")]
    [StringLength(50)]
    [Display(Name = "School Code")]
    public string SchoolCode { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Address { get; set; }

    [StringLength(30)]
    public string? Phone { get; set; }

    [EmailAddress]
    [StringLength(150)]
    public string? Email { get; set; }

    [StringLength(200)]
    public string? Website { get; set; }

    [Display(Name = "Status")]
    public bool IsActive { get; set; } = true;
}
