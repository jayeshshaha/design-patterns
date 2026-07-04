namespace App.Structural.Singleton
{
    internal class Singleton_Run
    {
        public static void Run()
        {
            //Call the GetInstance static method to get the Singleton Instance
            SingletonEg fromTeachaer = SingletonEg.GetInstance();
            fromTeachaer.PrintDetails("From Teacher");

            //Call the GetInstance static method to get the Singleton Instance
            SingletonEg  fromStudent = SingletonEg.GetInstance();
            fromStudent.PrintDetails("From Student");
            Console.ReadLine();

            /*
            As you can see in the above output, it clearly shows that the private constructor is executed only once, even though we have called the GetInstance method twice and printed the counter value as 1. This proves that the singleton instance is created only once. The way we implement the singleton design pattern in the above example is not to be thread-safe. It means in a multithreaded environment, it can create multiple instances of the singleton class.
           Thread 1 -> 1 instance Thread 2 -> 2nd instance
         */
        }
    }
}
