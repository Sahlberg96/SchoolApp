using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolApp.Models;

public partial class Staff
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string FirstName { get; set; } = null!;

    [StringLength(50)]
    public string LastName { get; set; } = null!;

    public int PositionId { get; set; }

    public int? DepartmentId { get; set; }

    public DateOnly? EmpolytmentDate { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? MonthlySalary { get; set; }

    [InverseProperty("Teacher")]
    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    [InverseProperty("Teacher")]
    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

    [ForeignKey("DepartmentId")]
    [InverseProperty("Staff")]
    public virtual Department? Department { get; set; }

    [InverseProperty("Teacher")]
    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    [ForeignKey("PositionId")]
    [InverseProperty("Staff")]
    public virtual Position Position { get; set; } = null!;
}
