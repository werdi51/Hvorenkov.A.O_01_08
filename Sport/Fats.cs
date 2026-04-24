using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operator
{
    public class Fats : Sportsmen
    {
        //обьявление списка дочерних элементов
        private static List<Fats> fats_Sportsmens = new List<Fats>();
        //доп поле в классе наследнике
        private bool FatOrNot;
        //конструктор класса наследника
        public Fats(double H, int Y, double W, bool FatOr) : base(H, Y, W)
        {
            FatOrNot = FatOr;
        }
        //получение списка элементов текущего класса
        public static new List<Fats> GetList()
        {
            return fats_Sportsmens;
        }
        //проверка на коррекность полученных данных
        public override bool isValid()
        {
            return base.isValid();
        }
        //добавление с список
        public virtual bool AddList()
        {
            bool val = false;
            bool validation = isValid(val);

            if (validation)
            {
                fats_Sportsmens.Add(this);
                return true;
            }
            else
            {
                return false;
            }
        }
        //переопределение корректности данных
        public bool isValid(bool asdasd)
        {
            asdasd = base.isValid();

            return asdasd;
        }

        //вывод данных в классе
        public override string Data()
        {

            string str = base.Data() + "  "+ FatOrNot;

            return str;
        }
        
        //расчет Q
        public override double Calculate_Q()
        {
            double calculate = base.Calculate_Q();

            double calk = 0;

            if (FatOrNot)
            {
                calk = calculate-600;
            }
            else
            {
                calk = calculate+900;
            }

            return calk;
        }
        //удаление в списке
        public new static void removeAt(int index)
        {
            if (index > 0 && index <= fats_Sportsmens.Count())
            {
                if (index == 1 && fats_Sportsmens.Count == 1)
                {
                    fats_Sportsmens.Clear();
                }
                else
                {
                    fats_Sportsmens.RemoveAt(index);
                }

            }
        }


    }
}
