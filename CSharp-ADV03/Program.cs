using System.Collections;
using System.Threading.Channels;

namespace C__ADV03
{
    internal class Program
    {
        #region Q6
        //static void RemoveOddNumbers(ArrayList list)
        //{
        //    for (int i = list.Count - 1; i >= 0; i--)
        //    {
        //        if ((int)list[i] % 2 != 0) 
        //        {
        //            list.RemoveAt(i); 
        //        }
        //    }
        //} 
        #endregion
        #region Q10

        //static void FindSubListWithSum(ArrayList list, int target)
        //{
        //    for (int start = 0; start < list.Count; start++)
        //    {
        //        int sum = 0;
        //        for (int end = start; end < list.Count; end++)
        //        {
        //            sum += (int)list[end];

        //            if (sum == target)
        //            {

        //                for (int k = start; k <= end; k++)
        //                {
        //                    Console.Write(list[k]);
        //                    if (k < end) Console.Write(", ");
        //                }
        //                return;
        //            }
        //        }
        //    }

        //    Console.WriteLine("No sublist found");
        //} 
        #endregion
        static void Main(string[] args)
        {
            #region Q1.array  consists of  numbers with size N and number of queries
            //Console.WriteLine("enter size of array");
            //int.TryParse(Console.ReadLine(), out int size);
            //int[] arr = new int[size];

            //Console.WriteLine("enter number of queries");
            //int.TryParse(Console.ReadLine(), out int queries);

            //Console.WriteLine("enter elements of array");
            //for (int i = 0; i < size; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out arr[i]);
            //}

            //Console.WriteLine("Enter queries:");
            //for (int i = 0; i < queries; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out int x); 
            //    int count = 0;

            //    for (int j = 0; j < size; j++)
            //    {
            //        if (arr[j] > x)
            //            count++;
            //    }

            //    Console.WriteLine(count);
            //} 
            #endregion
            #region Q2.Determine if it's palindrome or not
            //Console.WriteLine("Enter number of elements:");
            //int.TryParse(Console.ReadLine(), out int number);

            //Console.WriteLine("Enter array of numbers:");
            //int[] arr = new int[number];

            //for (int i = 0; i < number; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out arr[i]);
            //}

            //int[] reversed = arr.Reverse().ToArray();

            //for (int i = 0; i < number; i++)
            //{
            //    if (arr[i] != reversed[i])
            //    {
            //        Console.WriteLine("NO");
            //        break;
            //    }
            //    else
            //    {
            //        Console.WriteLine("YES");
            //        break;
            //    }
            //}
            #endregion
            #region Q3.reverse the elements of a queue using a stack
            //Queue<int> queue = new Queue<int>();
            //queue.Enqueue(1);
            //queue.Enqueue(2);
            //queue.Enqueue(3);
            //int[] arr= queue.ToArray();
            //Stack<int> stack = new Stack<int>(arr);
            //foreach(int item in stack)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion
            #region Q6.remove all odd numbers
            //ArrayList numbers = new ArrayList() { 1, 2, 3, 4, 5, 6};

            //Console.WriteLine("Original list:");
            //foreach (var num in numbers)
            //{
            //    Console.Write($"{num} ");
            //}

            //RemoveOddNumbers(numbers);

            //Console.WriteLine("\nList after removing odd numbers:");
            //foreach (var num in numbers)
            //{
            //    Console.Write($"{num} ");

            //        }
            #endregion
            #region Q7.queue that can hold different data types
            //Queue<object> queue = new Queue<object>();
            //queue.Enqueue(1);
            //queue.Enqueue("apple");
            //queue.Enqueue(3.14);
            //foreach (var q in queue)
            //{
            //    Console.WriteLine(q);
            //}
            #endregion
            #region Q10.find if there is a contiguous sub list that sums up to the target
            //ArrayList numbers = new ArrayList() { 1, 2, 3, 7, 5 };
            //int target = 12;

            //FindSubListWithSum(numbers, target); 
            #endregion
        }
    }
}
