using System;
using System.Threading;

class Program
{
    static readonly object consoleLock = new object();

    static void ProgressBar(object? data)
    {
        int row = ((int[])data!)[0];
        int updatesPerSecond = ((int[])data!)[1];

        int progress = 0;
        int delay = 1000 / updatesPerSecond;

        while (progress <= 100)
        {
            DrawBar(row, progress);

            Thread.Sleep(delay);
            progress++;
        }
    }

    static void DrawBar(int row, int percent)
    {
        const int width = 20;

        int filled = percent * width / 100;

        string bar =
            "[" +
            new string('=', filled) +
            new string(' ', width - filled) +
            $"] {percent,3}%";

        lock (consoleLock)
        {
            Console.SetCursorPosition(0, row);
            Console.Write(bar);
        }
    }

    static void Main()
    {
        Console.CursorVisible = false;

        Thread[] threads = new Thread[5];

        for (int i = 0; i < 5; i++)
        {
            int speed = i + 1;

            threads[i] = new Thread(ProgressBar);
            threads[i].Start(new int[] { i, speed });
        }

        foreach (Thread t in threads)
            t.Join();

        Console.SetCursorPosition(0, 7);
        Console.WriteLine("Усі прогресбари завершені.");

        Console.CursorVisible = true;
    }
}