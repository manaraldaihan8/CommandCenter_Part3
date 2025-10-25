using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenter_Part3
{
    public class StatusCommand : ICommand
    {
        public string Name => "status";
        public void Execute(CommandCenter center)
        {
            center.ShowStatus();
        }
    }
}

