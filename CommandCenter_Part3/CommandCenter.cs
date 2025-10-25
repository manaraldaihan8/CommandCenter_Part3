using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenter_Part3
{
    public class CommandCenter
    {
        public string UserName { get; private set; }
        public bool IsOperational { get; private set; }
        public int CommandsProcessed { get; private set; }

        private readonly Dictionary<string, ICommand> _commands;
        public Dictionary<string, List<string>> CategoryData { get; private set; }

        public CommandCenter()
        {
            UserName = "Guest";
            IsOperational = true;
            CommandsProcessed = 0;

            CategoryData = new Dictionary<string, List<string>>();
            _commands = new Dictionary<string, ICommand>()
            {
                { "help", new HelpCommand() },
                { "status", new StatusCommand() },
                { "set_name", new SetNameCommand() },
                { "exit", new ExitCommand() },
                { "add_data", new AddDataCommand() },
                { "show_data", new ShowDataCommand() }
            };
        }

        public void Run()
        {
            Console.WriteLine("Welcome to the Command Center!");

            while (IsOperational)
            {
                Console.Write("\nEnter command: ");
                string input = Console.ReadLine()?.Trim().ToLower() ?? "";

                CommandsProcessed++;

                if (_commands.ContainsKey(input))
                    _commands[input].Execute(this);
                else
                    Console.WriteLine("Invalid command. Type 'help' to see options.");
            }
        }

        public void ShowStatus()
        {
            Console.WriteLine($"\nUser: {UserName}");
            Console.WriteLine($"Operational: {IsOperational}");
            Console.WriteLine($"Commands processed: {CommandsProcessed}");
        }

        public void SetUserName(string name) => UserName = name;
        public void Stop() => IsOperational = false;
    }
}

