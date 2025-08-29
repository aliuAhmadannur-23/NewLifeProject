using Microsoft.AspNetCore.Mvc;
using Data.Entities;


namespace Presentation.Controllers
{
    public class SentimentController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Analyze(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                ViewBag.Error = "Please enter some text";
                return View("Index");
            }

            // Basic keyword sentiment analysis
            string sentiment = "Neutral";
            if (text.Contains("good") || text.Contains("happy") || text.Contains("great"))
                sentiment = "Positive";
            else if (text.Contains("bad") || text.Contains("sad") || text.Contains("angry"))
                sentiment = "Negative";

            var result = new SentimentResult
            {
                Text = text,
                Sentiment = sentiment
            };

            return View("Result", result);
        }
    }
}
