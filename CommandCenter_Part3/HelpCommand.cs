using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenter_Part3
{
    public class HelpCommand : ICommand
    {
        public string Name => "help";
        public void Execute(CommandCenter center)
        {
            Console.WriteLine("\nAvailable Commands:");
            Console.WriteLine(" help - Show this menu");
            Console.WriteLine(" set_name - Change username");
            Console.WriteLine(" status - Show current status");
            Console.WriteLine(" add_data - Add data to a category");
            Console.WriteLine(" show_data - Show stored data");
            Console.WriteLine(" exit - Exit program");
        }
    }
}
