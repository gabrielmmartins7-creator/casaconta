
using System.ComponentModel.DataAnnotations;

namespace casaconta.DTOs;

public class RegisterDTO
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória.")]
    [RegularExpression(
        @"^(?=.*[A-Z])(?=.*\d).{8,}$",
        ErrorMessage = "A senha deve ter no mínimo 8 caracteres, uma letra maiúscula e um número."
    )]
    public string Senha { get; set; } = string.Empty;
}
