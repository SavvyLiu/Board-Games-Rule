using Board_Games_Rule.Data;
using Board_Games_Rule.Models.Tables;
using Board_Games_Rule.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Board_Games_Rule.Controllers
{
    public class GameController : Controller
    {
        private readonly BgrMainContext _bgrContext;

        public GameController(BgrMainContext bgrContext)
        {
            _bgrContext = bgrContext;
        }

        public IActionResult Index(string name)
        {
            Game? game = _bgrContext.Games.Where(e => e.Title ==  name).FirstOrDefault();
            if (game == null) return NotFound();

            IEnumerable<Question> questions = _bgrContext.Questions.Where(e => e.GameId == game.GameId);
            IEnumerable<Rating> ratings = _bgrContext.Ratings.Where(e => e.GameId == game.GameId);

            return View(new GameViewModel(game, questions, ratings));
        }
    }
}
