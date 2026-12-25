using System.Management.Automation;

namespace MessageX.PowerShell;

/// <summary>Creates a poll for a Discord message.</summary>
/// <example><summary>Ask a question</summary><code>New-DiscordMessage -Poll (New-DiscordPoll 'When should we deploy?' 'Today', 'Tomorrow')</code></example>
/// <example><summary>Add emoji and accept several answers for a week</summary><code>New-DiscordPoll 'Which days work?' @{ Text = 'Monday'; Emoji = '☕' }, 'Friday' -Multiple -Hours 168</code></example>
[Cmdlet(VerbsCommon.New, "DiscordPoll")]
[OutputType(typeof(DiscordPoll))]
public sealed class CmdletNewDiscordPoll : PSCmdlet {
    /// <summary>Question, up to 300 characters.</summary>
    [Parameter(Mandatory = true, Position = 0)]
    public string Question { get; set; } = string.Empty;

    /// <summary>One to ten answers of up to 55 characters, as text or dictionaries with Text and Emoji.</summary>
    [Parameter(Mandatory = true, Position = 1)]
    [ValidateCount(1, 10)]
    public DiscordPollAnswer[] Answers { get; set; } = Array.Empty<DiscordPollAnswer>();

    /// <summary>Hours until the poll closes, up to 768, which is 32 days.</summary>
    [Parameter]
    [ValidateRange(1, 768)]
    public int Hours { get; set; } = 24;

    /// <summary>Lets people choose more than one answer.</summary>
    [Parameter]
    public SwitchParameter Multiple { get; set; }

    /// <inheritdoc />
    protected override void ProcessRecord() {
        var poll = new DiscordPoll { Question = Question, DurationHours = Hours, AllowMultiple = Multiple };
        foreach (var answer in Answers) {
            poll.Answers.Add(answer);
        }
        WriteObject(poll);
    }
}
