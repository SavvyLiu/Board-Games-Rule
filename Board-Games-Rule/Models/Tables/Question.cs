using System;
using System.Collections.Generic;

namespace Board_Games_Rule.Models.Tables;

public partial class Question
{
    public int QuestionId { get; set; }

    public int GameId { get; set; }

    public string Username { get; set; } = "";

    public string Header { get; set; } = "";

    public string Body { get; set; } = "";

    public int UpvoteCount { get; set; }

    public virtual ICollection<Answer> Answers { get; set; } = new List<Answer>();

    public virtual Game Game { get; set; } = new Game();
}
