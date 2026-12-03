using System.ComponentModel.DataAnnotations;

namespace MiniCfp.Api.Contracts;

public record CreateTalkRequest(
    [Required(ErrorMessage = "O título é obrigatório.")]
    [MaxLength(160, ErrorMessage = "O título deve ter no máximo 160 caracteres.")]
    string Title,
    [Required(ErrorMessage = "O nome do palestrante é obrigatório.")]
    [MaxLength(120, ErrorMessage = "O nome do palestrante deve ter no máximo 120 caracteres.")]
    string SpeakerName,
    [Range(1, int.MaxValue, ErrorMessage = "Informe um evento válido.")]
    int EventId);
