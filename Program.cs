using System;

public class CircularQueue<T>
{
    private const int DefaultCapacity = 4;
    private T[] items;
    private int startIndex;
    private int endIndex;

    public int Count { get; private set; }

    public CircularQueue(int capacity = DefaultCapacity)
    {
        this.items = new T[capacity];
    }

    public void Enqueue(T element)
    {
        if (this.Count == this.items.Length)
        {
            this.Grow();
        }

        this.items[this.endIndex] = element;
        this.endIndex = (this.endIndex + 1) % this.items.Length;
        this.Count++;
    }

    public T Dequeue()
    {
        if (this.Count == 0)
        {
            throw new InvalidOperationException("The queue is empty.");
        }

        T element = this.items[this.startIndex];
        this.startIndex = (this.startIndex + 1) % this.items.Length;
        this.Count--;

        return element;
    }

    public T[] ToArray()
    {
        T[] resultArray = new T[this.Count];
        int sourceIndex = this.startIndex;
        for (int i = 0; i < this.Count; i++)
        {
            resultArray[i] = this.items[sourceIndex];
            sourceIndex = (sourceIndex + 1) % this.items.Length;
        }
        return resultArray;
    }

    private void Grow()
    {
        T[] newArray = new T[this.items.Length * 2];
        int sourceIndex = this.startIndex;
        for (int i = 0; i < this.Count; i++)
        {
            newArray[i] = this.items[sourceIndex];
            sourceIndex = (sourceIndex + 1) % this.items.Length;
        }
        this.items = newArray;
        this.startIndex = 0;
        this.endIndex = this.Count;
    }
}

class Program
{
    static void Main()
    {
        // 1. Създаване на обект от класа CircularQueue
        CircularQueue<int> queue = new CircularQueue<int>();

        // 2. Добавяне на елементи (Enqueue)
        Console.WriteLine("Добавяме елементи: 10, 20, 30, 40");
        queue.Enqueue(10);
        queue.Enqueue(20);
        queue.Enqueue(30);
        queue.Enqueue(40);

        // Следващото добавяне ще задейства удвояване на капацитета (Grow)
        Console.WriteLine("Добавяме още един елемент (предизвиква уголемяване): 50");
        queue.Enqueue(50);

        Console.WriteLine($"Брой елементи в опашката (Count): {queue.Count}");

        // 3. Премахване на елементи (Dequeue)
        Console.WriteLine($"Премахнат елемент (Dequeue): {queue.Dequeue()}");
        Console.WriteLine($"Премахнат елемент (Dequeue): {queue.Dequeue()}");

        Console.WriteLine($"Брой елементи след две премахвания: {queue.Count}");

        // 4. Добавяне на нови елементи за тест на кръговата структура
        queue.Enqueue(60);
        queue.Enqueue(70);

        // 5. Преобразуване в масив и извеждане
        int[] array = queue.ToArray();
        Console.WriteLine("\nТекущо съдържание на опашката:");
        Console.WriteLine(string.Join(", ", array));
    }
}