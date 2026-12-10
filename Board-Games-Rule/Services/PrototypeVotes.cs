using System.Security.Cryptography;
using Microsoft.AspNetCore.DataProtection;

namespace Board_Games_Rule.Services;

public enum VoteTarget { Question, Answer }

public enum VoteSelection { Down = -1, None = 0, Up = 1 }

public readonly record struct VoteSummary(int Adjustment, VoteSelection Selection);

// The single-instance prototype combines these session votes with its seeded scores.
public sealed class PrototypeVotes(IDataProtectionProvider dataProtection)
{
    private const string CookieName = "bgr-voter";
    private readonly IDataProtector _protector = dataProtection.CreateProtector("BoardGamesRule.PrototypeVoter.v1");
    private readonly Dictionary<(VoteTarget Target, int Id), Dictionary<Guid, VoteSelection>> _votes = new();
    private readonly object _gate = new();

    public Guid? ReadVoter(HttpContext context)
    {
        if (!context.Request.Cookies.TryGetValue(CookieName, out var ticket))
            return null;

        try
        {
            return Guid.TryParseExact(_protector.Unprotect(ticket), "N", out var voter) ? voter : null;
        }
        catch (CryptographicException)
        {
            return null;
        }
    }

    public Guid EstablishVoter(HttpContext context)
    {
        if (ReadVoter(context) is Guid existing)
            return existing;

        var voter = Guid.NewGuid();
        context.Response.Cookies.Append(CookieName, _protector.Protect(voter.ToString("N")), new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.Strict,
            Secure = context.Request.IsHttps
        });
        return voter;
    }

    public VoteSummary Read(VoteTarget target, int id, Guid? voter = null)
    {
        lock (_gate)
            return _votes.TryGetValue((target, id), out var votes) ? Summarize(votes, voter) : default;
    }

    public VoteSummary Set(VoteTarget target, int id, Guid voter, VoteSelection selection)
    {
        lock (_gate)
        {
            var key = (target, id);
            if (!_votes.TryGetValue(key, out var votes))
            {
                if (selection == VoteSelection.None)
                    return default;

                votes = new();
                _votes.Add(key, votes);
            }

            if (selection == VoteSelection.None)
            {
                votes.Remove(voter);
                if (votes.Count == 0)
                    _votes.Remove(key);
            }
            else
            {
                votes[voter] = selection;
            }

            return Summarize(votes, voter);
        }
    }

    private static VoteSummary Summarize(Dictionary<Guid, VoteSelection> votes, Guid? voter)
    {
        var selection = voter is Guid id ? votes.GetValueOrDefault(id) : VoteSelection.None;
        return new(votes.Values.Sum(vote => (int)vote), selection);
    }
}
