using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolApp.Models;

[Table("GradeType")]
public partial class GradeType
{
    [Key]
    public int Id { get; set; }

    [StringLength(1)]
    public string? GradeName { get; set; }

    [InverseProperty("GradeNavigation")]
    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
