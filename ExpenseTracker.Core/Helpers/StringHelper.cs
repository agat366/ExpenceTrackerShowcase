namespace ExpenseTracker.Core.Helpers;

public class StringHelper
{
    public static string? FirstCharToUpper(string? input) =>
        input switch
        {
            null => null,
            "" => "",
            _ => string.Concat(input[0].ToString().ToUpper(), input.AsSpan(1)),
        };
}
