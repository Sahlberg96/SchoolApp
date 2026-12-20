using System;
using System.Collections.Generic;

namespace SchoolApp.Models;

public partial class Grade
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public int TeacherId { get; set; }

    public int GradeId { get; set; }

    public DateOnly? GradeDate { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual GradeType GradeNavigation { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;

    public virtual Staff Teacher { get; set; } = null!;
}
