using System.Collections.Generic;
using System.Linq;

namespace AsuMech.Multiplayer;

// A server the plugin ships with, picked in Settings without typing an address. Dialed as wss://
// outright: each serves TLS, so the unencrypted fallback a bare address gets could only downgrade it.
public sealed record BuiltInRelay(BuiltInRelayChoice Choice, string Address, string Name, string Location, string Token)
{
    public string Url => "wss://" + Address;
}

public enum BuiltInRelayChoice
{
    Everscloset,
}

public static class DefaultRelay
{
    // Runs the upstream relay: takes no password and reads only the legacy header names (RelayHeaders).
    public static readonly BuiltInRelay Everscloset = new(BuiltInRelayChoice.Everscloset, "sim.everscloset.com", "Everscloset", "US East (Virginia)", "");

    public static readonly IReadOnlyList<BuiltInRelay> All = [Everscloset];

    public static string Address => Everscloset.Address;
    public static string Url => Everscloset.Url;
    public static string Location => Everscloset.Location;

    public static BuiltInRelay Of(BuiltInRelayChoice choice) => All.FirstOrDefault(r => r.Choice == choice) ?? Everscloset;

    public static BuiltInRelay? ForUrl(string url)
    {
        var origin = Configuration.OriginOf(url);
        return origin.Length == 0 ? null : All.FirstOrDefault(r => Configuration.OriginOf(r.Url) == origin);
    }
}
