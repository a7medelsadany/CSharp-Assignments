using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_C_Sharp_Adv01
{
    internal class Helper
    {
        #region before generic[swap]
        //public static void swap(ref int a, ref int b)
        //{
        //    int temp = a;
        //    a = b;
        //    b = temp;
        //}
        #endregion
        #region after generic [swap]
        //    public static void swap<T>(ref T a,ref T b)
        //{
        //    T temp = a;
        //    a = b;
        //    b = temp;
        //}
        #endregion
        #region linear search
        //public static int searchArray<T>(T[] names, T value)
        //{
        //    if (names is not null)
        //    {
        //        for (int i = 0; i < names.Length; i++)
        //        {
        //            if (value.Equals(names[i]))
        //            {
        //                return i;
        //            }
        //        }
        //    }
        //    return -1;
        //}
        #endregion
    }
}
