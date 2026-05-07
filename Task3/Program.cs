namespace Task3;

class Program
{
    static void Main()
    {
        var res1 = new SharedResource(1);
        var res2 = new SharedResource(2);
        var res3 = new SharedResource(3);

        var thread1 = new Thread(Process(1, [res1, res2, res3]));
        var thread2 = new Thread(Process(2, [res2, res3]));

        Console.WriteLine("Starting simulation...\n");

        thread1.Start();
        thread2.Start();

        thread1.Join();
        thread2.Join();

        Console.WriteLine("\nSimulation Finished");
    }

    static ThreadStart Process(int processID, SharedResource[] resources)
    {
        return delegate
        {
            try
            {
                for (int i = 1; i <= 5; i++)
                {
                    foreach (var res in resources)
                    {
                        res.Use(processID);
                    }
                    Thread.Sleep(100);
                }
            }
            catch (ThreadInterruptedException)
            {
                Console.WriteLine($"Process {processID} was interrupted");
            }
        };
    }
}

class SharedResource(int id)
{
    private bool _isBusy = false;
    private int _resourceId = id;
    private object _lockObj = new();

    public void Use(int processId)
    {
        lock (_lockObj)
        {
            while (_isBusy) Monitor.Wait(_lockObj);

            _isBusy = true;
            Console.WriteLine($"Resource {_resourceId} was acquired by process {processId}");
            Thread.Sleep(100); // just do something idk
            _isBusy = false;

            Monitor.Pulse(_lockObj);
        }
    }
}
