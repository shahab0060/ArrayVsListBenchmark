using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using System.Collections.Generic;

namespace ArrayVsListBenchmark
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var summary = BenchmarkRunner.Run<ArrayVsList>();
            //How to use:
            //1:Open a new powershell windows
            //2:Navigate to the project destination by typing : cd ArrayVsListBenchmark
            //3:Run the project in release mode by typing : dotnet run -c Release
        }
    }

    [MemoryDiagnoser]
    public class ArrayVsList
    {
        private const int N = 1000000;
        private int[] _array;
        private List<int> _list;

        [GlobalSetup]
        public void Setup()
        {
            _array = new int[N];
            _list = new List<int>(N);

            for (int i = 0; i < N; i++)
            {
                _array[i] = i;
                _list.Add(i);
            }
        }

        [Benchmark(Description = "Array: Write")]
        public void Array_Write()
        {
            for (int i = 0; i < N; i++)
            {
                _array[i] = i;
            }
        }

        [Benchmark(Description = "List: Write")]
        public void List_Write()
        {
            for (int i = 0; i < N; i++)
            {
                _list[i] = i;
            }
        }

        [Benchmark(Description = "Array: Read")]
        public int Array_Read()
        {
            int sum = 0;
            for (int i = 0; i < N; i++)
            {
                sum += _array[i];
            }
            return sum;
        }

        [Benchmark(Description = "List: Read")]
        public int List_Read()
        {
            int sum = 0;
            for (int i = 0; i < N; i++)
            {
                sum += _list[i];
            }
            return sum;
        }

        [Benchmark(Description = "List: Add (with pre-allocated capacity)")]
        public void List_Add_PreAllocated()
        {
            var list = new List<int>(N);
            for (int i = 0; i < N; i++)
            {
                list.Add(i);
            }
        }

        [Benchmark(Description = "List: Add (without pre-allocated capacity)")]
        public void List_Add_Dynamic()
        {
            var list = new List<int>();
            for (int i = 0; i < N; i++)
            {
                list.Add(i);
            }
        }

        [Benchmark(Description = "Array: Iterate (foreach)")]
        public int Array_Iterate_Foreach()
        {
            int sum = 0;
            foreach (var item in _array)
            {
                sum += item;
            }
            return sum;
        }

        [Benchmark(Description = "List: Iterate (foreach)")]
        public int List_Iterate_Foreach()
        {
            int sum = 0;
            foreach (var item in _list)
            {
                sum += item;
            }
            return sum;
        }
    }
}
