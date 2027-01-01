using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolApp.Models;

public partial class Grade
{
    [Key]
    public int Id { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public int TeacherId { get; set; }

    public int GradeId { get; set; }

    public DateOnly? GradeDate { get; set; }

    [ForeignKey("CourseId")]
    [InverseProperty("Grades")]
    public virtual Course Course { get; set; } = null!;

    [ForeignKey("GradeId")]
    [InverseProperty("Grades")]
    public virtual GradeType GradeNavigation { get; set; } = null!;

    [ForeignKey("StudentId")]
    [InverseProperty("Grades")]
    public virtual Student Student { get; set; } = null!;

    [ForeignKey("TeacherId")]
    [InverseProperty("Grades")]
    public virtual Staff Teacher { get; set; } = null!;
}
