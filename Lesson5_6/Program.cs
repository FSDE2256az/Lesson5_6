using System;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace Lesson5_6
{
    class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }


        public override string ToString()
        => $@"
Id: {Id}
Name: {Name}
";

    }

    record PersonRecord
    {
        public int Id { get; set; }
        public string Name { get; set; }

    }

    class Program
    {
        static void Main(string[] args)
        {
            ////////////////////////////////////////////////////////////

            // int number = 5;
            // int number2 = 5;
            // 
            // // Console.WriteLine(number == number2);
            // 
            // // Val type-lari muqayisesi ucundur
            // Console.WriteLine(Equals(number,number2));
            // 
            // string name = "Kamran";
            // string name2 = "Kamran2";
            // 
            // 
            // // Ref type-lari muqayisesi ucundur
            // Console.WriteLine(ReferenceEquals(name, name2));

            ////////////////////////////////////////////////////////////
            ///

            // bool? check = null;
            // 
            // while (check ?? false)
            // {
            // 
            // }

            ////////////////////////////////////////////////////////////

            ////////////////////////////////////////////////////////////
            // // String Pooling => application-in sonuna qeder yasayir.

            // string name = "Kamran";
            // string name2 = "Kamran";
            // 
            // 
            // 
            // Console.WriteLine(name.GetHashCode());
            // Console.WriteLine(name2.GetHashCode());
            // 
            // name2 = "Yusuf";
            // 
            // Console.WriteLine(name);
            // Console.WriteLine(name2.GetHashCode());
            // 
            // 
            // // Data Type
            // // Val              Ref
            // // Inmutable        Mutable
            // 
            // 
            // // String => Mutable olmayina baxmayaraq, ozunu value type kimi apariq. ( Inmutable )

            ////////////////////////////////////////////////////////////

            // String with Concatanation

            // string obj = null;
            // 
            // for (int i = 0; i < 1000000; i++)
            // {
            //     obj += i;
            // }
            // 
            // // 0
            // // 01
            // // 012
            // // 0123
            // 
            // Console.WriteLine(obj);

            ////////////////////////////////////////////////////////////
            ///  String with Stopwatch

            // Stopwatch stopwatch = new Stopwatch();
            // 
            // string smt = null;
            // 
            // stopwatch.Start();
            // 
            // for (int i = 0; i < 100000; i++)
            // {
            //     smt += i;
            // }
            // 
            // stopwatch.Stop();
            // 
            // Console.WriteLine(stopwatch.ElapsedTicks);
            // Console.WriteLine(stopwatch.ElapsedMilliseconds);

            ////////////////////////////////////////////////////////////

            // // String Builder
            // Stopwatch stopwatch = new Stopwatch();
            // 
            // StringBuilder stringBuilder = new StringBuilder();
            // 
            // stopwatch.Start();
            // 
            // for (int i = 0; i < 100000; i++)
            // {
            //     stringBuilder.Append(i);
            // }
            // 
            // stopwatch.Stop();
            // 
            // Console.WriteLine(stopwatch.ElapsedTicks);
            // Console.WriteLine(stopwatch.ElapsedMilliseconds);

            ////////////////////////////////////////////////////////////

            ////////////////////////////////////////////////////////////
            // String Method

            // Invariant

            // string name = "İbadzadə Cavid";
            // string name2 = "Ibadzadə Cavid";
            // 
            // Console.OutputEncoding = Encoding.Unicode;
            // 
            // 
            // Console.WriteLine(name.ToUpperInvariant());
            // 
            // name = name.Replace("İ", "I");
            // 
            // Console.WriteLine(name.ToUpperInvariant());

            // ToCharArray

            string name = "          Kamran Karimzada                ";

            // var data = name.ToCharArray();

            //Console.WriteLine(name.ToCharArray());
            //Console.WriteLine(data);

            //foreach (var item in data)
            //   Console.WriteLine(item);

            //  Console.WriteLine(name.Clone());
            //  // Console.WriteLine(name.CompareTo("Xayyam"));
            //  // Console.WriteLine(name.Contains("Xayyam"));
            //  Console.WriteLine(name.EndsWith("Karimzada"));
            //  Console.WriteLine(name.StartsWith("Karimzada"));
            // 
            // 
            //  StringBuilder stringBuilder = new StringBuilder();
            // 
            //  stringBuilder.Append("Kamran ");
            //  stringBuilder.Append("Xayyam");
            // 
            //  Console.WriteLine(stringBuilder.ToString());
            // 
            //  var person = new Person()
            //  {
            //      Id = 5,
            //      Name = "Ilham"
            //  };
            // 
            //  Console.WriteLine(person.ToString());
            // 
            //  var personRecord = new PersonRecord()
            //  {
            //      Id = 5,
            //      Name = "Ilham"
            //  };
            // 
            //  Console.WriteLine(personRecord);

            // Console.WriteLine(name.IndexOf("Xayyam"));
            // Console.WriteLine(name.LastIndexOf("Kamran"));
            // Console.WriteLine(name.LastIndexOfAny(new char[] { 'K' }));


            // Console.WriteLine(name.PadLeft(30));
            // Console.WriteLine(name.Substring(0,10));
            // Console.WriteLine(name.Trim());

            // ////////////////////////////////////////////////

            // ////////////////////////////////////////////////

            // Array

            // Elan olunmasi formasi

            int[] numbers = new int[] { 1, 2, 3, 4 };
            int[] numbers2 = new[] { 2, 3, 4 };
            int[] numbers3 = { 1, 2, 3, 45, 78, 56, 45 };


            //  Console.WriteLine(numbers.ToString());
            //  PrintArray(numbers);

            // Array.Reverse(numbers);
            // 
            // PrintArray(numbers);

            // Array.Sort(numbers3);
            // 
            // PrintArray(numbers3);

            // Array.ForEach(numbers3, x => Console.WriteLine(x));

            // Array.Clear(numbers2, 0, numbers2.Length);
            // 
            // // PrintArray(numbers2);
            // 
            // 
            // Console.WriteLine(Array.Find(numbers3, x => x == 45));
            // Console.WriteLine(Array.FindIndex(numbers3, x => x == 45));

            // ////////////////////////////////////////////////////////////

            // Coxolculu array

            // 1. Rectangle array   => Eyni olculu
            // 2. Jagged array      => ferqli olculu


            //Random rnd = new Random();
            //int randomNumber = rnd.Next(1, 101);
            //Console.WriteLine(randomNumber);

            int[,] numbers4 = { { 32, 34 , 46 , 34 }, { 12 , 12 , 11 , 12 } };
            Console.WriteLine(numbers4[0, 1]);

            int[][] jagged = new int[3][];
            jagged[0] = new int[] { 1 };
            jagged[1] = new int[] { 2 ,5 };
            jagged[2] = new int[] { 3 };
            Console.WriteLine();
        }

        private static void PrintArray(int[] numbers)
        {
            foreach (var item in numbers)
            {
                Console.Write($"{item}, ");

            }
        }
    }
}
