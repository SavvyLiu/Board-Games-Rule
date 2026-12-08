using Board_Games_Rule.Models.Tables;
using System.Collections.Immutable;

namespace Board_Games_Rule.Models.ViewModels
{
    public class GameViewModel
    {
        public readonly string Title;
        public readonly string ImagePath;

        public readonly IReadOnlyList<Question> Questions;
        public readonly IReadOnlyList<Rating> Ratings;
        public readonly double AverageRating;

        public GameViewModel(Game game, IEnumerable<Question> questions, IEnumerable<Rating> ratings)
        {
            Title = game.Title;
            ImagePath = game.ImagePath;
            Questions = questions.ToImmutableList();
            Ratings = ratings.ToImmutableList();
            AverageRating = ratings.Any() ? Math.Round(ratings.Average(e => e.Grade), 1) : 0;
        }
    }
}
