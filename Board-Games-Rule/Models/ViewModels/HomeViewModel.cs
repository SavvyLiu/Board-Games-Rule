using Board_Games_Rule.Models.Tables;
using System.Collections.Immutable;

namespace Board_Games_Rule.Models.ViewModels
{
    public class HomeViewModel
    {
        public readonly IReadOnlyList<Game> Games;

        public HomeViewModel(IEnumerable<Game> games)
        {
            Games = games.ToImmutableList();
        }
    }
}
