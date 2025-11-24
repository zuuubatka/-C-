using _1;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1
{
    public class Route : IEnumerable<string>{
        private List<string> items = new List<string>();
        public IEnumerator<string> GetEnumerator(){
            return items.GetEnumerator(); 
        }
        IEnumerator IEnumerable.GetEnumerator(){
            return GetEnumerator();
        }
        public int number;
        public string stationbeg;
        public string stationend;
        public string timebeg;
        public string timeend;
        public Route(int number, string stationbeg, string stationend, string timebeg, string timeend){
            this.number = number;
            this.stationbeg = stationbeg;
            this.stationend = stationend;
            this.timebeg = timebeg;
            this.timeend = timeend;
        }
        public Route(string input){
            string[] parts = input.Split(',');
            if (parts.Length != 5)
                throw new ArgumentException("Неверный ввод. Ожидается: Номер маршрута, Станция отправления, Конечная станция, Время отправления, Время прибытия.");
            if (!int.TryParse(parts[0].Trim(), out number) || number < 1000 || number > 9999)
                throw new ArgumentException("Номер маршрута должен быть четырехзначным целым числом.");
            stationbeg = parts[1].Trim();
            stationend = parts[2].Trim();
            timebeg = parts[3].Trim();
            timeend = parts[4].Trim();
            if (stationbeg.Length > 15 || stationend.Length > 15)
                throw new ArgumentException("Станции не могут превышать 15 символов.");
            if (!TimeSpan.TryParse(parts[3].Trim(), out TimeSpan timeBeg))
                throw new ArgumentException("Время должно быть в формате чч:мм.");
            if (!TimeSpan.TryParse(parts[4].Trim(), out TimeSpan timeEnd))
                throw new ArgumentException("Время должно быть в формате чч:мм.");
        }
        public override string ToString(){
            return $"Номер маршрута: {number}, Начальная станция: {stationbeg}, Конечная станция: {stationend}, " +
                $"Время отправления: {timebeg}, Время прибытия: {timeend}";
        }
    }
}
public enum SortCr{
    Bynumber = 0,
    Bystationbeg = 1,
    Bystationend = 2,
    Bytimebeg = 3,
    Bytimeend = 4
}
public enum Sort{
    asc = 0,
    desc = 1
}
public class RouteComparer : IComparer<Route>{
    SortCr sortCr;
    Sort sort;
    public RouteComparer(SortCr sortCr1, Sort sort1){
        sortCr = sortCr1;
        sort = sort1;
    }
    public int Compare(Route x, Route y){
        switch (sort){
            case Sort.asc:
                switch (sortCr){
                    case SortCr.Bynumber:
                        return Comparer<int>.Default.Compare(x.number, y.number);
                    case SortCr.Bystationbeg:
                        return string.Compare(x.stationbeg, y.stationbeg);
                    case SortCr.Bystationend:
                        return string.Compare(x.stationend, y.stationend);
                    case SortCr.Bytimebeg:
                        return string.Compare(x.timebeg, y.timebeg);
                    case SortCr.Bytimeend:
                        return string.Compare(x.timeend, y.timeend);
                    default:
                        throw new ArgumentException("Неверный критерий сортировки");
                }
            case Sort.desc:
                switch (sortCr){
                    case SortCr.Bynumber:
                        return Comparer<int>.Default.Compare(y.number, x.number);
                    case SortCr.Bystationbeg:
                        return string.Compare(y.stationbeg, x.stationbeg);
                    case SortCr.Bystationend:
                        return string.Compare(y.stationend, x.stationend);
                    case SortCr.Bytimebeg:
                        return string.Compare(y.timebeg, x.timebeg);
                    case SortCr.Bytimeend:
                        return string.Compare(y.timeend, x.timeend);
                    default:
                        throw new ArgumentException("Неверный критерий сортировки");
                }
        }
        return 0;
    }
}



