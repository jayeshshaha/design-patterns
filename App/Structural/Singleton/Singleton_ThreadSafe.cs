using System;
using System.Collections.Generic;
using System.Text;

namespace App.Structural.Singleton
{
    public sealed class Singleton_ThreadSafe
    {
        private static Singleton_ThreadSafe instance = null;
        private int counter = 0;
        private static object _obj = new object();
        private Singleton_ThreadSafe()
        {
            counter++;
            Console.WriteLine("Counter value: " + counter);
        }
        public static Singleton_ThreadSafe GetInstance()
        {
            lock (_obj)
            {
                if (instance == null)
                {
                    instance = new Singleton_ThreadSafe();
                }         
            }
            return instance;
        }

        public void PrintDetails(string message)
        {
            Console.WriteLine(message);
        }
    }
}
