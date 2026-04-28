using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace cSharpPrac
{
    internal class Program
    {

        class PropertiesExample
        {
            private int age;
            private int number;

            public string Name { get; set; }

            public int Age
            {
                get => age;
                set => age = value;
            }

            public int Number
            {
                get
                {
                    return number;
                }
                set
                {
                    number = value;
                }
            }

            public override string ToString() => $"{Name} - {Age} - {Number}";
        }

        static async Task Main(string[] args)
        {
            //Console.WriteLine("hello world");

            //testVarTypes();

            //testConvert2Other();

            //testVar();

            //testConst();

            //testNumFormat();

            //testCurrencyFormat();

            //testEscCharNStringConcat();

            //testStringIteration();

            //testTryParse();

            //testReadLine();

            //testArrayNForEach();

            // optional parameter
            //printName();
            //printName("raju");
            //printAnotherName();
            //printYetAnotherName();

            //int age = 23;
            //testNamedparam(age: age, name: "rahman");

            //Console.WriteLine(testOutParam(out int a, out int b, out int sum));
            //Console.WriteLine($"a: {a}, b: {b}, sum: {sum}");
            /*
             * ref vs out
             * both pass the reference of the var unlike traditional var where the value gets passed
             * in ref we pass both the memory reference and the value
             * in out only reference. here val must be intialized with new value
             * ref can be used where a var needs to be updated in both callee and caller. ex: counter variables.
             * out can be used where we need multiple return values from a function.
             */
            //int a = 5;
            //testRefParam(ref a);
            //Console.WriteLine(a);

            //Console.WriteLine("start");
            //returnAnything(out int val);
            //throwExc();
            //Console.WriteLine("finish");

            //testStruct();

            //Console.WriteLine(testArrowFunction(false, false));

            //PropertiesExample example = new PropertiesExample();
            //example.Name = "farhan";
            //example.Age = 29;
            //example.Number = 13535;
            //Console.WriteLine(example);

            //testLocalFunction();

            //GenericsTest gs = new GenericsTest();
            //gs.testGenerics();

            //testObjectInitializer();

            //DelegatesNEvents dNE = new DelegatesNEvents();
            //dNE.DoIt((a, b) => a + b, 
            //    (a, b) => a * b, 
            //    (a, b) => Console.WriteLine(a - b));

            //EventTesting eventTesting = new EventTesting();
            //eventTesting.DoIt();

            //TestIO testIO = new TestIO();
            //testIO.testDir();

            //TestMulThrdNAsync testMulThrdNAsync = new TestMulThrdNAsync();
            //await testMulThrdNAsync.DoIt();

            Generate50MBFile("C:\\Users\\farhanshahriar\\Downloads\\pdfs\\demo03.txt");
        }

        class Student
        {
            public int Id { get; set; }

            public Student(int id)
            {
                Id = id;
            }

            public Student() { }
        }

        private static void testObjectInitializer()
        {
            Student s1 = new Student(1);
            // we can initialize objects in this way as well in c#. but default constructor must be available.
            // This is done so that we do not need multiple constructors.
            Student s2 = new Student() { Id = 2 };

            Console.WriteLine($"student1 id : {s1.Id}");
            Console.WriteLine($"student2 id : {s2.Id}");
        }

        private static void testLocalFunction()
        {
            double a = 5;
            double b = 6;

            Console.WriteLine(divide());

            double divide() {
                return a / b;
            }
        }

        private static string testArrowFunction(bool isNull, bool isEmpty) => isNull || isEmpty ? "invalid" : "valid";

        private struct Person {
            private string name;

            public Person(string name)
            {
                this.name = name;
            }

            public string GetName() { return name; }
        }

        private static void testStruct()
        {
            Person person = new Person("farhan");
            Console.WriteLine(person.GetName());
        }

        private static bool returnAnything(out int val)
        {
            val = 0;
            return true;
        }

        private static void throwExc()
        {
            Console.WriteLine("I am doing my work");
            throw new Exception();
        }

        private static void testRefParam(ref int a)
        {
            a += 5;
        }

        private static bool testOutParam(out int a, out int b, out int sum)
        {
            Console.Write("give a number: ");
            a = Convert.ToInt32(Console.ReadLine());
            Console.Write("give another number: ");
            b = Convert.ToInt32(Console.ReadLine());
            sum = a + b;
            return true;
        }

        private static void testNamedparam(string name, int age)
        {
            Console.WriteLine($"your name is {name}, age {age}");
        }

        private static void printName(string name = "farhan")
        {
            Console.WriteLine($"your name is {name}");
        }

        private static void printAnotherName(string name = default)
        {
            Console.WriteLine($"your name is {name}");
        }

        private static void printYetAnotherName([Optional] string name)
        {
            Console.WriteLine($"your name is {name}");
        }

        private static void testArrayNForEach()
        {
            int[] arr = new int[3];
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write($"enter num{i + 1}: ");
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }
            int sum = 0;
            foreach (var num in arr)
            {
                Console.WriteLine(num);
                sum += num;
            }
            Console.WriteLine(sum == 180 ? "triange" : "not a triangle");
            for (int i = 1, counter = 2; i < 10; i++, counter += 2)
            {
                Console.WriteLine($"i:{i}, c:{counter}");
                Console.WriteLine(i * counter);
            }
        }

        private static void testStringIteration()
        {
            string msg = "msg";
            for (int i = 0; i < msg.Length; i++)
            {
                Console.WriteLine(msg[i]);
            }
            for (int i = msg.Length - 1; i >= 0; i--)
            {
                Console.WriteLine(msg[i]);
            }
        }

        private static void testEscCharNStringConcat()
        {
            int money = 564;
            string val = "random value";
            Console.WriteLine(@"c:\users");
            Console.WriteLine("c:\\users");
            Console.WriteLine($"we can print values like {money} or {val} this way in this language");
        }

        private static void testCurrencyFormat()
        {
            double money = -10d / 3d;
            Console.WriteLine(money.ToString("C", CultureInfo.CurrentCulture)); // C stands for Currency here
            Console.WriteLine(money.ToString("C", CultureInfo.CreateSpecificCulture("en-GB")));
            Console.WriteLine(money.ToString("C2", CultureInfo.CreateSpecificCulture("en-AU")));
        }

        private static void testNumFormat()
        {
            double dbl4 = 19D / 7D;
            Console.WriteLine(dbl4);
            Console.WriteLine(string.Format("{0:0}", dbl4));
            Console.WriteLine(string.Format("{0:0.0}", dbl4));
            Console.WriteLine(string.Format("{0:0.00}", dbl4));
            Console.WriteLine(string.Format("{0:0.000}", dbl4));
        }

        private static void testConst()
        {
            const double val4 = 0.2;
            // val4 = 3.4; not applicable
            Console.WriteLine(val4);
        }

        private static void testVar()
        {
            var val = 344363;
            Console.WriteLine(val);
            var val2 = 1.0;
            Console.WriteLine(val2);
            var val3 = "sfs";
            Console.WriteLine(val3);
        }

        private static void testConvert2Other()
        {
            string bLong = "787997976967696";
            Console.WriteLine(Convert.ToInt64(bLong));
            string bFloat = "3434.778";
            Console.WriteLine(Convert.ToSingle(bFloat));
        }

        private static void testVarTypes()
        {
            int num = 29;
            Console.WriteLine(num);
            long num2 = 233L;
            Console.WriteLine(num2);
            double dbl = 23.7d;
            Console.WriteLine(dbl);
            float flt = 56.7f;
            Console.WriteLine(flt);
            decimal dcml = 23.6m;
            Console.WriteLine(dcml);
            char c = 'a';
            Console.WriteLine(c);
        }

        private static void testReadLine()
        {
            Console.Write("write your name: ");
            string name = Console.ReadLine();
            Console.WriteLine("your name is: " + name);
        }

        private static void testTryParse()
        {
            bool success = true;
            while (success)
            {
                Console.Write("give a number: ");
                if (int.TryParse(Console.ReadLine(), out int newVal))
                {
                    Console.WriteLine(newVal);
                    success = false;
                }
                else
                {
                    Console.WriteLine("Invalid number. try again!");
                }
            }
        }

        public static void Generate50MBFile(string path){
            const long targetSize = 3L * 1024 * 1024; // 50 MB
            var random = new Random();

            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

            using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (var writer = new StreamWriter(fs, Encoding.UTF8))
            {
                long currentSize = 0;

                while (currentSize < targetSize)
                {
                    int wordLength = random.Next(3, 6); // 3 to 5 characters

                    var sb = new StringBuilder(wordLength + 1);

                    for (int i = 0; i < wordLength; i++)
                    {
                        sb.Append(chars[random.Next(chars.Length)]);
                    }

                    sb.Append(' '); // space after each word

                    string word = sb.ToString();
                    writer.Write(word);

                    currentSize += Encoding.UTF8.GetByteCount(word);
                }
            }
        }
    }
}
