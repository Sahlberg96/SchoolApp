using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolApp.Models;

public partial class CourseRegistration
{
    [Key]
    public int Id { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public DateOnly RegistrationDate { get; set; }

    public DateOnly? CompletionDate { get; set; }

    public int StatusId { get; set; }

    [ForeignKey("CourseId")]
    [InverseProperty("CourseRegistrations")]
    public virtual Course Course { get; set; } = null!;

    [ForeignKey("StatusId")]
    [InverseProperty("CourseRegistrations")]
    public virtual CourseStatus Status { get; set; } = null!;

    [ForeignKey("StudentId")]
    [InverseProperty("CourseRegistrations")]
    public virtual Student Student { get; set; } = null!;
}
