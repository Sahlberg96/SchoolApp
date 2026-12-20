using System;
using System.Collections.Generic;

namespace SchoolApp.Models;

public partial class Course
{
    public int Id { get; set; }

    public string CourseName { get; set; } = null!;

    public int TeacherId { get; set; }

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual Staff Teacher { get; set; } = null!;
}
