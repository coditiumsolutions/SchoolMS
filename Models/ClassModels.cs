using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SchoolMS.Models;

public class SchoolClass
{
    public int ClassId { get; set; }
    public int BranchId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public string? ClassCode { get; set; }
    public int? DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public string BranchName { get; set; } = string.Empty;
    public int SchoolId { get; set; }
    public string SchoolName { get; set; } = string.Empty;

    public string StatusLabel => IsActive ? "Active" : "Inactive";
}

public class ClassListViewModel
{
    public string? Query { get; set; }
    public int? SchoolId { get; set; }
    public int? BranchId { get; set; }
    public string? Status { get; set; }
    public List<SchoolClass> Classes { get; set; } = [];
    public List<SelectListItem> Schools { get; set; } = [];
    public List<SelectListItem> Branches { get; set; } = [];
}

public class ClassFormViewModel
{
    public int ClassId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Branch is required.")]
    [Display(Name = "Branch")]
    public int BranchId { get; set; }

    [Required(ErrorMessage = "Class name is required.")]
    [StringLength(100)]
    [Display(Name = "Class Name")]
    public string ClassName { get; set; } = string.Empty;

    [StringLength(30)]
    [Display(Name = "Class Code")]
    public string? ClassCode { get; set; }

    [Range(0, 999, ErrorMessage = "Display order must be between 0 and 999.")]
    [Display(Name = "Display Order")]
    public int? DisplayOrder { get; set; }

    [Display(Name = "Status")]
    public bool IsActive { get; set; } = true;

    public List<SelectListItem> Branches { get; set; } = [];
}
