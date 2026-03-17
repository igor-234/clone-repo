using System;
using System.Collections.Generic;
using System.Text;

namespace SystemSRV
{
    public interface IMessageSender
    {
        public void SendMessage(string recipient, string message);
    }
}
