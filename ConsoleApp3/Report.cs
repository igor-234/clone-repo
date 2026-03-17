using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    public class Report
    {
        private readonly List<string> _parts = new();
        public void AddPart(string part)
        {
            _parts.Add(part);
        }

        public void DisplayReport()
        {
            Console.WriteLine("\nНачало отчета");
            foreach(var item in _parts)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Конец отчета");
        }
    }
}
