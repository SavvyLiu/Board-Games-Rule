using Board_Games_Rule.Data;
using Board_Games_Rule.Models.Tables;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.PortableExecutable;

namespace Board_Games_Rule.Controllers
{
    public class SubmitController : Controller
    {
        private readonly BgrMainContext _bgrContext;
        
        public SubmitController(BgrMainContext bgrMainContext)
        {
            _bgrContext = bgrMainContext;
        }

        public IActionResult PostAnswer(int questionId, string username, string content)
        {
            Question? question = _bgrContext.Questions.Where(e => e.QuestionId == questionId).FirstOrDefault();
            if (question == null) return BadRequest();

            Answer answer = new Answer()
            {
                QuestionId = questionId,
                Username = username,
                Content = content,
                UpvoteCount = 0,
                Question = question
            };
            _bgrContext.Answers.Add(answer);
            _bgrContext.SaveChanges();

            // Redirect to the question
            return RedirectToAction("Index", "Question", new {questionId=questionId});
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
