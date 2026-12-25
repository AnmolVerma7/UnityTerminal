using System;

/// <summary>
/// Prints preset messages from the terminal profile, or welcome lines when
/// <c>wmsg</c> is the first argument. Presets use 1-based indices; welcome uses 0-based.
/// </summary>
public class PrintMsgCommand : ITerminalCommand
{
    private readonly TerminalProfile profile;
    private readonly TerminalThemeApplier themeApplier;

    public string Name => "printmsg";
    public string Usage => "printmsg [wmsg] [index]";
    public string Description => "Print preset or welcome messages";

    /// <summary>Wires profile data and optional theme styling for error output.</summary>
    public PrintMsgCommand(
        TerminalProfile profile,
        TerminalThemeApplier themeApplier)
    {
        this.profile = profile;
        this.themeApplier = themeApplier;
    }

    /// <summary>Colors <paramref name="message"/> with the theme error style when available.</summary>
    private string ErrorLine(string message)
    {
        TerminalTheme theme = themeApplier != null
            ? themeApplier.Theme
            : null;

        return theme != null
            ? TerminalRichText.Colorize(theme.error, message)
            : message;
    }

    /// <summary>
    /// Parses args and dispatches to welcome (<c>wmsg</c>) or preset message lists.
    /// </summary>
    public CommandResult Execute(ParsedCommand command)
    {
        if (profile == null)
            return CommandResult.Lines(
                ErrorLine("No terminal profile available."));

        string[] args = (command.Args ?? string.Empty)
            .Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

        // wmsg branch: profile.welcomeLines, indices 0 .. length-1.
        if (args.Length > 0 &&
            string.Equals(args[0], "wmsg",
                StringComparison.OrdinalIgnoreCase))
        {
            if (args.Length > 2)
                return CommandResult.Lines(
                    ErrorLine("Usage: printmsg wmsg [index]"));

            return PrintMessages(
                profile.welcomeLines,
                args.Length == 2 ? args[1] : null,
                0,
                "welcome");
        }

        // Default branch: profile.presetMessages, indices 1 .. length.
        if (args.Length > 1)
            return CommandResult.Lines(
                ErrorLine("Usage: printmsg [index]"));

        return PrintMessages(
            profile.presetMessages,
            args.Length == 1 ? args[0] : null,
            1,
            "preset");
    }

    /// <summary>
    /// Prints all lines in <paramref name="messages"/>, or a single line when
    /// <paramref name="indexArg"/> is provided. <paramref name="indexBase"/> selects
    /// 0-based (welcome) vs 1-based (preset) user-facing indices.
    /// </summary>
    private CommandResult PrintMessages(
        string[] messages,
        string indexArg,
        int indexBase,
        string category)
    {
        if (messages == null || messages.Length == 0)
            return CommandResult.Lines(
                ErrorLine($"No {category} messages available."));

        // Omit index: return the full list unchanged.
        if (string.IsNullOrWhiteSpace(indexArg))
            return CommandResult.Lines(messages);

        if (!int.TryParse(indexArg, out int index))
            return CommandResult.Lines(
                ErrorLine($"Invalid {category} message index."));

        int maxIndex = messages.Length - 1 + indexBase;

        if (index < indexBase || index > maxIndex)
            return CommandResult.Lines(ErrorLine(
                $"Index out of range. Valid indices: " +
                $"{indexBase}-{maxIndex}"));

        // Map user index to array slot: subtract indexBase.
        return CommandResult.Lines(
            messages[index - indexBase]);
    }
}