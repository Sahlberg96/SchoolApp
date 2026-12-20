using System;
using System.Collections.Generic;

namespace SchoolApp.Models;

public partial class GradeType
{
    public int Id { get; set; }

    public string? GradeName { get; set; }

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
