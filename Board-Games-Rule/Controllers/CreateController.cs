using Board_Games_Rule.Data;
using Board_Games_Rule.Models.Tables;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Board_Games_Rule.Controllers
{
    public class CreateController : Controller
    {
        private BgrMainContext _bgrContext;

        public CreateController(BgrMainContext bgrContext)
        {
            _bgrContext = bgrContext;
        }

        public IActionResult Answer(int questionId)
        {
            Question? question = _bgrContext.Questions.Where(e => e.QuestionId == questionId)
                .Include(e => e.Game).FirstOrDefault();
            if (question == null) return NotFound();
            return View(question);
        }

        public IActionResult Question(string gameName)
        {
            Game? game = _bgrContext.Games.Where(e => e.Title == gameName).FirstOrDefault();
            if (game == null) return NotFound();
            return View(game);
        }

        public IActionResult Rating(string gameName)
        {
            Game? game = _bgrContext.Games.Where(e => e.Title == gameName).FirstOrDefault();
            if (game == null) return NotFound();
            return View(game);
        }
    }
        
}
