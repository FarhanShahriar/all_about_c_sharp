using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cSharpPrac
{
    internal class GenericsTest
    {
        public void testGenerics()
        {
            A<int> a = new A<int>(5);
            print(a.Data);

            var obj = new A<string>("farhan");
            print(obj.Data);

            void print<T>(T data) => Console.WriteLine(data);



            //this wont work
            //SpecificGenericType<int> dog = new SpecificGenericType<int>(5); 

            SpecificGenericType<Dog> dog = new SpecificGenericType<Dog>(new Dog());
            dog.speak();

            SpecificGenericType2<Cat> cat = new SpecificGenericType2<Cat>();
            cat.speak();

            // won't work
            //SpecificGenericType2<Bird> bird = new SpecificGenericType2<Bird>();
        }
    }

    class A<T>
    {
        public T Data;

        public A(T Data)
        {
            this.Data = Data;
        }
    }

    class SpecificGenericType<T> where T : Animal
    {
        public T Data;

        public SpecificGenericType(T Data)
        {
            this.Data = Data;
        }

        public void speak()
        { 
            Data.speak();
        }
    }

    // factory class
    class SpecificGenericType2<T> where T : Animal, new()
        // new() => only child classes of parameterless consructors
        // and works only for parameterless constructors
        // new(string) or new(int) do not work
    {
        public T Data;

        public SpecificGenericType2()
        {
            this.Data = new T();
        }

        public void speak()
        {
            Data.speak();
        }
    }

    interface Animal
    {
        void speak();
    }

    public class Dog : Animal
    {
        public void speak()
        {
            Console.WriteLine("bark");
        }
    }

    public class Cat : Animal
    {
        public void speak()
        {
            Console.WriteLine("Meow");
        }
    }

    public class Bird : Animal
    {
        private string name;

        public Bird(string name)
        {
            this.name = name;
        }

        public void speak()
        {
            Console.WriteLine($"{name} tweets");
        }
    }
}
