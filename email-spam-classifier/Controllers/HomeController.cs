using System.Diagnostics;
using email_spam_classifier.Models;
using email_spam_classifier.Services;
using Microsoft.AspNetCore.Mvc;

namespace email_spam_classifier.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly SpamModelService _spamModelService;

        public HomeController(ILogger<HomeController> logger, SpamModelService spamModelService)
        {
            _logger = logger;
            _spamModelService = spamModelService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.NbMetrics = _spamModelService.NbMetrics;
            ViewBag.SvmMetrics = _spamModelService.SvmMetrics;
            return View();
        }

        [HttpPost]
        public IActionResult Index(string emailText)
        {
            ViewBag.NbMetrics = _spamModelService.NbMetrics;
            ViewBag.SvmMetrics = _spamModelService.SvmMetrics;

            if (string.IsNullOrWhiteSpace(emailText))
            {
                ViewBag.Error = "Lütfen analiz edilecek bir metin girin.";
                return View();
            }

            var (nbPrediction, svmPrediction) = _spamModelService.Predict(emailText);

            // Realistic Labeling
            ViewBag.NbResult = nbPrediction.Prediction ? "Spam / Phishing Riski" : "Normal (Düşük Risk)";
            ViewBag.SvmResult = svmPrediction.Prediction ? "Spam / Phishing Riski" : "Normal (Düşük Risk)";
            
            bool isSpam = svmPrediction.Prediction;
            ViewBag.MainResult = isSpam ? "Spam / Phishing Riski" : "Normal (Düşük Risk)";
            ViewBag.Explanation = isSpam 
                ? "Bu e-posta phishing veya spam saldırılarında görülen şüpheli örüntüler içerebilir."
                : "Bu e-posta, test edilen örüntülere göre güvenli görünmektedir.";
            
            ViewBag.EmailText = emailText;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
