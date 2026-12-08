using Board_Games_Rule.Data;
using Board_Games_Rule.Models.Tables;
using Board_Games_Rule.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Board_Games_Rule.Controllers
{
    public class SearchController : Controller
    {
        private readonly BgrMainContext _bgrContext;
        public SearchController(BgrMainContext bgrMainContext)
        {
            _bgrContext = bgrMainContext;
        }

        public IActionResult Index(string query)
        {
            IEnumerable<Game> games = _bgrContext.Games.Where(e => EF.Functions.Like(e.Title, $"%{query}%"));
            IEnumerable<Question> questions = _bgrContext.Questions
                .Where(e => EF.Functions.Like(e.Header, $"%{query}%")).Include(e => e.Game);
            return View(new SearchViewModel(games, questions, query));
        }
    }
}
