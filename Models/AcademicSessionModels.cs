using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SchoolMS.Models;

public class AcademicSession
{
    public int AcademicSessionId { get; set; }
    public int SchoolId { get; set; }
    public string SessionName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsCurrent { get; set; }
    public bool IsActive { get; set; } = true;
    public string SchoolName { get; set; } = string.Empty;

    public string StatusLabel => IsActive ? "Active" : "Inactive";
    public string CurrentLabel => IsCurrent ? "Current" : "Not Current";
}

public class AcademicSessionListViewModel
{
    public string? Query { get; set; }
    public int? SchoolId { get; set; }
    public string? Status { get; set; }
    public List<AcademicSession> Sessions { get; set; } = [];
    public List<SelectListItem> Schools { get; set; } = [];
}

public class AcademicSessionFormViewModel
{
    public int AcademicSessionId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "School is required.")]
    [Display(Name = "School")]
    public int SchoolId { get; set; }

    [Required(ErrorMessage = "Session name is required.")]
    [StringLength(50)]
    [Display(Name = "Session Name")]
    public string SessionName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Start date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Start Date")]
    public DateTime? StartDate { get; set; }

    [Required(ErrorMessage = "End date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "End Date")]
    public DateTime? EndDate { get; set; }

    [Display(Name = "Current Session")]
    public bool IsCurrent { get; set; }

    [Display(Name = "Status")]
    public bool IsActive { get; set; } = true;

    public List<SelectListItem> Schools { get; set; } = [];
}
