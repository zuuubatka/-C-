using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1
{
    internal class Date : ICloneable
    {
        private int day;
        private int month;
        private int year;

        public Date(int day1, int month1, int year1)
        {
            day = day1;
            month = month1;
            year = year1;
        }

        public int Day
        {
            get { return day; }
            private set { day = value; }
        }

        
        public int Month
        {
            get { return month; }
            private set { month = value; }
        }

        
        public int Year
        {
            get { return year; }
            private set { year = value; }
        }

        public object Clone()
        {
            return new Date(Day, Month, Year);
        }

        public string Next()
        {
            Day = Day + 1;
            if (Day > 30)
            {
                Month = Month + 1;
                return $"{Day-30} {GetMonthName(Month)} {Year} г.";
            }
            else
            {
                return $"{Day} {GetMonthName(Month)} {Year} г.";
            }
        }

        public string Prev()
        {
            Day = Day - 1;
            if (Day < 1)
            {
                Month = Month - 1;
                return $"{30-Day} {GetMonthName(Month)} {Year} г.";
            }
            return $"{Day} {GetMonthName(Month)} {Year} г.";
        }

        public bool IsLeapYear()
        {
            if ((Year % 4==0 && Year % 100 != 0) ||( Year % 400 == 0))
                return true;
            else
                return false;
        }

        public string Plus (int x)
        {
            Day = Day + x;
            if (Day > 30)
            {
                Month = Month + 1;
                return $"{Day - 30} {GetMonthName(Month)} {Year} г.";
            }
            return $"{Day} {GetMonthName(Month)} {Year} г.";
        }

        public string Minus(int x)
        {
            Day = Day - x;
            Day = Day - 1;
            if (Day < 1)
            {
                Month = Month - 1;
                return $"{30+Day} {GetMonthName(Month)} {Year} г.";
            }
            return $"{Day} {GetMonthName(Month)} {Year} г.";
        }

        private string GetMonthName(int month)
        {
            string[] monthNames =
            {
            "января", "февраля", "марта", "апреля",
            "мая", "июня", "июля", "августа",
            "сентября", "октября", "ноября", "декабря"
        };

            return monthNames[Month - 1];
        }

        public override string ToString()
        {
            return $"{Day} {GetMonthName(Month)} {Year} г.";
        }


    }
}
