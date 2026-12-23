using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using HaagsVertaler.Models;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace HaagsVertaler.Mcp
{
  /// <summary>
  /// Stelt de Haagse vertaler beschikbaar als MCP-tool, zodat AI-agents
  /// (Claude, ChatGPT, etc.) Nederlands naar Haags kunnen laten vertalen
  /// zonder dat ze de website zelf open hoeven te hebben.
  /// </summary>
  [McpServerToolType]
  public static class HaagsTranslatorTool
  {
    [McpServerTool(Name = "vertaal_naar_haags", ReadOnly = true, Destructive = false, OpenWorld = false)]
    [Description("Vertaal Nederlandse tekst naar het Haagse dialect (zoals gesproken door Harry uit Den Haag).")]
    public static string VertaalNaarHaags(
      [Description("De Nederlandse tekst die naar het Haags vertaald moet worden, maximaal 5000 tekens per aanroep.")]
      [MaxLength(TranslationViewModel.MaxSourceLength)] string tekst)
    {
      if (string.IsNullOrWhiteSpace(tekst))
        return string.Empty;

      if (tekst.Length > TranslationViewModel.MaxSourceLength)
        throw new McpException($"De tekst is te lang: maximaal {TranslationViewModel.MaxSourceLength} tekens per aanroep. Splits de tekst op en vertaal de delen apart.");

      return HaagsTranslator.Translator.Translate(tekst);
    }
  }
}
