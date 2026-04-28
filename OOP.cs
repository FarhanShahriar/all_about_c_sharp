using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cSharpPrac
{
    internal class OOP
    {
        //static void Main(string[] args)
        //{
        //    A a = new A();
        //    A a2 = new B();
        //    B b = new B();
        //    a.mA();
        //    a.mB();
        //    a2.mA();
        //    a2.mB();
        //    b.mA();
        //    b.mB();
        //}
        
    }

    class A
    {
        public void mA()
        {
            Console.WriteLine("class A mA");
        }

        public virtual void mB() // can not override unless virtual key provided
        {
            Console.WriteLine("class A mB");
        }
    }

    class B : A
    {
        public void mA()
        {
            Console.WriteLine("class B mA");
        }

        public override void mB()
        {
            Console.WriteLine("class B mB");
        }
    }

    interface IA {
        void mA();
    }

    interface IB
    {
        void mB();
    }

    class C : IA, IB
    {
        void IA.mA()
        {
            throw new NotImplementedException();
        }

        void IB.mB()
        {
            throw new NotImplementedException();
        }
    }
}
