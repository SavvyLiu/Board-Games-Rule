using Board_Games_Rule.Data;
using Board_Games_Rule.Models.Tables;
using Board_Games_Rule.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Board_Games_Rule.Controllers
{
    public class HomeController : Controller
    {
        private readonly BgrMainContext _bgrContext;

        public HomeController(BgrMainContext bgrMainContext)
        {
            _bgrContext = bgrMainContext;
        }

        public IActionResult Index()
        {
            IEnumerable<Game> games = _bgrContext.Games;
            return View(new HomeViewModel(games));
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
