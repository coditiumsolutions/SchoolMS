using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SchoolMS.Models;

public class Branch
{
    public int BranchId { get; set; }
    public int SchoolId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string BranchCode { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public string SchoolName { get; set; } = string.Empty;

    public string StatusLabel => IsActive ? "Active" : "Inactive";
}

public class BranchListViewModel
{
    public string? Query { get; set; }
    public int? SchoolId { get; set; }
    public string? Status { get; set; }
    public List<Branch> Branches { get; set; } = [];
    public List<SelectListItem> Schools { get; set; } = [];
}

public class BranchFormViewModel
{
    public int BranchId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "School is required.")]
    [Display(Name = "School")]
    public int SchoolId { get; set; }

    [Required(ErrorMessage = "Branch name is required.")]
    [StringLength(150)]
    [Display(Name = "Branch Name")]
    public string BranchName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Branch code is required.")]
    [StringLength(50)]
    [Display(Name = "Branch Code")]
    public string BranchCode { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Address { get; set; }

    [StringLength(30)]
    public string? Phone { get; set; }

    [Display(Name = "Status")]
    public bool IsActive { get; set; } = true;

    public List<SelectListItem> Schools { get; set; } = [];
}
