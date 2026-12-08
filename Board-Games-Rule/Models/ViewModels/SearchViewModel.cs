using Board_Games_Rule.Models.Tables;
using Board_Games_Rule.Data;
using System.Collections.Immutable;

namespace Board_Games_Rule.Models.ViewModels
{
    public class SearchViewModel
    {
        public readonly IReadOnlyList<Game> Games;
        public readonly IReadOnlyList<Question> Questions;
        public readonly string Query;

        public SearchViewModel(IEnumerable<Game> games, IEnumerable<Question> questions, string query)
        {
            Games = games.ToImmutableList();
            Questions = questions.ToImmutableList();
            Query  = query;
        }
    }
}
