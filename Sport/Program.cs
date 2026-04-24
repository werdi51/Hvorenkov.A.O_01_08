using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                //запрос действия у пользователя
                Console.WriteLine("1- создать спортсмена, 2- создать спортсмена с параметром, 3- показать списки");
                int choise = int.Parse(Console.ReadLine());

                //выполнение кода в соответствии с выбором
                switch (choise)
                {
                    //создание нового
                    case 1:
                        {

                            Console.WriteLine("напишите рост");
                            double name = double.Parse(Console.ReadLine());

                            Console.WriteLine("Напишите возраст");
                            string Rate = Console.ReadLine();

                            Console.WriteLine("Введите вес");
                            string RamSize = Console.ReadLine();

                            double ram;
                            int ratee;

                            //минимальная проверка полей
                            if (name>0 && int.TryParse(Rate, out ratee) && double.TryParse(RamSize, out ram))
                            {
                                Sportsmen somePC = new Sportsmen(name, ratee, ram);
                                bool yes = somePC.AddList();
                                //сообщение о статусе выполнения
                                if (yes)
                                {
                                    Console.WriteLine("добавлено");
                                }
                                else
                                {
                                    Console.WriteLine("ошибка добавления");
                                }
                            }
                            else
                            {
                                Console.WriteLine("недопустимые значения");
                            }

                        }
                        break;
                        //добавление нового спортсмена с параметром
                    case 2:
                        {
                            Console.WriteLine("напишите рост");
                            int name = int.Parse(Console.ReadLine());

                            Console.WriteLine("Напишите возраст");
                            string Rate = Console.ReadLine();

                            Console.WriteLine("Введите вес");
                            string RamSize = Console.ReadLine();

                            Console.WriteLine("Толстый или худой 1-да 2-нет (по умолчанию false)");
                            string HDDS = Console.ReadLine();

                            int fat;

                            int.TryParse(HDDS, out fat);

                            bool Status = false;
                            //минимальная проверка полей

                            if (fat == 1)
                            {
                                Status= true;
                            }
                            else if (fat == 2)
                            {
                                Status = false;
                            }

                            double ram;
                            int ratee;
                            //минимальная проверка полей

                            if (name>0 && int.TryParse(Rate, out ratee) && double.TryParse(RamSize, out ram))
                            {
                                Fats somePC = new Fats(name, ratee, ram, Status);
                                bool yes = somePC.AddList();
                                //сообщение о статусе выполнения

                                if (yes)
                                {
                                    Console.WriteLine("добавлено С параметром");
                                }
                                else
                                {
                                    Console.WriteLine("ошибка добавления");
                                }
                            }
                            else
                            {
                                Console.WriteLine("недопустимые значения");
                            }


                        }
                        break;

                    case 3:
                        {
                            //вывод списка всех спортсменов
                            List<Sportsmen> listD = Sportsmen.GetList();
                            List<Fats> listW = Fats.GetList();
                            Console.WriteLine();

                            //если список пустой то список не выводится
                            if (listD.Count() != 0)
                            {
                                Console.WriteLine("список обычных спортсменов");
                                for (int i = 0; i < listD.Count(); i++)
                                {
                                    Console.WriteLine(listD[i].Data());
                                }
                            }


                            Console.WriteLine("");
                            //если список пустой то список не выводится

                            if (listW.Count() != 0)
                            {
                                Console.WriteLine("список не обычных не спортсменов");
                                for (int i = 0; i < listW.Count(); i++)
                                {
                                    Console.WriteLine(listW[i].Data());
                                }
                                Console.WriteLine("");
                            }

                            //удаление элементов списка
                            Console.WriteLine("1-удалить эл-ты из 1 списка, 2-удалить эл-ты из 2 списка");
                            int chois = int.Parse(Console.ReadLine());

                            string input;
                            int inp;
                            //выбор какой именно элемент удалить в выбраном списке
                            switch (chois)
                            {

                                case 1:
                                    {
                                        Console.WriteLine("какой элемент вы хотите удалить");
                                        input = Console.ReadLine();


                                        if (int.TryParse(input, out inp))
                                        {
                                            Sportsmen.removeAt(inp);
                                        }

                                        break;
                                    }
                                case 2:
                                    {
                                        Console.WriteLine("какой элемент вы хотите удалить");
                                        input = Console.ReadLine();

                                        if (int.TryParse(input, out inp))
                                        {
                                            Fats.removeAt(inp);
                                        }

                                        break;
                                    }
                            }
                        }
                        break;

                }




            }



        }
    }
}
