namespace Task1;

class Program
{
    static void Main()
    {
        Console.WriteLine("Starting threads...");

        var t1 = new Thread(PrintThread("Thread1"));
        var t2 = new Thread(PrintThread("Thread2"));
        var t3 = new Thread(PrintThread("Thread3"));

        t1.Start();
        t2.Start();
        t3.Start();

        Console.WriteLine("Threads are started, end of Main()\n");
    }

    static ThreadStart PrintThread(string name)
    {
        int sleepTime = Random.Shared.Next(0, 5001);

        return delegate
        {
            try
            {
                Console.WriteLine($"{name} will sleep for {sleepTime} ms");
                Thread.Sleep(sleepTime);
            }
            catch (ThreadInterruptedException e)
            {
                Console.WriteLine(e.StackTrace);
            }
            Console.WriteLine($"{name} awake");
        };
    }
}
