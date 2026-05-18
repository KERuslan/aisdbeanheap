using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BinHeap
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var heap = new BinomialHeap<int>();

            Console.WriteLine("Вставка элементов");
            heap.Insert(5);
            heap.Insert(3);
            heap.Insert(7);
            heap.Insert(1);
            heap.Insert(9);
            heap.Insert(4);
            heap.Insert(2);

            Console.WriteLine($"Мин. элемент: {heap.FindMin()}");

            Console.WriteLine("Извлечение минимумов");
            while (!heap.IsEmpty())
            {
                int min = heap.ExtractMin();
                Console.WriteLine($"Извлечен {min}");
            }
        }
    }
}
