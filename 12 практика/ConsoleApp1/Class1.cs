using ConsoleApp1;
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
    public enum Type{
        ЭЛТ, 
        ЖК, 
        Плазма
    }
    public enum YN{
        нет,
        да
    }
    public class VideoTex{
        public string raz;
        public string model;
        public int year;

        public VideoTex(string raz, string model, int year){
            this.raz = raz;
            this.model = model;
            this.year = year;
        }
        protected virtual void DisplayBase(){
            Console.WriteLine($"Производитель: {raz} \n" +
            $"Модель: {model} \n" +
            $"Год начала выпуска: {year}");
        }
        public virtual void Display(){
            DisplayBase(); 
        }
    }
    public sealed class Mag: VideoTex{
        public YN zap;
        public YN ysk;
        public YN pylt;

        public Mag(string raz, string model, int year, YN zap, YN ysk, YN pylt)
        :base(raz, model, year){
            this.zap = zap;
            this.ysk = ysk;
            this.pylt = pylt;
        }
        public override void Display(){
            Console.WriteLine("Видеомагнитофон");
            base.Display(); 
            Console.WriteLine($"Возможность записи: {zap} \n" +
            $"Возможность ускоренного воспроизведения: {ysk} \n" +
            $"Наличие пульта ДУ: {pylt} \n");
        }
    }
    public sealed class TV: VideoTex{
        public int diag;
        public Type type;
        public string soot;
        public YN hdmi;
        public TV(string raz, string model, int year, int diag, Type type, string soot, YN hdmi)
        :base(raz, model, year){
            this.diag = diag;
            this.type = type;
            this.soot = soot;
            this.hdmi = hdmi;
        }
        public override void Display(){
            Console.WriteLine("Телевизор");
            base.Display(); 
            Console.WriteLine($"Диагональ в дюймах: {diag} \n" +
            $"Тип: {type} \n" +
            $"Соотношение сторон: {soot} \n" +
            $"Поддержка HDMI-интерфейса: {hdmi} \n");
        }}}
public enum SortCr{
    Byraz = 1,
    Bymodel = 2,
    Byyear = 3,
    Bydiag = 4
}
public enum Sort{
    asc = 0,
    desc = 1
}
public class TVComparer : IComparer<TV>{
    SortCr sortCr;
    Sort sort;
    public TVComparer(SortCr sortCr1, Sort sort1)    {
        sortCr = sortCr1;
        sort = sort1;
    }
    public int Compare(TV x, TV y)    {
        switch (sort){
            case Sort.asc:
                switch (sortCr) {
                    case SortCr.Byraz:
                        return string.Compare(x.raz, y.raz);
                    case SortCr.Bymodel:
                        return string.Compare(x.model, y.model);
                    case SortCr.Byyear:
                        return Comparer<int>.Default.Compare(x.year, y.year);
                    case SortCr.Bydiag:
                        return Comparer<int>.Default.Compare(x.diag, y.diag);
                    default:
                        throw new ArgumentException("Неверный критерий сортировки");
                }

            case Sort.desc:
                switch (sortCr){
                    case SortCr.Byraz:
                        return string.Compare(x.raz, y.raz);
                    case SortCr.Bymodel:
                        return string.Compare(x.model, y.model);
                    case SortCr.Byyear:
                        return Comparer<int>.Default.Compare(x.year, y.year);
                    case SortCr.Bydiag:
                        return Comparer<int>.Default.Compare(x.diag, y.diag);
                    default:
                        throw new ArgumentException("Неверный критерий сортировки");
                }
        }
        return 0;
    }
}
