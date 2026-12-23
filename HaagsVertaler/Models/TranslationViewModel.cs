using System.ComponentModel.DataAnnotations;

namespace HaagsVertaler.Models
{
  public class TranslationViewModel
  {
    public const int MaxSourceLength = 5000;

    [MinLength(1)]
    [MaxLength(MaxSourceLength)]
    public string? Source { get; set; }
    public string? Result { get; set; }
  }
}