using System.Globalization;
using System.Text.RegularExpressions;
using Board_Games_Rule.Models.Tables;

namespace Board_Games_Rule.Models.ViewModels;

public sealed record AnswerThreadViewModel(Question Question, IReadOnlyList<ThreadReply> Replies)
{
    public static AnswerThreadViewModel FromQuestion(Question question)
    {
        var replies = question.Answers
            .OrderByDescending(answer => answer.UpvoteCount)
            .ThenBy(answer => answer.AnswerId)
            .Select(answer => ThreadReply.FromAnswer(answer, question.Game.RulebookUrl))
            .ToArray();
        return new(question, replies);
    }
}

public sealed record ThreadReply(Answer Answer, string Text, bool IsHouseRule, RulebookCitation? Citation)
{
    private const string HouseRulePrefix = "House rule:";
    // Older seeded replies store the citation as a simple anchor. New replies can paste a URL.
    private static readonly Regex SourceLinks = new(
        "<a\\s+href\\s*=\\s*['\"]?(?<url>https://[^\\s'\"<>]+)['\"]?\\s*>(?<label>[^<]*)</a>|(?<url>https://[^\\s'\"<>]+)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static ThreadReply FromAnswer(Answer answer, string gameRulebookUrl)
    {
        var text = answer.Content.Trim();
        bool isHouseRule = text.StartsWith(HouseRulePrefix, StringComparison.OrdinalIgnoreCase);
        if (isHouseRule)
            text = text[HouseRulePrefix.Length..].TrimStart();

        RulebookCitation? citation = null;
        if (Uri.TryCreate(gameRulebookUrl, UriKind.Absolute, out var rulebook) && rulebook.Scheme == Uri.UriSchemeHttps)
        {
            text = SourceLinks.Replace(text, match =>
            {
                if (citation is not null)
                    return match.Value;

                var token = match.Groups["url"].Value;
                var url = token.TrimEnd('.', ',', ';', ')', ']');
                citation = RulebookCitation.Match(url, rulebook);
                return citation is null ? match.Value : match.Groups["label"].Value + token[url.Length..];
            });
        }

        return new(answer, text.Trim(), isHouseRule, citation);
    }
}

public sealed record RulebookCitation(Uri Url, int? Page)
{
    public bool IsMattel => Url.Host.Equals("service.mattel.com", StringComparison.OrdinalIgnoreCase);

    public static RulebookCitation? Match(string value, Uri rulebook)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var url) || url.UserInfo.Length != 0 ||
            !url.GetLeftPart(UriPartial.Query).Equals(rulebook.GetLeftPart(UriPartial.Query), StringComparison.Ordinal))
        {
            return null;
        }

        if (url.Fragment.Length == 0)
            return new(url, null);

        if (url.Fragment.StartsWith("#page=", StringComparison.OrdinalIgnoreCase) &&
            int.TryParse(url.Fragment.AsSpan(6), NumberStyles.None, CultureInfo.InvariantCulture, out var page) && page > 0)
        {
            return new(url, page);
        }

        return null;
    }
}
