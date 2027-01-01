using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolApp.Models;

public partial class Class
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string ClassName { get; set; } = null!;

    public int TeacherId { get; set; }

    [InverseProperty("Class")]
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();

    [ForeignKey("TeacherId")]
    [InverseProperty("Classes")]
    public virtual Staff Teacher { get; set; } = null!;
}
