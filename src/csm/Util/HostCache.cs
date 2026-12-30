using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;

namespace CSM.Util
{
    public class HostCache
    {
        private static readonly TimeSpan SuccessLifetime = TimeSpan.FromMinutes(5);
        private static readonly TimeSpan FailureLifetime = TimeSpan.FromSeconds(30);

        private readonly Func<string, IPAddress> _resolver;
        private readonly Func<DateTime> _clock;
        private readonly Dictionary<string, Entry> _entries = new Dictionary<string, Entry>();

        public HostCache(Func<string, IPAddress> resolver) : this(resolver, () => DateTime.UtcNow)
        {
        }

        public HostCache(Func<string, IPAddress> resolver, Func<DateTime> clock)
        {
            _resolver = resolver;
            _clock = clock;
        }

        public IPAddress Get(string host)
        {
            Entry entry;
            bool refresh = false;
            lock (_entries)
            {
                if (_entries.TryGetValue(host, out entry) && !entry.Refreshing && _clock() >= entry.Expires)
                {
                    entry.Refreshing = true;
                    refresh = true;
                }
            }

            if (entry == null)
            {
                entry = Resolve(host);
            }
            else if (refresh)
            {
                ThreadPool.QueueUserWorkItem(state => Resolve(host));
            }

            if (entry.Address == null)
            {
                throw new InvalidOperationException($"Could not resolve host {host}: {entry.Error}");
            }

            return entry.Address;
        }

        private Entry Resolve(string host)
        {
            IPAddress address = null;
            string error = "No IPv4 address found";
            try
            {
                address = _resolver(host);
            }
            catch (Exception e)
            {
                error = e.Message;
            }

            lock (_entries)
            {
                bool success = address != null;
                if (!success && _entries.TryGetValue(host, out Entry previous))
                {
                    address = previous.Address;
                }

                Entry entry = new Entry
                {
                    Address = address,
                    Error = error,
                    Expires = _clock() + (success ? SuccessLifetime : FailureLifetime)
                };
                _entries[host] = entry;
                return entry;
            }
        }

        private class Entry
        {
            public IPAddress Address;
            public string Error;
            public DateTime Expires;
            public bool Refreshing;
        }
    }
}
