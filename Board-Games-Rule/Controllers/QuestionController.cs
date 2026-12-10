using Board_Games_Rule.Data;
using Board_Games_Rule.Models.Tables;
using Board_Games_Rule.Models.ViewModels;
using Board_Games_Rule.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Board_Games_Rule.Controllers
{
    public class QuestionController : Controller
    {
        private readonly BgrMainContext _bgrContext;
        private readonly PrototypeVotes _votes;

        public QuestionController(BgrMainContext bgrContext, PrototypeVotes votes)
        {
            _bgrContext = bgrContext;
            _votes = votes;
        }

        public IActionResult Index(int questionId)
        {
            Question? question = _bgrContext.Questions
                .AsNoTracking()
                .Where(e => e.QuestionId == questionId)
                .Include(e => e.Game).Include(e => e.Answers)
                .FirstOrDefault();
            if (question == null) return NotFound();
            var voter = _votes.EstablishVoter(HttpContext);
            var questionVote = _votes.Read(VoteTarget.Question, questionId, voter);
            question.UpvoteCount += questionVote.Adjustment;
            ViewData["QuestionVote"] = questionVote.Selection;

            var answerVotes = new Dictionary<int, VoteSelection>();
            foreach (var answer in question.Answers)
            {
                var answerVote = _votes.Read(VoteTarget.Answer, answer.AnswerId, voter);
                answer.UpvoteCount += answerVote.Adjustment;
                answerVotes.Add(answer.AnswerId, answerVote.Selection);
            }
            ViewData["AnswerVotes"] = answerVotes;
            return View(AnswerThreadViewModel.FromQuestion(question));
        }

        // Accept GET for the existing prototype controls. New controls can use POST.
        [AcceptVerbs("GET", "POST")]
        public IActionResult UpvoteQuestion(int questionId) => Vote(VoteTarget.Question, questionId, VoteSelection.Up);

        [AcceptVerbs("GET", "POST")]
        public IActionResult DownvoteQuestion(int questionId) => Vote(VoteTarget.Question, questionId, VoteSelection.Down);

        [HttpPost]
        public IActionResult ClearQuestionVote(int questionId) => Vote(VoteTarget.Question, questionId, VoteSelection.None);

        [AcceptVerbs("GET", "POST")]
        public IActionResult UpvoteAnswer(int answerId) => Vote(VoteTarget.Answer, answerId, VoteSelection.Up);

        [AcceptVerbs("GET", "POST")]
        public IActionResult DownvoteAnswer(int answerId) => Vote(VoteTarget.Answer, answerId, VoteSelection.Down);

        [HttpPost]
        public IActionResult ClearAnswerVote(int answerId) => Vote(VoteTarget.Answer, answerId, VoteSelection.None);

        private IActionResult Vote(VoteTarget target, int id, VoteSelection selection)
        {
            if (_votes.ReadVoter(HttpContext) is not Guid voter)
                return BadRequest("Open the discussion before voting.");

            int? seededCount = target == VoteTarget.Question
                ? _bgrContext.Questions.Where(question => question.QuestionId == id).Select(question => (int?)question.UpvoteCount).SingleOrDefault()
                : _bgrContext.Answers.Where(answer => answer.AnswerId == id).Select(answer => (int?)answer.UpvoteCount).SingleOrDefault();
            if (seededCount is not int baseline)
                return NotFound();

            var result = _votes.Set(target, id, voter, selection);
            Response.Headers.CacheControl = "no-store";
            return Json(new { upvotes = baseline + result.Adjustment, vote = (int)result.Selection });
        }
    }
}
