using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace casaconta.Models;

[Table("categorias")]
[Index("Nome", Name = "uq_categorias_nome", IsUnique = true)]
public partial class Categoria
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("nome")]
    [StringLength(60)]
    [Unicode(false)]
    public string Nome { get; set; } = null!;

    [Required]
    [Column("ativa")]
    public bool? Ativa { get; set; }

    [InverseProperty("Categoria")]
    public virtual ICollection<Lancamento> Lancamentos { get; set; } = new List<Lancamento>();
}
