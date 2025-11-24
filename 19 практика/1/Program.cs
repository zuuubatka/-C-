using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class Frames
{
    public string Name;
    public int Number;
    public int Rank;


    public Frames(string name, int number, int rank)
    {
        Name = name;
        Number = number;
        Rank = rank;
    }

    public override string ToString()
    {
        return $"Имя {Name} номер {Number} разряд {Rank} ";
    }

    public class FramesCollection
    {
        private List<Frames> framesList = new List<Frames>();

        public void AddFrame(Frames frame)
        {
            framesList.Add(frame);
        }
        public void DisplayFrames()
        {
            foreach (Frames frame in framesList)
            {
                Console.WriteLine(frame);
            }
        }

        public void LINQ(string filePath)
        {
            using (StringWriter writer = new StringWriter())
            {
                var filteredFrames = framesList.Where(f => f.Rank > 1).ToList();
                Console.WriteLine("Фильтрация (Rank > 1):");
                writer.WriteLine("Фильтрация (Rank > 1):");
                foreach (var frame in filteredFrames)
                {
                    Console.WriteLine(frame);
                    writer.WriteLine(frame);
                }

               // Console.WriteLine(""

            }
        }
        class Program
        {
            static void Main(string[] args)
            {
                Console.BackgroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.Clear();
                FramesCollection framesCollection = new FramesCollection();
                framesCollection.AddFrame(new Frames("Frame1", 1, 1));
                framesCollection.AddFrame(new Frames("Frame2", 2, 2));
                framesCollection.AddFrame(new Frames("Frame3", 3, 3));
                Console.WriteLine("Содержимое коллекции:");
                framesCollection.DisplayFrames();
                string filePath = "frames_output.txt";
                framesCollection.LINQ(filePath);
                Console.WriteLine($"Данные сохранены в файл: {filePath}");
            }
        }
    }
}
