using System.Collections;

namespace C__ADV04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Demo session03
            #region 1-Hash Table
            //Hashtable phoneBook = new Hashtable(new StringEqualityComperer())
            //{
            //    { "ahmed", "111" },
            //    { "mohamed", "222" },
            //    { "sayed", "333"}
            //};
            #region Intro
            //phoneBook.Add("ahmed", "111");
            //phoneBook.Add("mohamed", "222");
            //phoneBook.Add("sayed", "333");
            //    foreach (DictionaryEntry item in phoneBook)
            //{
            //    Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
            //}
            #endregion
            #region indexer
            //if(!phoneBook.ContainsKey("mona"))
            //{
            //    phoneBook["mona"] = 423;
            //}
            //else
            //{
            //    Console.WriteLine("mona is not in the phone book");
            //}
            //Console.WriteLine(phoneBook["mona"]);
            #endregion
            #region addElement
            //phoneBook.Add("Ahmed", "444");
            #endregion
            #endregion
            #region 2-Dictionary
            //Dictionary<string, int> phoneBook = new Dictionary<string, int>()
            //{
            //    { "ahmed", 111 },
            //    { "mohamed", 222 },
            //    { "sayed", 333 }
            //};
            //KeyValuePair<string, int>[] array =
            //{
            //    new ("ahmed",111),
            //    new("sayed", 333 ),
            //    new KeyValuePair<string, int>("mona",231)
            //};   
            //phoneBook=new Dictionary<string, int>(array,new StringEqualityComperer());
            //foreach (var item in phoneBook)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region 3-sortedDictionary
            //SortedDictionary<string, int> phoneBook = new SortedDictionary<string, int>(new StringComparer())
            //{
            //    {"ahmed",40 },
            //    {"mohamed",20 },
            //    {"sayed",30 }
            //    ////["mona"]=31,
            //};
            //foreach (var phone in phoneBook) {
            //    Console.WriteLine(phone);
            //}

            #endregion
            #region 4-sortList
            //SortedList<string, int> phoneBook = new SortedList<string, int>()
            //{
            //    {"ahmed",43 },
            //    {"mona",42 },
            //    {"aya",432 }
            //};
            //int number = phoneBook.GetValueAtIndex(2);
            //Console.WriteLine(number);

            //string name = phoneBook.GetKeyAtIndex(2);
            //Console.WriteLine(name);
            //foreach(var phone in phoneBook)
            //{
            //    Console.WriteLine(phone);
            //}
            #endregion
            #region 5-Hashset

            #endregion
            #endregion
        }
    }
}
