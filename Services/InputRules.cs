namespace DeskCare.Services;

public static class InputRules
{
    public static bool TryParsePort(string text, out int port) =>
        int.TryParse(text, out port) && port is > 0 and <= 65535;
}
