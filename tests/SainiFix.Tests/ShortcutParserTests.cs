using SainiFix.Core.Validation;

namespace SainiFix.Tests;

public class ShortcutParserTests
{
    [Theory]
    [InlineData("Alt+X", "Alt+X")]
    [InlineData("alt + x", "Alt+X")]
    [InlineData("shift+CTRL+f5", "Ctrl+Shift+F5")]
    [InlineData("Ctrl+Alt+Space", "Ctrl+Alt+Space")]
    [InlineData("Alt+7", "Alt+7")]
    public void Valid_shortcuts_are_normalized(string input, string expected)
    {
        Assert.True(ShortcutParser.TryParse(input, out var shortcut, out _));
        Assert.Equal(expected, shortcut!.ToText());
    }

    [Theory]
    [InlineData("")]
    [InlineData("X")]
    [InlineData("Shift+X")]
    [InlineData("Alt+")]
    [InlineData("Alt")]
    [InlineData("Alt+X+Y")]
    [InlineData("Alt+F13")]
    [InlineData("Alt+Enter")]
    [InlineData("Win+X")]
    public void Invalid_shortcuts_are_rejected_with_a_message(string input)
    {
        Assert.False(ShortcutParser.TryParse(input, out var shortcut, out var error));
        Assert.Null(shortcut);
        Assert.False(string.IsNullOrWhiteSpace(error));
    }
}
