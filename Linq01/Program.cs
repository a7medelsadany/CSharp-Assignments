using  AssLinq01;

namespace AssLinq01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region var VS Dynamic => var is better than dynamic
            #region var[Error]
            //var Data = "ahmed";//compiler => detect datatype of variables
            //var x; xxxx
            //var x=null xxxx
            //Data = 5 xxxxx cannot change datatype of variable after declaration
            #endregion
            #region Dynamic[exepetion]
            //dynamic data = "ahmed";//CLR detect datatype of variables At RunTime
            //data=5; //can change datatype of variable after declaration
            //dynamic x; //can declare dynamic without initialization
            //dynamic x = null; //can declare dynamic with null initialization
            #endregion
            #endregion
            #region Anoymonus Type
            //var employee01 = new { id = 10, name = "ahmed", salary = 1000 };
            //var employee02 = new { Id = 10, name = "ahmed", salary = 1000 };
            //Console.WriteLine(employee01.GetType());
            //Console.WriteLine(employee02.GetType());

            ////to edit of salary of employee01
            //var employee03=employee01 with { salary = 2000 };
            #endregion
            #region Data setup
            //Console.WriteLine(ListGenerator.CustomersList[0]);
            #endregion
            #region Filtration-where
            #region fluent syntax
            //var result = ListGenerator.ProductsList.Where(x => x.UnitsInStock == 0);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region query syntax
            //var result=from p in ListGenerator.ProductsList
            //           where p.UnitsInStock==0
            //           select p;
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region indexed where[with fluent only]
            //var result = ListGenerator.ProductsList.Where((p, I) => I < 10 && p.UnitsInStock ==0);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #endregion

            #region Part02 LINQ - Restriction Operators 
            #region Q1-Find all products that are out of stock. 
            //var result = ListGenerator.ProductsList.Where(x => x.UnitsInStock == 0);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Q2- Find all products that are in stock and cost more than 3.00 per unit. 
            //var result = ListGenerator.ProductsList.Where(x => x.UnitsInStock > 1 && x.UnitPrice > 3.00M);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Q3- Returns digits whose name is shorter than their value. 
            //String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var result = Arr.Where((x, index) => x.Length < index);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #endregion

        }
    }
}
