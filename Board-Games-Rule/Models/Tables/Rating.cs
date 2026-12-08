using System;
using System.Collections.Generic;

namespace Board_Games_Rule.Models.Tables;

public partial class Rating
{
    public int RatingId { get; set; }

    public int GameId { get; set; }

    public byte Grade { get; set; }

    public string Comment { get; set; } = "";

    public virtual Game Game { get; set; } = new Game();
}
