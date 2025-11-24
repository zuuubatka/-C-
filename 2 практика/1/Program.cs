using System;
using System.Collections.Generic;
using System.IO;

namespace _1
{
    internal class Program
    {
        public class PC
        {
            public string processor;
            public uint main_memory;
            public double rate;

            public PC(string processor, uint main_memory, double rate)
            {
                this.processor = processor;
                this.main_memory = main_memory;
                this.rate = rate;
            }
            public static int currentIndex = -1;
            public static void SortASC(List<PC> comp, StreamWriter outputStream)
            {
                comp.Sort((x, y) => x.rate.CompareTo(y.rate));
                outputStream.WriteLine("Список отсортирован по частоте по возрастанию:");
                foreach (var com in comp)
                {
                    outputStream.WriteLine($"Процессор: {com.processor}, Оперативная память: {com.main_memory} ГБ, Частота: {com.rate} МГц");
                }
            }

            public static void SortDESK(List<PC> comp, StreamWriter outputStream)
            {
                comp.Sort((x, y) => y.rate.CompareTo(x.rate));
                outputStream.WriteLine("Список отсортирован по частоте по убыванию:");
                foreach (var com in comp)
                {
                    outputStream.WriteLine($"Процессор: {com.processor}, Оперативная память: {com.main_memory} ГБ, Частота: {com.rate} МГц");
                }
            }
            
            public static void Out(List<PC> comp, StreamWriter outputStream)
            {
                outputStream.WriteLine("Текущий список компьютеров:");
                foreach (var com in comp)
                {
                    outputStream.WriteLine($"Процессор: {com.processor}, Оперативная память: {com.main_memory} ГБ, Частота: {com.rate} МГц");
                }
            }

            public static void AddNew(List<PC> comp, StreamWriter outputStream)
            {
                Console.WriteLine("Введите название процессора:");
                string processor = Console.ReadLine();
                Console.WriteLine("Введите объем оперативной памяти:");
                uint main_memory = uint.Parse(Console.ReadLine());
                Console.WriteLine("Введите частоту:");
                double rate = double.Parse(Console.ReadLine());
                comp.Add(new PC(processor, main_memory, rate));
                Console.WriteLine("Компьютер добавлен в список.");
            }

            public static void Remove(List<PC> comp, StreamWriter outputStream)
            {
                outputStream.WriteLine("jgjkhb");
                int d=int.Parse(Console.ReadLine());
                comp.RemoveAt(d);
                foreach (var com in comp)
                {
                    outputStream.WriteLine($"Процессор: {com.processor}, Оперативная память: {com.main_memory} ГБ, Частота: {com.rate} МГц");
                }

            }

            public static void First(List<PC> comp, StreamWriter outputStream)
            {
                currentIndex = 0;
                Console.WriteLine("Вы перешли в начало списка:");
                Console.WriteLine($"Процессор: {comp[currentIndex].processor}, Оперативная память: {comp[currentIndex].main_memory} ГБ, Частота: {comp[currentIndex].rate} МГц");
                outputStream.WriteLine("Вы перешли в начало списка:");
                outputStream.WriteLine($"Процессор: {comp[currentIndex].processor}, Оперативная память: {comp[currentIndex].main_memory} ГБ, Частота: {comp[currentIndex].rate} МГц");

            }

            public static void Last(List<PC> comp, StreamWriter outputStream)
            {
                currentIndex = comp.Count - 1;
                Console.WriteLine("Вы перешли в конец списка:");
                Console.WriteLine($"Процессор: {comp[currentIndex].processor}, Оперативная память: {comp[currentIndex].main_memory} ГБ, Частота: {comp[currentIndex].rate} МГц");
                outputStream.WriteLine("Вы перешли в конец списка:");
                outputStream.WriteLine($"Процессор: {comp[currentIndex].processor}, Оперативная память: {comp[currentIndex].main_memory} ГБ, Частота: {comp[currentIndex].rate} МГц");


            }

