using System;
using System.Collections.Generic;

namespace Board_Games_Rule.Models.Tables;

public partial class Answer
{
    public int AnswerId { get; set; }

    public int QuestionId { get; set; }

    public string Username { get; set; } = "";

    public string Content { get; set; } = "";    

    public int UpvoteCount { get; set; }

    public virtual Question Question { get; set; } = new Question();
}
