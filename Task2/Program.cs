namespace Task2;

class Program
{
    const int BUFFER_LENGTH = 4;

    static void Main()
    {
        IBuffer buffer = new SynchronizedBuffer();

        var producerThread = new Thread(Producer(buffer)) { Name = "Producer" };
        var consumerThread = new Thread(Consumer(buffer)) { Name = "Consumer" };

        producerThread.Start();
        consumerThread.Start();
    }

    static ThreadStart Producer(IBuffer buffer)
    {
        return delegate
        {
            for (int count = 1; count <= BUFFER_LENGTH; count++)
            {
                Thread.Sleep(Random.Shared.Next(0, 3001));
                buffer.Value = count;
            }
            Console.WriteLine($"[{Thread.CurrentThread.Name}] finished generation numbers");
        };
    }

    static ThreadStart Consumer(IBuffer buffer)
    {
        return delegate
        {
            int sum = 0;
            for (int count = 1; count <= BUFFER_LENGTH; count++)
            {
                Thread.Sleep(Random.Shared.Next(0, 3001));
                sum += buffer.Value;
            }
            Console.WriteLine($"[{Thread.CurrentThread.Name}] finished reading numbers, sum of numbers is {sum}");
        };
    }
}

interface IBuffer
{
    int Value { get; set; }
}

class UnsynchronizedBuffer : IBuffer
{
    public int Value
    {
        get
        {
            Console.WriteLine($"[{Thread.CurrentThread.Name}] read {field}");
            return field;
        }
        set
        {
            Console.WriteLine($"[{Thread.CurrentThread.Name}] write {value}");
            field = value;
        }
    }
}

class SynchronizedBuffer : IBuffer
{
    private int _occupiedBuffers = 0;
    private readonly object _lockObj = new();

    public int Value
    {
        get
        {
            lock (_lockObj)
            {
                while (_occupiedBuffers == 0)
                {
                    Console.WriteLine("Buffer is empty, can't read");
                    Monitor.Wait(_lockObj);
                }
                --_occupiedBuffers;
                Console.WriteLine($"[{Thread.CurrentThread.Name}] read {field}");
                Monitor.Pulse(_lockObj);
                return field;
            }
        }
        set
        {
            lock (_lockObj)
            {
                while (_occupiedBuffers == 1)
                {
                    Console.WriteLine("Buffer is full, can't write");
                    Monitor.Wait(_lockObj);
                }
                field = value;
                ++_occupiedBuffers;
                Console.WriteLine($"[{Thread.CurrentThread.Name}] write {field}");
                Monitor.Pulse(_lockObj);
            }
        }
    }
}
