using System;
using System.Collections.Generic;
using System.Text;
using static ConsoleApp3.Program;

namespace ConsoleApp3
{
    public sealed class CrmService : IClientReader, IClientWriter, IOrderReader , IOrderWriter
    {
        private readonly IClientRepository _clientRepository;
        private readonly IOrderRepository _orderRepository;

        private static readonly Lazy<CrmService> lazy = new Lazy<CrmService>(() =>
        {
            var clientStorage = new JsonFileStorage<Client>("clients.json");
            var orderStorage = new JsonFileStorage<Order>("order.json");

            var realClientRepo = new ClientRepository(clientStorage);
            var ClientRepoProxy = new ClientRepositoryProxy(realClientRepo);
            var orderRepo = new OrderRepository(orderStorage);
            return new CrmService(ClientRepoProxy, orderRepo);
        });
        

        public static CrmService Instance => lazy.Value;
        public event Action<Client> ClientAdded;
        public IEnumerable<Order> GetAllOrders() => _orderRepository.GetAll();
        public IEnumerable<Client> FindClients(IClientSearchStrategy strategy)
        {
            return _clientRepository.GetAll().Where(client=> strategy.isMatch(client));
        }

        private CrmService(IClientRepository clientRepository, IOrderRepository orderRepository)
        {
            _clientRepository = clientRepository;
            _orderRepository = orderRepository;
        }

        public Client AddClient(string Name, string Email)
        {
            Client client = new Client(_clientRepository.GetAll().Count() + 1, Name, Email, DateTime.Now);
            _clientRepository.Add(client);
            _clientRepository.SaveAsync();
            ClientAdded?.Invoke(client);
            return client;
        }


        public IEnumerable<Client> GetAllClients() => _clientRepository.GetAll();
        public delegate bool ClientFilter(Client client);
        public List<Client> FindClients(ClientFilter filter)
        {
            var result = new List<Client>();
            foreach (var client in _clientRepository.GetAll())
            {
                result.Add(client); 
            }
            return result;
        }

        public Order AddOrderForClient(int clientid, string description, decimal amount)
        {
            var nextId = _orderRepository.GetNextId();
            var order = new Order(nextId, clientid, description, amount, DateOnly.FromDateTime(DateTime.Now.AddDays(14)));
            _orderRepository.Add(order);
            _orderRepository.SaveAsync();
            return order;
        }
    }
}
