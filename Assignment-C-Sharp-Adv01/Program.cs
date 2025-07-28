using System.Security.Cryptography.X509Certificates;

namespace Assignment_C_Sharp_Adv01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Demo
            #region before generic[swap]
            //int A = 2, B = 9;
            //Console.WriteLine($"A : {A}");
            //Console.WriteLine($"B : {B}");
            //Console.WriteLine("---swap---");
            //Helper.swap(ref A, ref B);
            //Console.WriteLine($"A : {A}");
            //Console.WriteLine($"B : {B}");
            #endregion
            #region After generic [swap]
            //double a = 4.5;
            //double b = 5.6;
            //Console.WriteLine($"a : {a}");
            //Console.WriteLine($"b : {b}");
            //Console.WriteLine("---swap---");
            //Helper.swap(ref a, ref b);
            //Console.WriteLine($"a : {a}");
            //Console.WriteLine($"b : {b}");

            #endregion
            #region linear search
            //string [] names = { "John", "Jane", "Doe", "Smith" };
            //int position = Helper.searchArray<string>(names, "Jane");
            //Console.WriteLine(position);
            #endregion
            #endregion
        }
    }
}
