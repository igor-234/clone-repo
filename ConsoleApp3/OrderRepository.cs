using System;
using System.Collections.Generic;
using System.Text;
using static ConsoleApp3.Program;

namespace ConsoleApp3
{
    class OrderRepository: BaseRepository<Order>, IOrderRepository
    {
        public OrderRepository(IStorage<Order> storage) : base(storage) { }
        public override Order GetById(int id)
        {
            return _items.FirstOrDefault(o => o.Id == id);
        }
    }
}
