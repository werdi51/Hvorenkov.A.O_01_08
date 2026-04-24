using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operator
{
    public class Sportsmen
    {
        //приватный список класса родителя
        private static List<Sportsmen> Sports = new List<Sportsmen>();
        //приватные поля родительского класса
        private double Height;
        private int Year;
        private double Weight;
        //конструктор родительского класса
        public Sportsmen(double he, int Y, double W)
        {
            Height = he;
            Year = Y;
            Weight = W;
        }
        //получение списка элементов текущего класса

        public static List<Sportsmen> GetList()
        {
            return Sports;
        }

        //расчет Q

        public virtual double Calculate_Q()
        {
            return (Height *1.8) - (Year *4.7) +(Weight * 9.6) +1255;
        }
        //вывод данных в классе

        public virtual string Data()
        {
            string str = "Рост " + Height + " Возраст " + Year + " Вес " + Weight + " Q " + Calculate_Q();

            return str;
        }
        //добавление с список

        public virtual bool AddList()
        {
            if (isValid())
            {
                Sports.Add(this);
                return true;
            }
            else
            {
                return false;
            }
        }
        //удаление в списке

        public static void removeAt(int index)
        {
            if (index > 0 && index <= Sports.Count())
            {
                if (index == 1 && Sports.Count == 1)
                {
                    Sports.Clear();
                }
                else
                {
                    Sports.RemoveAt(index);
                }

            }
        }
        //множественное удаление
        public void removeAt(int index, int count)
        {
            if (index > 0 && index < Sports.Count())
            {
                if (count > 0 && count < Sports.Count())
                {
                    Sports.RemoveRange(index, count);
                }
            }
        }
        //проверка на коррекность полученных данных

        public virtual bool isValid()
        {
            if (Height >= 0 && Height < 300 && Year >= 0 && Year < 100 && Weight >= 0 && Weight <= 300)
            {
                return true;
            }

            return false;
        }
        //расчет среднего Q
        public static double AverageQ()
        {
            double Val = 0;
            for (int i = 0; i < Sports.Count(); i++)
            {
                Val += Sports[i].Calculate_Q();
            }

            Val = Val / Sports.Count();

            return Val;
        }
    }
}
