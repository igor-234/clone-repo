using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    class ClientRepositoryProxy : IClientRepository
    {
        private readonly IClientRepository _realClientRepository;
        private Dictionary<int, Client> _cache;

        public ClientRepositoryProxy(IClientRepository realRepository)
        {
            _realClientRepository = realRepository;
            _cache = new Dictionary<int, Client>();
        }

        public IEnumerable<Client> GetAll()
        {
            return _realClientRepository.GetAll();
        }

        public Client GetById(int id)
        {
           if( _cache.TryGetValue(id,out var cacheClient))
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"[Proxy] Клиент с ID = {id} найден в кэше");
                Console.ResetColor();
                return cacheClient;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[Proxy] Клиент с ID = {id} не найден в кэше");
            Console.ResetColor();
            var client = _realClientRepository.GetById(id);
            if( client != null )
            {
                _cache[id] = client;
            }
            return client;
        }

        public void Add(Client entity)
        {
            _realClientRepository.Add(entity);

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("[Proxy] Кэш очищен из-за добавления новой записи");
            Console.ResetColor();
            _cache.Clear();
        }

        public Task SaveAsync()
        {
            return _realClientRepository.SaveAsync();
        }
        public int GetNextId()
        {
            return _cache.Keys.Max() + 1;
        }
    }
}
