using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace casaconta.Models;

[Table("usuarios")]
[Index("Email", Name = "uq_usuarios_email", IsUnique = true)]
public partial class Usuario
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("nome")]
    [StringLength(100)]
    [Unicode(false)]
    public string Nome { get; set; } = null!;

    [Column("email")]
    [StringLength(150)]
    [Unicode(false)]
    public string Email { get; set; } = null!;

    [Column("senha_hash")]
    [StringLength(255)]
    [Unicode(false)]
    public string SenhaHash { get; set; } = null!;

    [Column("perfil")]
    [StringLength(20)]
    [Unicode(false)]
    public string Perfil { get; set; } = null!;

    [InverseProperty("Usuario")]
    public virtual ICollection<Lancamento> Lancamentos { get; set; } = new List<Lancamento>();
}
