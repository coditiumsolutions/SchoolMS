using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SchoolMS.Models;

public class ClassSection
{
    public int SectionId { get; set; }
    public int ClassId { get; set; }
    public string SectionName { get; set; } = string.Empty;
    public int? Capacity { get; set; }
    public bool IsActive { get; set; } = true;
    public string ClassName { get; set; } = string.Empty;
    public string? ClassCode { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int SchoolId { get; set; }
    public string SchoolName { get; set; } = string.Empty;

    public string StatusLabel => IsActive ? "Active" : "Inactive";
    public string DisplayName => $"{ClassName} - {SectionName}";
}

public class SectionListViewModel
{
    public string? Query { get; set; }
    public int? SchoolId { get; set; }
    public int? ClassId { get; set; }
    public string? Status { get; set; }
    public List<ClassSection> Sections { get; set; } = [];
    public List<SelectListItem> Schools { get; set; } = [];
    public List<SelectListItem> Classes { get; set; } = [];
}

public class SectionFormViewModel
{
    public int SectionId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Class is required.")]
    [Display(Name = "Class")]
    public int ClassId { get; set; }

    [Required(ErrorMessage = "Section name is required.")]
    [StringLength(50)]
    [Display(Name = "Section Name")]
    public string SectionName { get; set; } = string.Empty;

    [Range(1, 500, ErrorMessage = "Capacity must be between 1 and 500.")]
    public int? Capacity { get; set; }

    [Display(Name = "Status")]
    public bool IsActive { get; set; } = true;

    public List<SelectListItem> Classes { get; set; } = [];
}
