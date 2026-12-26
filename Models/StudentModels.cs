using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SchoolMS.Models;

public class Student
{
    public int StudentId { get; set; }
    public int BranchId { get; set; }
    public int? ClassId { get; set; }
    public int? SectionId { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Gender { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? BloodGroup { get; set; }
    public DateTime? AdmissionDate { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? PhotoPath { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public int SchoolId { get; set; }
    public string SchoolName { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public string? ClassName { get; set; }
    public string? SectionName { get; set; }
    public string? GuardianName { get; set; }
    public string? GuardianPhone { get; set; }
    public string? AdmissionNumber { get; set; }

    public string StatusLabel => IsActive ? "Active" : "Inactive";
}

public class StudentListViewModel
{
    public string? Query { get; set; }
    public int? SchoolId { get; set; }
    public int? BranchId { get; set; }
    public int? ClassId { get; set; }
    public string? Status { get; set; }
    public List<Student> Students { get; set; } = [];
    public List<SelectListItem> Schools { get; set; } = [];
    public List<SelectListItem> Branches { get; set; } = [];
    public List<SelectListItem> Classes { get; set; } = [];
}

public class StudentFormViewModel
{
    public int StudentId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Branch is required.")]
    [Display(Name = "Branch")]
    public int BranchId { get; set; }

    [Display(Name = "Class")]
    public int? ClassId { get; set; }

    [Display(Name = "Section")]
    public int? SectionId { get; set; }

    [Required(ErrorMessage = "Student code is required.")]
    [StringLength(50)]
    [Display(Name = "Student Code")]
    public string StudentCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(150)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Gender { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date of Birth")]
    public DateTime? DateOfBirth { get; set; }

    [StringLength(10)]
    [Display(Name = "Blood Group")]
    public string? BloodGroup { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Admission Date")]
    public DateTime? AdmissionDate { get; set; }

    [StringLength(30)]
    public string? Phone { get; set; }

    [EmailAddress]
    [StringLength(150)]
    public string? Email { get; set; }

    [StringLength(500)]
    public string? Address { get; set; }

    [StringLength(500)]
    [Display(Name = "Photo Path")]
    public string? PhotoPath { get; set; }

    [Display(Name = "Status")]
    public bool IsActive { get; set; } = true;

    public List<SelectListItem> Branches { get; set; } = [];
    public List<ClassOption> Classes { get; set; } = [];
    public List<SectionOption> Sections { get; set; } = [];
}

public class BranchOption
{
    public int BranchId { get; set; }
    public int SchoolId { get; set; }
    public string BranchName { get; set; } = string.Empty;
}

public class ClassOption
{
    public int ClassId { get; set; }
    public int BranchId { get; set; }
    public string ClassName { get; set; } = string.Empty;
}

public class SectionOption
{
    public int SectionId { get; set; }
    public int ClassId { get; set; }
    public string SectionName { get; set; } = string.Empty;
}

public class LookupItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
