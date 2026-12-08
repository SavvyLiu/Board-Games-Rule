using Board_Games_Rule.Data;
using Board_Games_Rule.Models.Tables;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Board_Games_Rule.Controllers
{
    public class QuestionController : Controller
    {
        private readonly BgrMainContext _bgrContext;

        public QuestionController(BgrMainContext bgrContext)
        {
            _bgrContext = bgrContext;
        }

        public IActionResult Index(int questionId)
        {
            Question? question = _bgrContext.Questions
                .Where(e => e.QuestionId == questionId)
                .Include(e => e.Game).Include(e => e.Answers)
                .FirstOrDefault();
            if (question == null) return NotFound();
            return View(question);
        }

        public JsonResult UpvoteQuestion(int questionId)
        {
            return VoteQuestion(questionId, up: true);
        }

        public JsonResult DownvoteQuestion(int questionId)
        {
            return VoteQuestion(questionId, up: false);
        }

        private JsonResult VoteQuestion(int questionId, bool up)
        {
            int delta = up ? 1 : -1;
            Question? question = _bgrContext.Questions.Where(e => e.QuestionId == questionId)
                .AsTracking().FirstOrDefault();
            if (question == null) return Json(null);
            question.UpvoteCount += delta;
            _bgrContext.SaveChanges(); 
            return new JsonResult(new {upvotes = question.UpvoteCount});
        }

        public JsonResult UpvoteAnswer(int answerId)
        {
            return VoteAnswer(answerId, up: true);
        }

        public JsonResult DownvoteAnswer(int answerId)
        {
            return VoteAnswer(answerId, up: false);
        }

        private JsonResult VoteAnswer(int answerId, bool up)
        {
            int delta = up ? 1 : -1;
            Answer? answer = _bgrContext.Answers.Where(e => e.AnswerId == answerId)
                .AsTracking().FirstOrDefault();
            if (answer == null) return Json(null);
            answer.UpvoteCount += delta;
            _bgrContext.SaveChanges();
            return new JsonResult(new { upvotes = answer.UpvoteCount });
        }
    }
}
