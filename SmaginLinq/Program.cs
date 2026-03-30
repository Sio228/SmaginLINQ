using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace modestov_linq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите имя файла: ");
            string file = Console.ReadLine();

            if (!File.Exists(file))
            {
                Console.WriteLine("Файл не найден");
                return;
            }

            var people = File.ReadAllLines(file)
                .Select(line =>
                {
                    var p = line.Split(' ');
                    return new
                    {
                        FIO = p[0] + " " + p[1] + " " + p[2],
                        Age = int.Parse(p[3]),
                        Weight = int.Parse(p[4])
                    };
                });

            var young = people.Where(p => p.Age < 40);

            Console.WriteLine("\nЛюди младше 40:\n");

            foreach (var p in young)
            {
                Console.WriteLine($"{p.FIO} {p.Age} {p.Weight}");
            }

            Console.ReadKey();
        }
    }

}