using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1
{
internal class Program
{
public class Frames{
    public string Name { get; set; }
    public uint Number { get; set; }
    public byte Rank { get; set; }
    public Frames(string name, uint number, byte rank){
        Name = name;
        Number = number;
        Rank = rank;
    }
    public override string ToString(){
        return $"{Name},{Number},{Rank}";
    }
    public static Frames FromString(string data){
        var parts = data.Split(',');
        return new Frames(parts[0], uint.Parse(parts[1]), byte.Parse(parts[2]));
    }
}
    static void Main(string[] args){
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Clear();
            LinkedList<Frames> frames = new LinkedList<Frames>();
        frames.AddLast(new Frames("Иванов", 1, 3));
        frames.AddLast(new Frames("Сидоров", 2, 5));
        using (StreamWriter writer = new StreamWriter("frames.txt")){
            foreach (var frame in frames){
                writer.WriteLine(frame.ToString());
            }
        }
        LinkedList<Frames> loadedFrames = new LinkedList<Frames>();
        using (StreamReader reader = new StreamReader("frames.txt")){
            string line;
            while ((line = reader.ReadLine()) != null){
                frames.AddLast(Frames.FromString(line));
                Console.WriteLine(line);
            }
        }
    }
    }
}
