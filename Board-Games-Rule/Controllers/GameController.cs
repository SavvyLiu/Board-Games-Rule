using Board_Games_Rule.Data;
using Board_Games_Rule.Models.Tables;
using Board_Games_Rule.Models.ViewModels;
using Board_Games_Rule.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Board_Games_Rule.Controllers
{
    public class GameController : Controller
    {
        private readonly BgrMainContext _bgrContext;
        private readonly PrototypeVotes _votes;

        public GameController(BgrMainContext bgrContext, PrototypeVotes votes)
        {
            _bgrContext = bgrContext;
            _votes = votes;
        }

        public IActionResult Index(string name)
        {
            Game? game = _bgrContext.Games.Where(e => e.Title ==  name).FirstOrDefault();
            if (game == null) return NotFound();

            var questions = _bgrContext.Questions.AsNoTracking().Where(e => e.GameId == game.GameId).ToList();
            foreach (var question in questions)
                question.UpvoteCount += _votes.Read(VoteTarget.Question, question.QuestionId).Adjustment;
            IEnumerable<Rating> ratings = _bgrContext.Ratings.Where(e => e.GameId == game.GameId);

            return View(new GameViewModel(game, questions, ratings));
        }
    }
}
