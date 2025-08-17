namespace Linq02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Ass02
            #region element
            #region Q1-Find the first product that is out of stock.
            //var result = ListGenerator.ProductsList.First(p => p.UnitsInStock == 0);
            //Console.WriteLine(result);

            #endregion
            #region Q2.Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            //var result = ListGenerator.ProductsList.FirstOrDefault(p => p.UnitPrice > 1000m);
            //Console.WriteLine(result?.ProductName??"null");
            #endregion
            #region Q3.Retrieve the second number greater than 5 
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Where(x => x > 5).ElementAtOrDefault(1);
            //Console.WriteLine(result);

            #endregion
            #endregion
            #region Aggregate Operators
            #region Q1.Uses Count to get the number of odd numbers in the array
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Where(x => x % 2 == 1).Count();
            //Console.WriteLine(result);
            #endregion
            #region Q2.

            #endregion
            #region Q4.Get the total of the numbers in an array
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Count();
            //Console.WriteLine(result);
            #endregion
            #region Q5.Get the total number of characters of all words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //var result=words.Sum(x=>x.Length);
            //Console.WriteLine(result);
            #endregion
            #region Q6.Get the length of the shortest word in dictionary_english.txt
            //string[]words=File.ReadAllLines("dictionary_english.txt");
            //var result=words.Min(x => x.Length);
            //Console.WriteLine(result);
            #endregion
            #region Q7.Get the length of the longest word in dictionary_english.txt
            //string[]words=File.ReadAllLines("dictionary_english.txt");
            //var result=words.Max(x => x.Length);
            //Console.WriteLine(result);
            #endregion
            #region Q8.Get the average length of the  word in dictionary_english.txt
            //string[]words=File.ReadAllLines("dictionary_english.txt");
            //var result=words.Average(x => x.Length);
            //Console.WriteLine(result);
            #endregion
            #endregion
            #region Ordering Operators
            #region Q1.Sort a list of products by name
            //var result = ListGenerator.ProductsList.OrderBy(p => p.ProductName);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Q3.Sort a list of products by units in stock from highest to lowest.
            //var result = ListGenerator.ProductsList.OrderByDescending(p => p.UnitsInStock);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Q4.Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var result = Arr.OrderBy(s => s.Length).ThenBy(s => s);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Q5.Sort a list of products, first by category, and then by unit price, from highest to lowest
            //var result = ListGenerator.ProductsList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Q6.Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var result = Arr.Where(w =>w.Length>1 && w[1] == 'i').Reverse();
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #endregion
            #region Transformation operators
            #region Q1.Return a sequence of just the names of a list of products.
            //var result = ListGenerator.ProductsList.Select(p => p.ProductName);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion
            #region Q3.Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.
            //var result = ListGenerator.ProductsList.Select(p => new
            //{
            //    p.ProductID,
            //    p.ProductName,
            //    price=p.UnitPrice
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item); 
            //}
            #endregion
            #region Q4. Determine if the value of int in an array matches their position in the array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Select((n, I)=>n==I?$"{n} : true":$"{n} : false");
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion
            #region Q5.Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };
            //var result=numbersA.SelectMany(a => numbersB, (a, b) =>a<b?$"{a} is less than {b}":null);
            //foreach (var item in result)
            //{
            //    if (item != null)
            //    {
            //        Console.WriteLine(item);
            //    }
            //}

            #endregion
            #endregion
            #endregion

            #region Task
            //List<string> names = new List<string>
            //{
            //    "Ahmed","Ali","Mona","Sara","Omar","Samir","Salma","Mostafa"
            //};
            //List<int> numbers = new List<int> { 10, 3, 7, 15, 22, 5, 8, 30 };

            #region 1-filtration
            #region 1 names start with S
            //var result = names.Where(n => n.StartsWith("S"));
            //foreach(var item in result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion
            #region 2 numbers>10
            //var result = numbers.Where(n => n > 10);
            //foreach (int n in result)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            #endregion
            #region 2-Element
            #region 1 first element at list
            //var result = names.First();
            //Console.WriteLine(result);
            #endregion
            #region 2 last element at list
            //var result = names.Last();
            //Console.WriteLine(result);
            #endregion
            #region 3 
            //var result = numbers.FirstOrDefault(n => n > 20);
            //Console.WriteLine(result==0?-1:result);
            #endregion
            #endregion
            #region Generation
            //var result = Enumerable.Range(1, 5).Select(n => n * 2);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region ordering
            #region Q1
            //var result = ListGenerator.ProductsList.OrderBy(p => p.ProductName);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}  
            #endregion
            #region Q2
            //var result = ListGenerator.ProductsList.OrderByDescending(p => p.ProductID);
            //foreach(var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion
            #endregion
            #endregion

        }
    }
}
