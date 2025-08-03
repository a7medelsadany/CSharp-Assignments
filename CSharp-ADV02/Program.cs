using System.Globalization;
using static C__ADV02.Rangee;

namespace C__ADV02
{

    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1.Bubble sort
            //explanation:The optimization adds a flag to stop the loop early if no swaps happen,
            //meaning the array is already sorted.


            //int[] arr = { 5, 1, 4, 2, 8 };

            //Console.WriteLine("Before ");
            //foreach (int a in arr)
            //    Console.Write(a + " ");

            //BubbleSort.OptimizedBubbleSort(arr);

            //Console.WriteLine("\nAfter");
            //foreach (int a in arr)
            //    Console.Write(a + " ");
            #endregion
            #region Q2.a generic Range<T> 
            Range<int> intRange = new Range<int>(10, 20);
            Console.WriteLine("Is 15 in range? " + intRange.IsInRange(15));
            Console.WriteLine("Length: " + intRange.Length());

            Range<double> doubleRange = new Range<double>(2.5, 5.0);
            Console.WriteLine("Is 3.3 in range? " + doubleRange.IsInRange(2.3));
            Console.WriteLine("Length: " + doubleRange.Length());
            #endregion
        }
    }
}
