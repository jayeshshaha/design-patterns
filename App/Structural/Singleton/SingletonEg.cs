namespace App.Structural.Singleton
{
    public sealed class SingletonEg
    {
        private static SingletonEg instance = null;
        private int counter = 0;
        private SingletonEg()
        {
            counter++;
            Console.WriteLine("Counter value: " + counter);

        }
        public static SingletonEg GetInstance() { 
            if(instance == null)
            {
                instance = new SingletonEg();
            }
            return instance;
        }

        public void PrintDetails(string message)
        {
            Console.WriteLine(message);
        }
    }
}
