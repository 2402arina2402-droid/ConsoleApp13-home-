using System.Diagnostics;

namespace ConsoleApp13_home_
{
    // task 1
    class Play : IDisposable
    {
        public string Name { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public int Year { get; set; }

        public Play(string name, string author, string genre, int year)
        {
            Name = name;
            Author = author;
            Genre = genre;
            Year = year;
        }

        public void Show()
        {
            Console.WriteLine($"Play: {Name}");
            Console.WriteLine($"Author: {Author}");
            Console.WriteLine($"Genre: {Genre}");
            Console.WriteLine($"Year: {Year}");
        }

        public void Dispose()
        {
            Console.WriteLine($"Dispose: {Name}");
        }

        ~Play()
        {
            Console.WriteLine($"Destructor: {Name}");
        }
    }

    // Task 2 
    class Store : IDisposable
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string Type { get; set; }

        public Store(string name, string address, string type)
        {
            Name = name;
            Address = address;
            Type = type;
        }

        public void Show()
        {
            Console.WriteLine($"Store: {Name}");
            Console.WriteLine($"Address: {Address}");
            Console.WriteLine($"Type: {Type}");
        }

        public void Dispose()
        {
            Console.WriteLine($"Dispose: {Name}");
        }

        ~Store()
        {
            Console.WriteLine($"Destructor: {Name}");
        }
    }

    // task 4
    class MemoryAllocator : IDisposable
    {
        private int[][] arrays;

        public MemoryAllocator(int size)
        {
            arrays = new int[size][];
        }

        public void AllocateMemory()
        {
            Stopwatch stopwatch = new Stopwatch();

            stopwatch.Start();

            for (int i = 0; i < arrays.Length; i++)
            {
                arrays[i] = new int[100];
            }

            stopwatch.Stop();

            Console.WriteLine($"Allocation time: {stopwatch.ElapsedMilliseconds} ms");

            Console.WriteLine($"Generation: {GC.GetGeneration(arrays)}");
        }

        public void SimulateWork()
        {
            Stopwatch stopwatch = new Stopwatch();

            stopwatch.Start();

            for (int i = 0; i < arrays.Length; i += 2)
            {
                arrays[i] = null;
            }

            stopwatch.Stop();

            Console.WriteLine($"Delete time: {stopwatch.ElapsedMilliseconds} ms");
        }

        public void CollectGarbage()
        {
            Stopwatch stopwatch = new Stopwatch();

            stopwatch.Start();

            GC.Collect();
            GC.WaitForPendingFinalizers();

            stopwatch.Stop();

            Console.WriteLine($"GC time: {stopwatch.ElapsedMilliseconds} ms");
            Console.WriteLine($"Generation after GC: {GC.GetGeneration(arrays)}");
        }

        public void Dispose()
        {
            arrays = null;
            Console.WriteLine("Dispose executed");
        }

        ~MemoryAllocator()
        {
            Console.WriteLine("Destructor executed");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // task 1
            Play play = new Play(
               "Forest Song",
               "Lesya Ukrainka",
               "Drama",
               1911);

            play.Show();
            play.Dispose();

            Console.WriteLine();

            // task 2
            Store store = new Store(
                "ATB",
                "Kyiv",
                "Food");

            store.Show();
            store.Dispose();
            Console.WriteLine();
            play = null;
            store = null;

            GC.Collect();
            GC.WaitForPendingFinalizers();

            Console.WriteLine("End of program");

            // task 4
            Console.WriteLine("Test 1");

            MemoryAllocator allocator1 = new MemoryAllocator(100000);
            allocator1.AllocateMemory();
            allocator1.SimulateWork();
            allocator1.CollectGarbage();
            allocator1.Dispose();

            Console.WriteLine();

            Console.WriteLine("Test 2");

            MemoryAllocator allocator2 = new MemoryAllocator(500000);
            allocator2.AllocateMemory();
            allocator2.SimulateWork();
            allocator2.CollectGarbage();
            allocator2.Dispose();

            Console.WriteLine();

            Console.WriteLine("Test 3");

            MemoryAllocator allocator3 = new MemoryAllocator(1000000);
            allocator3.AllocateMemory();
            allocator3.SimulateWork();
            allocator3.CollectGarbage();
            allocator3.Dispose();

            allocator1 = null;
            allocator2 = null;
            allocator3 = null;

            GC.Collect();
            GC.WaitForPendingFinalizers();

            Console.WriteLine("End");
        }
    }
}
