using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenter_Part3
{
    public class AddDataCommand : ICommand
    {
        public string Name => "add_data";
        public void Execute(CommandCenter center)
        {
            Console.Write("Enter category name: ");
            string category = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Enter item to add: ");
            string item = Console.ReadLine()?.Trim() ?? "";

            if (!center.CategoryData.ContainsKey(category))
                center.CategoryData[category] = new List<string>();

            center.CategoryData[category].Add(item);
            Console.WriteLine($"Added '{item}' to '{category}' successfully!");
        }
    }
}
