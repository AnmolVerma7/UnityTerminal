using System;

/// <summary>
/// Prints preset messages from the terminal profile, or welcome lines when
/// <c>wmsg</c> is the first argument. Presets and welcome use 1-based indices.
/// </summary>
public class PrintMsgCommand : ITerminalCommand
{
    private readonly TerminalProfile profile;

    public string Name => "printmsg";
    public string Usage => "printmsg [wmsg] [index]";
    public string Description => "Print preset or welcome messages";

    /// <summary>Wires profile data for preset and welcome message lookups.</summary>
    public PrintMsgCommand(TerminalProfile profile)
    {
        this.profile = profile;
    }

    /// <summary>
    /// Parses args and dispatches to welcome (<c>wmsg</c>) or preset message lists.
    /// </summary>
    public CommandResult Execute(ParsedCommand command)
    {
        if (profile == null)
            return CommandResult.Error(
                "No terminal profile available.");

        string[] args = (command.Args ?? string.Empty)
            .Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

        // wmsg branch: profile.welcomeLines, indices 1 .. length.
        if (args.Length > 0 &&
            string.Equals(args[0], "wmsg",
                StringComparison.OrdinalIgnoreCase))
        {
            if (args.Length > 2)
                return CommandResult.Error(
                    "Usage: printmsg wmsg [index]");

            return PrintMessages(
                profile.welcomeLines,
                args.Length == 2 ? args[1] : null,
                "welcome");
        }

        // Default branch: profile.presetMessages, indices 1 .. length.
        if (args.Length > 1)
            return CommandResult.Error(
                "Usage: printmsg [index]");

        return PrintMessages(
            profile.presetMessages,
            args.Length == 1 ? args[0] : null,
            "preset");
    }

    /// <summary>
    /// Prints all lines in <paramref name="messages"/>, or a single line when
    /// <paramref name="indexArg"/> (a 1-based index) is provided.
    /// </summary>
    private CommandResult PrintMessages(
        string[] messages,
        string indexArg,
        string category)
    {
        if (messages == null || messages.Length == 0)
            return CommandResult.Error(
                $"No {category} messages available.");

        // Omit index: return the full list unchanged.
        if (string.IsNullOrWhiteSpace(indexArg))
            return CommandResult.Lines(messages);

        if (!int.TryParse(indexArg, out int index))
            return CommandResult.Error(
                $"Invalid {category} message index.");

        if (index < 1 || index > messages.Length)
            return CommandResult.Error(
                $"Index out of range. Valid indices: 1-{messages.Length}");

        return CommandResult.Lines(
            messages[index - 1]);
    }
}