using System;
using System.Collections.Generic;
using System.Text;

namespace SystemSRV
{
    public interface IUserRepo
    {
        public User GetUserById(int userid);
    }
}
