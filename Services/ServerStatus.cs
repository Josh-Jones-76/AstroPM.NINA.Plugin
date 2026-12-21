using System;
using System.Net.Sockets;

namespace AstroPM.NINA.Plugin.Services
{
    /// <summary>
    /// "astro-pm.com itself is down" — as opposed to the user's own network (VPN / firewall /
    /// antivirus) blocking NINA. Mirrors the desktop app's ServerStatus so both show the same
    /// notice for a server outage (host web service outage 12/21/26).
    /// </summary>
    internal static class ServerStatus
    {
        public const string Title = "Clouds have rolled in over the Astro PM server.";
        public const string Detail = "We're working on it. Please check back in a few minutes.";
        public const string DownMessage = Title + " " + Detail;

        /// <summary>True when the connection was refused (the request reached our machine and
        /// nothing was listening) or the server answered with something that is not our JSON.
        /// Timeouts and DNS / unreachable failures are NOT included — usually the user's network.</summary>
        public static bool IsServerDown(Exception ex)
        {
            for (var e = ex; e != null; e = e.InnerException)
            {
                if (e is SocketException se && se.SocketErrorCode == SocketError.ConnectionRefused) return true;
                if (e is Newtonsoft.Json.JsonException) return true;
            }
            return false;
        }
    }
}
