namespace _6._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Caller caller1 = new Caller("Steve", "123456789");
            Caller caller2 = new Caller("Alice", "234567891");
            Caller caller3 = new Caller("Mary", "345678912");

            CallerQ queue = new CallerQ();

            Console.WriteLine("===Enqueuing===");
            queue.EnqueueCaller(caller1);
            queue.EnqueueCaller(caller2);
            queue.EnqueueCaller(caller3);
            queue.DisplayCallerQ();

            Console.WriteLine("===Dequeuing===");
            queue.DequeueCaller();
            queue.DisplayCallerQ();

            Console.WriteLine("===Dequeuing to empty===");
            queue.DequeueCaller();
            queue.DequeueCaller();
            queue.DisplayCallerQ();



        }
    }
}
