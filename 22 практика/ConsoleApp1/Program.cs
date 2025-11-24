using System;
using System.Collections.Generic;
public interface IObserver
{
    void Update(string message);
}

public interface ISubject
{
    void Attach(IObserver observer);
    void Detach(IObserver observer);
    void Notify(string message);
}

public class Post : IObserver
{
    private readonly string name1;

    public Post(string name)
    {
        name1 = name;
    }

    public void Update(string message)
    {
        Console.WriteLine($"Пост {name1} получил сообщение: {message}");
    }
}

public class TrafficControlCenter : ISubject
{
    private readonly List<IObserver> _observers = new List<IObserver>();

    public void Attach(IObserver observer)
    {
        _observers.Add(observer);
    }

    public void Detach(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify(string message)
    {
        foreach (var observer in _observers)
        {
            observer.Update(message);
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.BackgroundColor = ConsoleColor.White;
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Clear();
        var center = new TrafficControlCenter();
        var post1 = new Post("папап");
        var post2 = new Post("еовылов");
        center.Attach(post1);
        center.Attach(post2);
        center.Notify("На трассе М-5 пробка");
        center.Detach(post1);
        center.Notify("На трассе М-5 движение восстановлено");
    }
}