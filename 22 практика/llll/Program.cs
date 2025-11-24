using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace llll
{
    interface IObserver
    {
        void Update(Object ob);
    }
    interface IObservable
    {
       // void AddObserver(IObserver o);
        //void RemoveObserver(IObserver o);
        void NotifyObservers();
    }

    public class hhjh
    {
        public string name;
        public int yu;

        public hhjh(string Name, int Yu) {
            this.name = Name;
            this.yu = yu;
        }
    }

    public class Subject : IObservable
    {
        private hhjh state;
        public void NotifyObservers()
        {
            
                observer.Update(state);
            
        }

        public void SetState(hhjh newState)
        {
            state = newState;
            NotifyObservers();
        }
    }
        internal class Program
    {
        static void Main(string[] args)
        {
        }
    }
}
