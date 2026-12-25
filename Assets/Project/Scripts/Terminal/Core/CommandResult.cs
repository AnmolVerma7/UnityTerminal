using System.Collections.Generic;

/// <summary>
/// Result returned by a terminal command after it runs.
/// </summary>
public class CommandResult
{
    public List<string> OutputLines { get; }
    public bool ShouldClearScreen { get; }
    /// <summary>When true, <see cref="TerminalController"/> applies theme error color to output.</summary>
    public bool IsError { get; }

    public CommandResult(
        List<string> outputLines,
        bool shouldClearScreen = false,
        bool isError = false)
    {
        OutputLines = outputLines ?? new List<string>();
        ShouldClearScreen = shouldClearScreen;
        IsError = isError;
    }

    /// <summary>Create a result that prints no output.</summary>
    public static CommandResult Empty() =>
        new CommandResult(new List<string>());

    /// <summary>Create a result that prints the provided output lines.</summary>
    public static CommandResult Lines(params string[] lines) =>
        new CommandResult(
            new List<string>(lines ?? new string[0]));

    /// <summary>Create a result that clears the terminal history.</summary>
    public static CommandResult Clear() =>
        new CommandResult(new List<string>(), true);

    /// <summary>Plain-text failure lines; styled at display time when a theme is active.</summary>
    public static CommandResult Error(params string[] lines) =>
        new CommandResult(
            new List<string>(lines ?? new string[0]),
            isError: true);
}
