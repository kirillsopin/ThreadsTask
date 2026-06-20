using System;
using System.Threading;

class Program
{
    static Random random = new Random();

    static void Worker(object? name)
    {
        Thread current = Thread.CurrentThread;

        int workTime;
        lock (random)
        {
            workTime = random.Next(5, 11); // 5-10 сек
        }

        Console.WriteLine(
            $"Старт -> ID: {current.ManagedThreadId}, " +
            $"Name: {current.Name}, State: {current.ThreadState}");

        for (int i = 1; i <= workTime; i++)
        {
            Console.WriteLine(
                $"ID: {current.ManagedThreadId}, " +
                $"Name: {current.Name}, " +
                $"State: {current.ThreadState}, " +
                $"Працює: {i} сек.");

            Thread.Sleep(1000);
        }

        Console.WriteLine(
            $"Завершення -> ID: {current.ManagedThreadId}, " +
            $"Name: {current.Name}");
    }

    static void ParentWorker(object? name)
    {
        Thread current = Thread.CurrentThread;

        Console.WriteLine(
            $"Батьківський потік -> ID: {current.ManagedThreadId}, " +
            $"Name: {current.Name}");

        Thread child1 = new Thread(Worker);
        child1.Name = $"{current.Name}-Child1";

        Thread child2 = new Thread(Worker);
        child2.Name = $"{current.Name}-Child2";

        child1.Start();
        child2.Start();

        child1.Join();
        child2.Join();

        Console.WriteLine($"{current.Name}: усі дочірні потоки завершені");
    }

    static void Main()
    {
        Thread parent1 = new Thread(ParentWorker);
        parent1.Name = "Parent1";

        Thread parent2 = new Thread(ParentWorker);
        parent2.Name = "Parent2";

        parent1.Start();
        parent2.Start();

        parent1.Join();
        parent2.Join();

        Console.WriteLine("\nУсі потоки завершили свою роботу.");
    }
}