using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class LegacyClientAdapter : IClientReader
    {
        private readonly LegacyClientService _adapters;
        public LegacyClientAdapter(LegacyClientService adapters)
        {
            _adapters = adapters;
        }

        public IEnumerable<Client> FindClients(IClientSearchStrategy strategy)
        {
           return Enumerable.Empty<Client>();
        }

        public IEnumerable<Client> GetAllClients()
        {
            Console.WriteLine("Adapter is Working");
            string legacyData = _adapters.GetClientService();
            var adaptedClients = new List<Client>();
            var clientsStrings = legacyData.Split(";");
            foreach (var clientStr in clientsStrings)
            {
                var parts = clientStr.Split(",");
                var client = new Client(int.Parse(parts[0]), parts[1], parts[2], DateTime.Now);
                adaptedClients.Add(client);
            }
            return adaptedClients;
        }

    }
}
