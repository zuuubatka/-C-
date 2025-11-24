using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConsoleApp1
{
    /// <summary>
    /// Интерфейс для клонирования объектов.
    /// </summary>
    public interface ICloneable
    {
        /// <summary>
        /// Создает копию текущего объекта.
        /// </summary>
        /// <returns>Копия текущего объекта.</returns>
        object Clone();
    }

    /// <summary>
    /// Перечисление для типа распространения.
    /// </summary>
    public enum R
    {
        /// <summary>
        /// Бесплатное распространение.
        /// </summary>
        бесплатное,
        /// <summary>
        /// Платное распространение.
        /// </summary>
        платное
    }

    /// <summary>
    /// Перечисление для ответа "да" или "нет".
    /// </summary>
    public enum YN
    {
        /// <summary>
        /// Ответ "нет".
        /// </summary>
        нет,
        /// <summary>
        /// Ответ "да".
        /// </summary>
        да
    }

    /// <summary>
    /// Базовый класс для программных объектов.
    /// </summary>
    public class PO : ICloneable
    {
        /// <summary>
        /// Разработчик программного объекта.
        /// </summary>
        public string raz;
        /// <summary>
        /// Год выпуска программного объекта.
        /// </summary>
        public int year;
        /// <summary>
        /// Версия программного объекта.
        /// </summary>
        public int version;

        /// <summary>
        /// Конструктор класса PO.
        /// </summary>
        /// <param name="raz">Разработчик.</param>
        /// <param name="year">Год выпуска.</param>
        /// <param name="version">Версия.</param>
        public PO(string raz, int year, int version)
        {
            this.raz = raz;
            this.year = year;
            this.version = version;
        }

        /// <summary>
        /// Создает копию текущего объекта.
        /// </summary>
        /// <returns>Копия текущего объекта.</returns>
        public virtual object Clone()
        {
            return new PO(raz, year, version);
        }
    }

    /// <summary>
    /// Класс для коллекции программных объектов.
    /// </summary>
    public class Colection
    {
        private List<PO> items = new List<PO>();

        /// <summary>
        /// Добавляет программный объект в коллекцию.
        /// </summary>
        /// <param name="item">Программный объект.</param>
        public void Add(PO item)
        {
            items.Add(item);
        }

        /// <summary>
        /// Удаляет программный объект из коллекции по индексу.
        /// </summary>
        
        public void Remove(int num)
        {
            /// <param name="num">Индекс удаляемого объекта.</param>
            items.RemoveAt(num);
        }
        /// <summary>
        /// Ввод данных о программном объекте от пользователя.
        /// </summary>
        public void Input()
        {
            /// <summary>
            /// Запрашивает тип элемента у пользователя.
            /// </summary>
            Console.WriteLine("Введите тип элемента: 1 - офисный пакет, 2 - научное приложение, 3 - игра");
            int x = int.Parse(Console.ReadLine());

            /// <summary>
            /// Запрашивает информацию о разработчике.
            /// </summary>
            Console.WriteLine("Введите разработчика:");
            string raz = Console.ReadLine();

            /// <summary>
            /// Запрашивает год выпуска.
            /// </summary>
            Console.WriteLine("Введите год выпуска:");
            int year = int.Parse(Console.ReadLine());

            /// <summary>
            /// Запрашивает версию.
            /// </summary>
            Console.WriteLine("Введите версию:");
            int version = int.Parse(Console.ReadLine());

            if (x == 1) // Если выбран офисный пакет
            {
                /// <summary>
                /// Запрашивает наличие текстового процессора.
                /// </summary>
                Console.WriteLine("Введите наличие текстового процессора (да/нет):");
                string proc1 = Console.ReadLine();
                YN proc = (YN)Enum.Parse(typeof(YN), proc1, true);

                /// <summary>
                /// Запрашивает наличие электронных таблиц.
                /// </summary>
                Console.WriteLine("Введите наличие электронных таблиц (да/нет):");
                string tab1 = Console.ReadLine();
                YN tab = (YN)Enum.Parse(typeof(YN), tab1, true);

                /// <summary>
                /// Запрашивает наличие презентаций
                /// </summary>
                Console.WriteLine("Введите наличие презентаций (да/нет):");
                string prez1 = Console.ReadLine();
                YN prez = (YN)Enum.Parse(typeof(YN), prez1, true);
            }
            else if (x == 2) // Если выбрано научное приложение
            {
                /// <summary>
                /// Запрашивает область применения
                /// </summary>
                Console.WriteLine("Введите область применения:");
                string obl = Console.ReadLine();

                /// <summary>
                /// Запрашивает наличие поддержки параллельных вычислений
                /// </summary>
                Console.WriteLine("Введите наличие поддержки параллельных вычислений (да/нет):");
                string par1 = Console.ReadLine();
                YN par = (YN)Enum.Parse(typeof(YN), par1, true);

                /// <summary>
                /// Запрашивает тип распространения
                /// </summary>
                Console.WriteLine("Введите тип распространения (бесплатное/платное):");
                string raspr1 = Console.ReadLine();
                R raspr = (R)Enum.Parse(typeof(R), raspr1, true);
            }
            else if (x == 3) /// Если выбрана игра
            {
                /// <summary>
                /// Запрашивает жанр игры
                /// </summary>
                Console.WriteLine("Введите жанр:");
                string genre = Console.ReadLine();

                /// <summary>
                /// Запрашивает возрастное ограничение
                /// </summary>
                Console.WriteLine("Введите возрастное ограничение:");
                int age = int.Parse(Console.ReadLine());

                /// <summary>
                /// Запрашивает наличие светового режима
                /// </summary>
                Console.WriteLine("Введите наличие светового режима (да/нет):");
                string setr1 = Console.ReadLine();
                YN setr = (YN)Enum.Parse(typeof(YN), setr1, true);
            }
        }
        /// <summary>
        /// Отображает все программные объекты в коллекции.
        /// </summary>
        public void DisplayAll()
        {
            foreach (var item in items)
                Console.WriteLine(item);
        }

        /// <summary>
        /// Отображает один программный объект по индексу.
        /// </summary>
        /// <param name="num">Индекс отображаемого объекта.</param>
        public void DisplayOne(int num)
        {
            Console.WriteLine("Введите номер: ");
            num = int.Parse(Console.ReadLine());
            Console.WriteLine(items[num]);
        }
    }

    /// <summary>
    /// Класс для офисного пакета, наследующий от PO.
    /// </summary>
    public sealed class OP : PO
    {
        /// <summary>
        /// Наличие текстового процессора.
        /// </summary>
        public YN proc;
        /// <summary>
        /// Наличие электронных таблиц.
        /// </summary>
        public YN tab;
        /// <summary>
        /// Наличие презентаций.
        /// </summary>
        public YN prez;

        /// <summary>
        /// Конструктор класса OP.
        /// </summary>
        /// <param name="raz">Разработчик.</param>
        /// <param name="year">Год выпуска.</param>
        /// <param name="version">Версия.</param>
        /// <param name="proc">Наличие текстового процессора.</param>
        /// <param name="tab">Наличие электронных таблиц.</param>
        /// <param name="prez">Наличие презентаций.</param>
        public OP(string raz, int year, int version, YN proc, YN tab, YN prez)
            : base(raz, year, version)
        {
            this.proc = proc;
            this.tab = tab;
            this.prez = prez;
        }

        /// <summary>
        /// Отображает информацию об офисном пакете.
        /// </summary>
        public void DisplayOP()
        {
            Console.WriteLine($"Офисный пакет\n" +
                $"Разработчик: {raz} \n" +
                $"Год выпуска: {year} \n" +
                $"Версия: {version} \n" +
                $"Наличие текстового процессора: {proc} \n" +
                $"Наличие электронных таблиц: {tab} \n" +
                $"Наличие презентаций: {prez} \n");
        }

        /// <summary>
        /// Создает копию текущего объекта.
        /// </summary>
        /// <returns>Копия текущего объекта.</returns>
        public override object Clone()
        {
            return new OP(raz, year, version, proc, tab, prez);
        }
    }

    /// <summary>
    /// Класс для научного приложения, наследующий от PO.
    /// </summary>
    public sealed class NP : PO
    {
        /// <summary>
        /// Область применения научного приложения.
        /// </summary>
        public string obl;
        /// <summary>
        /// Наличие поддержки параллельных вычислений.
        /// </summary>
        public YN par;
        /// <summary>
        /// Тип распространения.
        /// </summary>
        public R raspr;

        /// <summary>
        /// Конструктор класса NP
        /// </summary>
        /// <param name="raz">Разработчик</param>
        /// <param name="year">Год выпуска</param>
        /// <param name="version">Версия</param>
        /// <param name="obl">Область применения.</param>
        /// <param name="par">Наличие поддержки параллельных вычислений.</param>
        /// <param name="raspr">Тип распространения.</param>
        public NP(string raz, int year, int version, string obl, YN par, R raspr)
            : base(raz, year, version)
        {
            this.obl = obl;
            this.par = par;
            this.raspr = raspr;
        }

        /// <summary>
        /// Отображает информацию о научном приложении.
        /// </summary>
        public void DisplayOP()
        {
            Console.WriteLine($"Научное приложение \n" +
                $"Разработчик: {raz} \n" +
                $"Год выпуска: {year} \n" +
                $"Версия: {version}  \n" +
                $"Область применения: {obl}\n" +
                $"Поддержка параллельных вычислений: {par}\n" +
                $"Тип распространения: {raspr} \n");
        }

        /// <summary>
        /// Создает копию текущего объекта.
        /// </summary>
        /// <returns>Копия текущего объекта.</returns>
        public override object Clone()
        {
            return new NP(raz, year, version, obl, par, raspr);
        }
    }

    /// <summary>
    /// Класс для игры, наследующий от PO.
    /// </summary>
    public sealed class GP : PO
    {
        /// <summary>
        /// Жанр игры.
        /// </summary>
        public string genre;
        /// <summary>
        /// Возрастное ограничение.
        /// </summary>
        public int age;
        /// <summary>
        /// Наличие сетевого режима.
        /// </summary>
        public YN setr;

        /// <summary>
        /// Конструктор класса GP.
        /// </summary>
        /// <param name="raz">Разработчик.</param>
        /// <param name="year">Год выпуска.</param>
        /// <param name="version">Версия.</param>
        /// <param name="genre">Жанр игры.</param>
        /// <param name="age">Возрастное ограничение.</param>
        /// <param name="setr">Наличие сетевого режима.</param>
        public GP(string raz, int year, int version, string genre, int age, YN setr)
            : base(raz, year, version)
        {
            this.genre = genre;
            this.age = age;
            this.setr = setr;
        }

        /// <summary>
        /// Отображает информацию об игре.
        /// </summary>
        public void DisplayOP()
        {
            Console.WriteLine($"Разработчик: {raz} \n" +
                $"Год выпуска: {year} \n" +
                $"Версия: {version}  \n" +
                $"Жанр: {genre} \n" +
                $"Возрастное ограничение: {age} \n" +
                $"Наличие сетевого режима: {setr}  \n");
        }

        /// <summary>
        /// Создает копию текущего объекта.
        /// </summary>
        /// <returns>Копия текущего объекта.</returns>
        public override object Clone()
        {
            return new GP(raz, year, version, genre, age, setr);
        }
    }
}
    
