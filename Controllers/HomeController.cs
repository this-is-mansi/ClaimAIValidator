using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ClaimAIValidator.Models;
using UglyToad.PdfPig;
using ClaimAIValidator.Services;
using Newtonsoft.Json;

namespace ClaimAIValidator.Controllers;

public class HomeController : Controller
{
    private readonly GitHubAIService _aiService;

    public HomeController(GitHubAIService aiService)
    {
        _aiService = aiService;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }

    [HttpGet]
    public IActionResult Upload()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Upload(IFormFile pdfFile)
    {
        try
        {
            if (pdfFile == null || pdfFile.Length == 0)
            {
                return Content("No file selected.");
            }

            string extractedText = "";

            using (var stream = pdfFile.OpenReadStream())
            using (var document = PdfDocument.Open(stream))
            {
                foreach (var page in document.GetPages())
                {
                    extractedText += page.Text;
                }
            }
           

         
            var aiResponse = await _aiService.AnalyzeClaim(extractedText);

            var claimResult =
                JsonConvert.DeserializeObject<ClaimResult>(aiResponse);

            if (claimResult == null)
            {
                return Content("Failed to parse AI response.");
            }

            return View("Result", claimResult);
           //  return Content(aiResponse);
        }
        catch (Exception ex)
        {
            return Content("ERROR: " + ex.Message);
        }
    }
}