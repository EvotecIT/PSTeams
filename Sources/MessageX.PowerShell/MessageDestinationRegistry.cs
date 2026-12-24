using System.Collections.Concurrent;

namespace MessageX.PowerShell;

/// <summary>Holds named destinations in memory for the current PowerShell process.</summary>
internal static class MessageDestinationRegistry {
    private static readonly ConcurrentDictionary<string, Registration> Registrations =
        new(StringComparer.OrdinalIgnoreCase);

    public static void Set(IMessageDestination destination, IDisposable? ownedClient) {
        var registration = new Registration(destination, ownedClient);
        Registrations.AddOrUpdate(destination.Name, registration, (_, previous) => {
            if (!ReferenceEquals(previous, registration)) {
                previous.OwnedClient?.Dispose();
            }
            return registration;
        });
    }

    public static IMessageDestination? Find(string name) =>
        Registrations.TryGetValue(name.Trim(), out var registration) ? registration.Destination : null;

    public static IEnumerable<IMessageDestination> All() =>
        Registrations.Values.Select(static item => item.Destination)
            .OrderBy(static item => item.Name, StringComparer.OrdinalIgnoreCase);

    public static bool Remove(string name) {
        if (!Registrations.TryRemove(name.Trim(), out var registration)) {
            return false;
        }
        registration.OwnedClient?.Dispose();
        return true;
    }

    private sealed class Registration {
        public Registration(IMessageDestination destination, IDisposable? ownedClient) {
            Destination = destination;
            OwnedClient = ownedClient;
        }

        public IMessageDestination Destination { get; }
        public IDisposable? OwnedClient { get; }
    }
}
