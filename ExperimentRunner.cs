using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BinHeap
{
    public class ExperimentResult
    {
        public int OperationNumber { get; set; }
        public long ElapsedTicks { get; set; }
        public double ElapsedMs { get; set; }
        public long ComparisonCount { get; set; }
        public long AssignmentCount { get; set; }
        public long LinkCount { get; set; }
        public long TotalOperations => ComparisonCount + AssignmentCount + LinkCount;
    }

    public static class ExperimentRunner
    {
        private static readonly Random Rng = new Random(42);

        public static void Run()
        {
            const int arraySize = 10000;
            const int searchCount = 100;
            const int deleteCount = 1000;

            Console.WriteLine("Генерация массива из 10000 случайных целых чисел");
            int[] data = GenerateRandomArray(arraySize, 0, 100000);
            string insertFile = "insert_results.csv";
            string searchFile = "search_results.csv";
            string deleteFile = "delete_results.csv";
            Console.WriteLine("Добавление 10000 элементов");
            var heap = new BinomialHeap<int>();
            var insertResults = new List<ExperimentResult>();

            for (int i = 0; i < data.Length; i++)
            {
                heap.ResetCounters();
                var sw = Stopwatch.StartNew();
                heap.Insert(data[i]);
                sw.Stop();

                insertResults.Add(new ExperimentResult
                {
                    OperationNumber = i + 1,
                    ElapsedTicks = sw.ElapsedTicks,
                    ElapsedMs = sw.Elapsed.TotalMilliseconds,
                    ComparisonCount = heap.ComparisonCount,
                    AssignmentCount = heap.AssignmentCount,
                    LinkCount = heap.LinkCount
                });
            }

            SaveResults(insertFile, insertResults);
            Console.WriteLine($"Результаты сохранены в {insertFile}");
            Console.WriteLine("Поиск 100 случайных элементов");
            int[] searchElements = SelectRandomElements(data, searchCount);
            var searchResults = new List<ExperimentResult>();

            for (int i = 0; i < searchElements.Length; i++)
            {
                heap.ResetCounters();
                var sw = Stopwatch.StartNew();
                bool found = heap.Contains(searchElements[i]);
                sw.Stop();

                searchResults.Add(new ExperimentResult
                {
                    OperationNumber = i + 1,
                    ElapsedTicks = sw.ElapsedTicks,
                    ElapsedMs = sw.Elapsed.TotalMilliseconds,
                    ComparisonCount = heap.ComparisonCount,
                    AssignmentCount = heap.AssignmentCount,
                    LinkCount = heap.LinkCount
                });
            }

            SaveResults(searchFile, searchResults);
            Console.WriteLine($"Результаты сохранены в {searchFile}");
            Console.WriteLine("Удаление 1000 случайных элементов");
            int[] deleteElements = SelectRandomElements(data, deleteCount);
            var deleteResults = new List<ExperimentResult>();

            for (int i = 0; i < deleteElements.Length; i++)
            {
                heap.ResetCounters();
                var sw = Stopwatch.StartNew();
                bool deleted = heap.Delete(deleteElements[i]);
                sw.Stop();

                deleteResults.Add(new ExperimentResult
                {
                    OperationNumber = i + 1,
                    ElapsedTicks = sw.ElapsedTicks,
                    ElapsedMs = sw.Elapsed.TotalMilliseconds,
                    ComparisonCount = heap.ComparisonCount,
                    AssignmentCount = heap.AssignmentCount,
                    LinkCount = heap.LinkCount
                });
            }

            SaveResults(deleteFile, deleteResults);
            Console.WriteLine($"Результаты сохранены в {deleteFile}");
            Console.WriteLine("РЕДНИЕ ЗНАЧЕНИЯ");

            PrintAverage("Вставка", insertResults);
            PrintAverage("Поиск", searchResults);
            PrintAverage("Удаление", deleteResults);

            Console.WriteLine("Оценка сложности");
            Console.WriteLine("Теоретическая сложность:");
            Console.WriteLine("  Вставка:  O(log n) амортизированно, O(1) в среднем");
            Console.WriteLine("  Поиск:    O(n) в худшем случае (куча не оптимизирована для поиска)");
            Console.WriteLine("  Удаление: O(log n)");
        }

        private static int[] GenerateRandomArray(int size, int minVal, int maxVal)
        {
            int[] arr = new int[size];
            for (int i = 0; i < size; i++)
                arr[i] = Rng.Next(minVal, maxVal);
            return arr;
        }

        private static int[] SelectRandomElements(int[] source, int count)
        {
            var indices = new HashSet<int>();
            while (indices.Count < count)
                indices.Add(Rng.Next(source.Length));

            return indices.Select(i => source[i]).ToArray();
        }

        private static void SaveResults(string filePath, List<ExperimentResult> results)
        {
            using (var writer = new StreamWriter(filePath))
            {
                writer.WriteLine("Номер,Тики,Миллисекунды,Сравнения,Присваивания,Связывания,ВсегоОпераций");
                foreach (var r in results)
                {
                    writer.WriteLine($"{r.OperationNumber},{r.ElapsedTicks},{r.ElapsedMs:F6}," +
                        $"{r.ComparisonCount},{r.AssignmentCount},{r.LinkCount},{r.TotalOperations}");
                }
            }
        }

        private static void PrintAverage(string operation, List<ExperimentResult> results)
        {
            double avgMs = results.Average(r => r.ElapsedMs);
            double avgOps = results.Average(r => r.TotalOperations);
            double avgComp = results.Average(r => r.ComparisonCount);
            double avgAssign = results.Average(r => r.AssignmentCount);
            double avgLink = results.Average(r => r.LinkCount);

            Console.WriteLine($"{operation}:");
            Console.WriteLine($"Среднее время:{avgMs:F6} мс");
            Console.WriteLine($"Среднее операций: {avgOps:F2}");
            Console.WriteLine($" - сравнений: {avgComp:F2}");
            Console.WriteLine($" - присваиваний: {avgAssign:F2}");
            Console.WriteLine($" - связываний:{avgLink:F2}");
        }
    }
}
