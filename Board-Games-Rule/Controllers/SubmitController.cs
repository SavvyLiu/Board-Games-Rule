using Board_Games_Rule.Data;
using Board_Games_Rule.Models.Tables;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Board_Games_Rule.Controllers
{
    public class SubmitController : Controller
    {
        private readonly BgrMainContext _bgrContext;
        
        public SubmitController(BgrMainContext bgrMainContext)
        {
            _bgrContext = bgrMainContext;
        }

        public IActionResult PostAnswer(int questionId, string username, string content, string? answerType = null, int? rulebookPage = null)
        {
            Question? question = _bgrContext.Questions
                .Include(e => e.Game)
                .FirstOrDefault(e => e.QuestionId == questionId);
            if (question == null) return BadRequest();

            var cleanUsername = username?.Trim() ?? "";
            var cleanContent = content?.Trim() ?? "";
            if (cleanUsername.Length == 0 || cleanContent.Length == 0) return BadRequest();

            if (string.Equals(answerType, "house", StringComparison.OrdinalIgnoreCase) &&
                !cleanContent.StartsWith("House rule:", StringComparison.OrdinalIgnoreCase))
            {
                cleanContent = "House rule: " + cleanContent;
            }
            else if (string.Equals(answerType, "official", StringComparison.OrdinalIgnoreCase) &&
                     !string.IsNullOrWhiteSpace(question.Game.RulebookUrl) &&
                     !cleanContent.Contains(question.Game.RulebookUrl, StringComparison.Ordinal))
            {
                var citationUrl = rulebookPage is int page and > 0
                    ? $"{question.Game.RulebookUrl}#page={page}"
                    : question.Game.RulebookUrl;
                cleanContent = $"{cleanContent}\n{citationUrl}";
            }

            if (cleanContent.Length > 4096)
                cleanContent = cleanContent[..4096];

            Answer answer = new Answer()
            {
                QuestionId = questionId,
                Username = cleanUsername.Length > 32 ? cleanUsername[..32] : cleanUsername,
                Content = cleanContent,
                UpvoteCount = 0,
                Question = question
            };
            _bgrContext.Answers.Add(answer);
            _bgrContext.SaveChanges();

            // Redirect to the question
            return RedirectToAction("Index", "Question", new { questionId = questionId });
        }

        public IActionResult PostQuestion(string gameName, string username, string header, string? body)
        {
            Game? game = _bgrContext.Games.Where(e => e.Title == gameName).FirstOrDefault();
            if (game == null) return BadRequest();

            int gameId = game.GameId;

            Question question = new Question()
            {
                GameId = gameId,
                Username = username,
                Header = header,
                Body = body ?? "",
                Game = game,
                UpvoteCount = 0,
            };
            _bgrContext.Questions.Add(question);
            _bgrContext.SaveChanges();

            // Redirect to the game
            return RedirectToAction("Index", "Game", new {name =gameName});
        }

        public IActionResult PostRating(string gameName, byte grade, string comment)
        {
            Game? game = _bgrContext.Games.Where(e => e.Title == gameName).FirstOrDefault();
            if (game == null) return BadRequest();

            int gameId = game.GameId;

            Rating rating = new Rating
            {
                GameId = gameId,
                Grade = grade,
                Comment = comment,
                Game = game
            };
            _bgrContext.Ratings.Add(rating);
            _bgrContext.SaveChanges();

            // Redirect to the game
            return RedirectToAction("Index", "Game", new { name = gameName });
        }
    }
}
