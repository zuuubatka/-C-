using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1
{
    public interface Maintainable{
        bool need { get; set; }
        void repair();
        void a();
    }
    public interface Weather{
        bool storm { get; }
        void react(string weatherType);
    }
    public class Ship : Maintainable, Weather{
        public string name;
        public int len;
        public int width;
        public event EventHandler situation;
        public bool need { get; set; }
        public void repair() {
            Console.WriteLine($"Корабль {name} отремонтирован");
            need = false;
        }
        public virtual bool storm => false;
        public virtual void react(string weatherType){
            if (weatherType == "шторм" && !storm){
                Console.WriteLine($"Корабль {name} не может плыть в шторм!");
                situation.Invoke(this, EventArgs.Empty);
            }
        }
        protected void ReportEmergency(){
            situation.Invoke(this, EventArgs.Empty);
        }
        public void a()
        {
            Console.WriteLine("jknj");
            need = true;
        }
    }
    public class Sealboat : Ship{
        public int countpar;
        public int heightpar;
        public override bool storm => false;
        public override void react(string weatherType) {
            if (weatherType == "сильный ветер") {
                Console.WriteLine("Убираем часть парусов");
            }
            base.react(weatherType);
        }
    }
    public class Steamship : Ship{
        public string type;
        public int counttr;
        public override bool storm => true;

        public override void react(string weatherType)  {
            if (weatherType == "штиль") {
                Console.WriteLine("Продолжаем движение на паровой тяге");
            }
            base.react(weatherType);
        }
    }
    internal class Program{

        static void Main(string[] args) {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Clear();
            Sealboat sailboat = new Sealboat { name = "Алые паруса", len = 80, width = 15, countpar = 3, heightpar = 30 };
            Steamship steamship = new Steamship { name = "Титаник", len = 250, width = 40, type = "Паровой", counttr = 4 };
            sailboat.situation += situation;
            steamship.situation += situation;
            Console.WriteLine("Демонстрация ремонта");
            steamship.need = true;
            if (steamship.need){
                steamship.repair();
            }
            sailboat.need = true;
            sailboat.repair();
            sailboat.a();
            Console.WriteLine("\nРеакция на погоду");
            string[] weatherConditions = { "ясно", "сильный ветер", "штиль", "шторм" };
            foreach (var weather in weatherConditions) {
                Console.WriteLine($"\nПогода меняется на: {weather}");
                sailboat.react(weather);
                steamship.react(weather);
            }
        }

        

        
        static void situation(object sender, EventArgs e){
            Ship shipt = sender as Ship;
            Console.WriteLine($"Чрезвычайная ситуация на корабле {shipt.name}!");
        }
    }
}
