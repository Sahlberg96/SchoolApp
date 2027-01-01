using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolApp.Models;

[Table("Position")]
public partial class Position
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string PositionName { get; set; } = null!;

    [InverseProperty("Position")]
    public virtual ICollection<Staff> Staff { get; set; } = new List<Staff>();
}
