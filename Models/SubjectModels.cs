using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SchoolMS.Models;

public class Subject
{
    public int SubjectId { get; set; }
    public int BranchId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public string? SubjectCode { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public string BranchName { get; set; } = string.Empty;
    public int SchoolId { get; set; }
    public string SchoolName { get; set; } = string.Empty;

    public string StatusLabel => IsActive ? "Active" : "Inactive";
}

public class SubjectListViewModel
{
    public string? Query { get; set; }
    public int? SchoolId { get; set; }
    public int? BranchId { get; set; }
    public string? Status { get; set; }
    public List<Subject> Subjects { get; set; } = [];
    public List<SelectListItem> Schools { get; set; } = [];
    public List<SelectListItem> Branches { get; set; } = [];
}

public class SubjectFormViewModel
{
    public int SubjectId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Branch is required.")]
    [Display(Name = "Branch")]
    public int BranchId { get; set; }

    [Required(ErrorMessage = "Subject name is required.")]
    [StringLength(150)]
    [Display(Name = "Subject Name")]
    public string SubjectName { get; set; } = string.Empty;

    [StringLength(30)]
    [Display(Name = "Subject Code")]
    public string? SubjectCode { get; set; }

    [StringLength(300)]
    public string? Description { get; set; }

    [Display(Name = "Status")]
    public bool IsActive { get; set; } = true;

    public List<SelectListItem> Branches { get; set; } = [];
}
