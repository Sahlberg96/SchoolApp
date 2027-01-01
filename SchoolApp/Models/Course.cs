using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolApp.Models;

public partial class Course
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string CourseName { get; set; } = null!;

    public int TeacherId { get; set; }

    public bool IsActive { get; set; }

    [InverseProperty("Course")]
    public virtual ICollection<CourseRegistration> CourseRegistrations { get; set; } = new List<CourseRegistration>();

    [InverseProperty("Course")]
    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    [ForeignKey("TeacherId")]
    [InverseProperty("Courses")]
    public virtual Staff Teacher { get; set; } = null!;
}
