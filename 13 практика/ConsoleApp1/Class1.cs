using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConsoleApp1
{
public interface ICloneable{
    object Clone();
}
public enum R{
    бесплатное, 
    платное
}
public enum YN{
    нет,
    да
}
public class PO: ICloneable{
    public string raz;
    public int year;
    public int version;
    public PO(string raz, int year, int version){
        this.raz = raz;
        this.year = year;
        this.version = version;
    }
    public virtual object Clone(){
        return new PO(raz, year, version);
    }
}
    public class Colection{
        private List<PO> items = new List<PO>();
        public void Add(PO item){
            items.Add(item);
        }
        public void Remove(int num){
            items.RemoveAt(num);
        }
        public void Input(){
            Console.WriteLine("Введите тип элемента: 1 - офисный пакет, 2 - научное приложение, 3 - игра");
            int x = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите разработчика:");
            string raz = Console.ReadLine();
            Console.WriteLine("Введите год выпуска:");
            int year = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите версию:");
            int version = int.Parse(Console.ReadLine());
            if (x == 1){
                Console.WriteLine("Введите наличие текстового процессора (да/нет):");
                string proc1 = Console.ReadLine();
                YN proc = (YN)Enum.Parse(typeof(YN), proc1, true);
                Console.WriteLine("Введите наличие электронных таблиц (да/нет):");
                string tab1 = Console.ReadLine();
                YN tab = (YN)Enum.Parse(typeof(YN), tab1, true);
                Console.WriteLine("Введите наличие презентаций (да/нет):");
                string prez1 = Console.ReadLine();
                YN prez = (YN)Enum.Parse(typeof(YN), prez1, true);
                OP op = new OP(raz, year, version, proc, tab, prez);
                Add(op);
            }
            else if (x == 2){
                Console.WriteLine("Введите область применения:");
                string obl = Console.ReadLine();
                Console.WriteLine("Введите наличие поддержки параллельных вычислений (да/нет):");
                string par1 = Console.ReadLine();
                YN par = (YN)Enum.Parse(typeof(YN), par1, true);
                Console.WriteLine("Введите тип распространения (бесплатное/платное):");
                string raspr1 = Console.ReadLine();
                R raspr = (R)Enum.Parse(typeof(R), raspr1, true);
                NP np = new NP(raz, year, version, obl, par, raspr);
                Add(np);
            }
            else if (x == 3){
                Console.WriteLine("Введите жанр:");
                string genre = Console.ReadLine();
                Console.WriteLine("Введите возрастное ограничение:");
                int age = int.Parse(Console.ReadLine());
                Console.WriteLine("Введите наличие светового режима (да/нет):");
                string setr1 = Console.ReadLine();
                YN setr = (YN)Enum.Parse(typeof(YN), setr1, true);
                GP game = new GP(raz, year, version, genre, age, setr);
                Add(game);
            }
        }
        public void DisplayAll(){
            Console.WriteLine("Вывод всех элементов: ");
            foreach (var item in items){
                if (item is OP op)
                    op.DisplayOP();
                else if (item is NP np)
                    np.DisplayNP();
                else if (item is GP gp)
                    gp.DisplayGP();
            }
        }
        public void DisplayOne(int num){
            if (items[num] is OP op)
                op.DisplayOP();
            else if (items[num] is NP np)
                np.DisplayNP();
            else if (items[num] is GP gp)
                gp.DisplayGP();
        }
    }
    public sealed class OP: PO{
    public YN proc;
    public YN tab;
    public YN prez;
    public OP(string raz, int year, int version, YN proc, YN tab, YN prez)
    :base (raz, year, version) { 
        this.proc = proc;
        this.tab = tab;
        this.prez = prez;
    }
    public void DisplayOP(){
            Console.WriteLine($"Офисный пакет\n" +
                $"Разработчик: {raz} \n" +
                $"Год выпуска: {year} \n" +
                $"Версия: {version} \n" +
                $"Наличие текстового процессора: {proc} \n" +
                $"Наличие электронных таблиц: {tab} \n" +
                $"Наличие презентаций: {prez} \n");
    }
    public override object Clone(){
        return new OP(raz, year, version, proc, tab, prez);
    }
}
public sealed class NP : PO{
    public string obl;
    public YN par;
    public R raspr;
    public NP(string raz, int year, int version, string obl, YN par, R raspr)
    :base(raz, year, version){
        this.obl = obl;
        this.par = par;
        this.raspr = raspr;
    }
    public void DisplayNP(){
        Console.WriteLine($"Научное приложение \n" +
            $"Разработчик: {raz} \n" +
            $"Год выпуска: {year} \n" +
            $"Версия: {version}  \n" +
            $"Область применения: {obl}\n" +
            $"Поддержка параллельных вычислений: {par}\n" +
            $"Тип распространения: {raspr} \n");
    }
}
public sealed class GP : PO{
    public string genre;
    public int age;
    public YN setr;
    public GP(string raz, int year, int version, string genre, int age, YN setr)
    :base(raz, year, version){
        this.genre = genre;
        this.age = age;
        this.setr = setr;
    }
    public void DisplayGP(){
        Console.WriteLine($"Разработчик: {raz} \n" +
            $"Год выпуска: {year} \n" +
            $"Версия: {version}  \n" +
            $"Жанр: {genre} \n" +
            $"Возрастное ограничение: {age} \n" +
            $"Наличие сетевого режима: {setr}  \n");
    }
}
}