            public static void Next(List<PC> comp, StreamWriter outputStream)
            {
                if (currentIndex == comp.Count - 1)
                {
                    outputStream.WriteLine("Вы и так на самом последнем элементе");
                    Console.WriteLine("Вы и так на самом последнем элементе");
                }
                else
                {
                    currentIndex++;
                    Console.WriteLine("Вы перешли на следующий элемент:");
                    Console.WriteLine($"Процессор: {comp[currentIndex].processor}, Оперативная память: {comp[currentIndex].main_memory} ГБ, Частота: {comp[currentIndex].rate} МГц");
                    outputStream.WriteLine("Вы перешли на следующий элемент:");
                    outputStream.WriteLine($"Процессор: {comp[currentIndex].processor}, Оперативная память: {comp[currentIndex].main_memory} ГБ, Частота: {comp[currentIndex].rate} МГц");

                }
            }

            public static void Previos(List<PC> comp, StreamWriter outputStream)
            {
                if (currentIndex <= 0)
                {
                    outputStream.WriteLine("Вы и так на самом первом элементе (или список пуст). Остаемся на первом элементе.");
                }
                else
                {
                    currentIndex--;
                    outputStream.WriteLine("Вы перешли на предыдущий элемент:");
                    outputStream.WriteLine($"Процессор: {comp[currentIndex].processor}, Оперативная память: {comp[currentIndex].main_memory} ГБ, Частота: {comp[currentIndex].rate} МГц");
                }
            }

            public static void NewValue(List<PC> comp, StreamWriter outputStream)
            {
                if (currentIndex >= 0 && currentIndex < comp.Count)
                {
                    Console.WriteLine("Введите название процессора:");
                    string newprocessor = Console.ReadLine();
                    Console.WriteLine("Введите объем оперативной памяти:");
                    uint newmain_memory = uint.Parse(Console.ReadLine());
                    Console.WriteLine("Введите частоту:");
                    double newrate = double.Parse(Console.ReadLine());
                    comp[currentIndex].processor = newprocessor;
                    comp[currentIndex].main_memory = newmain_memory;
                    comp[currentIndex].rate = newrate;
                }
            }
        }

        static void Main(string[] args)
        {
            List<PC> comp = new List<PC>
            {
                new PC("Intel",64,122),
                new PC("Razon",32,60),
                new PC("fbgfbgf",12,160),
                new PC("Pkfd",152,10),
            };

          //  string inputFilePath = "input.txt"; 
            string outputFilePath = "output.txt"; 

            if (File.Exists(outputFilePath))
            {
                File.Delete(outputFilePath); 
            }

          //  using (StreamReader inputStream = new StreamReader(inputFilePath))
            using (StreamWriter outputStream = new StreamWriter(outputFilePath)) 
            {
              
                while (true)
                {
                    Console.WriteLine("\nВыберите действие (введите номер команды в файле input.txt):");
                    Console.WriteLine("1 - вывести список,\n" +
                                         "2 - добавить новый компьютер,\n3 - удалить компьютер\n" +
                                         "41 - в начало списка, \n" +
                                         "42 - в конец списка, \n" +
                                         "43 - на следующий элемент, \n" +
                                         "44 - на предыдущий элемент \n" +
                                         "5 - установить новые значения для текущего элемента \n" +
                                         "61 - сортировка по частоте по возрастанию \n" +
                                         "62 - сортировка по частоте по убыванию \n" +
                                         "0 - выход");
                    string line = Console.ReadLine(); 
                    //if (line == null) 
                    //{
                    //    Console.WriteLine("Файл input.txt закончился или пуст. Завершение программы");
                    //    break;
                    //}

                    if (int.TryParse(line, out int x))
                    {
                        switch (x)
                        {
                            case 1:
                                PC.Out(comp, outputStream);
                                break;

                            case 2:
                                PC.AddNew(comp, outputStream);
                                break;

                            case 3:
                                PC.Remove(comp, outputStream);
                                break;

                            case 41:
                                PC.First(comp, outputStream);
                                break;

                            case 42:
                                PC.Last(comp, outputStream);
                                break;

                            case 43:
                                PC.Next(comp, outputStream);
                                break;

                            case 44:
                                PC.Previos(comp, outputStream);
                                break;

                            case 5:
                                PC.NewValue(comp,outputStream);
                                break;

                            case 61:
                                PC.SortASC(comp, outputStream);
                                break;

                            case 62:
                                PC.SortDESK(comp, outputStream);
                                break;
                            case 0:
                                outputStream.WriteLine("Программа завершена пользователем");
                                return;
                        }
                    }
                }
                Console.WriteLine($"Результат работы программы записан в файл: {outputFilePath}. Для завершения нажмите любую клавишу.");
            }
        }
    }
}
