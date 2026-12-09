using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace casaconta.Models;

[Table("lancamentos")]
[Index("CategoriaId", Name = "ix_lancamentos_categoria")]
[Index("DataLancamento", Name = "ix_lancamentos_data")]
[Index("UsuarioId", Name = "ix_lancamentos_usuario")]
public partial class Lancamento
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("descricao")]
    [StringLength(150)]
    [Unicode(false)]
    public string Descricao { get; set; } = null!;

    [Column("valor", TypeName = "decimal(10, 2)")]
    public decimal Valor { get; set; }

    [Column("data_lancamento", TypeName = "date")]
    public DateTime DataLancamento { get; set; }

    [Column("pago")]
    public bool Pago { get; set; }

    [Column("usuario_id")]
    public int UsuarioId { get; set; }

    [Column("categoria_id")]
    public int CategoriaId { get; set; }

    [ForeignKey("CategoriaId")]
    [InverseProperty("Lancamentos")]
    public virtual Categoria Categoria { get; set; } = null!;

    [ForeignKey("UsuarioId")]
    [InverseProperty("Lancamentos")]
    public virtual Usuario Usuario { get; set; } = null!;
}
