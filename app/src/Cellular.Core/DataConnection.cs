using System.Text.RegularExpressions;

namespace Cellular.Core;

/// <summary>
/// Connects / disconnects the cellular data session through <c>netsh mbn</c> (no admin needed, verified
/// 2026-12-19). Disconnecting only drops the data bearer: the modem stays registered, so SMS keeps working.
/// </summary>
public static class DataConnection
{
    public static async Task ConnectAsync(CancellationToken ct = default)
    {
        var iface = await GetInterfaceNameAsync(ct);
        var profiles = await ModemStatusReader.RunAsync("netsh", $"mbn show profiles interface=\"{iface}\"", ct);
        // profile names are listed indented under the dashed header (the Windows-created one is a GUID)
        var profile = Regex.Matches(profiles, @"^-+\s*$\s*^\s+(\S.*?)\s*$", RegexOptions.Multiline)
            .Select(m => m.Groups[1].Value).FirstOrDefault();
        if (string.IsNullOrEmpty(profile))
            throw new ModemException("No mobile broadband profile found. Connect once from Windows network settings first.");

        var output = await ModemStatusReader.RunAsync("netsh", $"mbn connect interface=\"{iface}\" connmode=name name=\"{profile}\"", ct);
        if (!await WaitForStateAsync(iface, connected: true, TimeSpan.FromSeconds(20), ct))
            throw new ModemException(Failure(output, "The data connection didn't come up. The network may have refused it."));
    }

    public static async Task DisconnectAsync(CancellationToken ct = default)
    {
        var iface = await GetInterfaceNameAsync(ct);
        var output = await ModemStatusReader.RunAsync("netsh", $"mbn disconnect interface=\"{iface}\"", ct);
        if (!await WaitForStateAsync(iface, connected: false, TimeSpan.FromSeconds(15), ct))
            throw new ModemException(Failure(output, "The data connection is still up."));
    }

    private static string Failure(string netshOutput, string fallback)
    {
        var text = netshOutput.Trim();
        return text.Length is > 0 and < 200 ? text : fallback;
    }

    private static async Task<string> GetInterfaceNameAsync(CancellationToken ct)
    {
        var text = await ModemStatusReader.RunAsync("netsh", "mbn show interfaces", ct);
        var name = Regex.Match(text, @"^\s*Name\s*:\s*(.+?)\s*$", RegexOptions.Multiline).Groups[1].Value;
        return name.Length > 0 ? name : throw new ModemException("No mobile broadband interface found.");
    }

    private static async Task<bool> WaitForStateAsync(string iface, bool connected, TimeSpan timeout, CancellationToken ct)
    {
        var until = DateTime.UtcNow + timeout;
        while (true)
        {
            var text = await ModemStatusReader.RunAsync("netsh", $"mbn show interfaces", ct);
            var isUp = Regex.IsMatch(text, @"^\s*State\s*:\s*Connected", RegexOptions.Multiline);
            if (isUp == connected) return true;
            if (DateTime.UtcNow >= until) return false;
            await Task.Delay(1000, ct);
        }
    }
}
