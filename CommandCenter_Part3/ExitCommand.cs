using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenter_Part3
{
    public class ExitCommand : ICommand
    {
        public string Name => "exit";
        public void Execute(CommandCenter center)
        {
            Console.WriteLine("Exiting Command Center...");
            center.Stop();
        }
    }
}
