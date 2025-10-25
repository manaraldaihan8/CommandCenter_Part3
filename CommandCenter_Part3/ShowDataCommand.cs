using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenter_Part3
{
    public class ShowDataCommand : ICommand
    {
        public string Name => "show_data";
        public void Execute(CommandCenter center)
        {
            Console.WriteLine("\nCategory Data:");
            foreach (var pair in center.CategoryData)
            {
                Console.WriteLine($"[{pair.Key}]");
                foreach (var item in pair.Value)
                    Console.WriteLine($" - {item}");
            }
        }
    }
}

