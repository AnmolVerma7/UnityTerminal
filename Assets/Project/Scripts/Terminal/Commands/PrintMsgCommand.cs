/// <summary>
/// Prints all or a specific welcome message from the terminal profile.
/// </summary>
public class PrintMsgCommand : ITerminalCommand
{
    private readonly TerminalProfile profile;
    private readonly TerminalThemeApplier themeApplier;

    public string Name => "printmsg";
    public string Usage => "printmsg [index]";
    public string Description => "Print all or a specific message";

    public PrintMsgCommand(TerminalProfile profile, TerminalThemeApplier themeApplier)
    {
        this.profile = profile;
        this.themeApplier = themeApplier;
    }

    private string ErrorLine(string message)
    {
        TerminalTheme theme = themeApplier != null ? themeApplier.Theme : null;
        return theme != null
            ? TerminalRichText.Colorize(theme.error, message)
            : message;
    }

    public CommandResult Execute(ParsedCommand command)
    {
        if (profile == null || profile.welcomeLines == null ||
            profile.welcomeLines.Length == 0)
        {
            return CommandResult.Lines(ErrorLine("No messages available."));
        }

        string[] messages = profile.welcomeLines;

        // No argument: print all messages.
        if (string.IsNullOrWhiteSpace(command.Args))
            return CommandResult.Lines(messages);

        // Validate the argument.
        if (!int.TryParse(command.Args, out int index))
            return CommandResult.Lines(ErrorLine("Invalid index. Usage: " + Usage));

        // Validate the array boundaries.
        if (index < 0 || index >= messages.Length)
            return CommandResult.Lines(ErrorLine(
                $"Index out of range. Valid indices: 0-{messages.Length - 1}"
            ));

        // Print the requested message.
        return CommandResult.Lines(messages[index]);
    }
}