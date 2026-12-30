using System;
using System.Collections.Generic;
using System.Linq;
using CSM.GS.Commands;
using CSM.GS.Commands.Data.ApiServer;

namespace CSM.GS.Helpers
{
    public static class ServerListBuilder
    {
        public const int MaxMessageSize = 1400;
        public const int MaxNameLength = 48;

        private static readonly TimeSpan RotationInterval = TimeSpan.FromMinutes(2);

        public static ServerListResultCommand Build(IEnumerable<Server> servers, DateTime now)
        {
            Random random = new((int)(now.Ticks / RotationInterval.Ticks));
            Server[] candidates = servers
                .OrderBy(server => server.Token, StringComparer.Ordinal)
                .Select(server => (server, order: random.Next()))
                .OrderBy(entry => entry.server.MaxPlayers > 0 && entry.server.CurrentPlayers >= entry.server.MaxPlayers)
                .ThenBy(entry => entry.order)
                .Select(entry => entry.server)
                .ToArray();

            List<PublicServerEntry> entries = new();
            foreach (Server server in candidates)
            {
                entries.Add(new PublicServerEntry
                {
                    Name = Shorten(server.ServerName),
                    CurrentPlayers = server.CurrentPlayers,
                    MaxPlayers = server.MaxPlayers,
                    HasPassword = server.HasPassword,
                    ServerToken = server.Token
                });

                if (ApiCommand.Serialize(new ServerListResultCommand { Servers = entries.ToArray() }).Length > MaxMessageSize)
                {
                    entries.RemoveAt(entries.Count - 1);
                }
            }

            return new ServerListResultCommand { Servers = entries.ToArray() };
        }

        private static string Shorten(string name)
        {
            if (name == null || name.Length <= MaxNameLength)
                return name;

            int length = char.IsHighSurrogate(name[MaxNameLength - 1]) ? MaxNameLength - 1 : MaxNameLength;
            return name.Substring(0, length);
        }
    }
}
