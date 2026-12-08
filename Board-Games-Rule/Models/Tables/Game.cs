using System;
using System.Collections.Generic;

namespace Board_Games_Rule.Models.Tables;

public partial class Game
{
    public int GameId { get; set; }

    public string Title { get; set; } = "";

    public string ImagePath { get; set; } = "";

    public string RulebookUrl { get; set; } = "";

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

    public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();
}
