using HaagsVertaler.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HaagsVertaler.Controllers
{
  public class HomeController : Controller
  {
    [HttpGet]
    public IActionResult Index()
    {
      return View("Home", new TranslationViewModel());
    }

    [HttpPost]
    [Route("~/")]
    public IActionResult IndexPost(TranslationViewModel vm)
    {
      if(!string.IsNullOrEmpty(vm.Source))
        vm.Result = HaagsTranslator.Translator.Translate(vm.Source);
    
      return View("Home", vm);
    }
    
    [HttpGet]
    [Route("~/api")]
    [EnableRateLimiting(RateLimits.Api)]
    public IActionResult TranslateApi([FromQuery] string text)
    {
      if (string.IsNullOrEmpty(text))
        return BadRequest(new { error = "Geef de Nederlandse tekst mee in de queryparameter 'text', bijvoorbeeld /api?text=Ik+ga+naar+de+markt" });

      if (text.Length > TranslationViewModel.MaxSourceLength)
        return BadRequest(new { error = $"De tekst is te lang: maximaal {TranslationViewModel.MaxSourceLength} tekens per verzoek." });

      var vm = new TranslationViewModel
      {
        Source = text,
        Result = HaagsTranslator.Translator.Translate(text)
      }; 
      
      return Json(vm);
    }
  }
}