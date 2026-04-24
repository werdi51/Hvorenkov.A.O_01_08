using Microsoft.VisualStudio.TestTools.UnitTesting;

using Operator;

using System;

namespace Tests_Sport
{
    [TestClass]
    public class Tests
    {
        //тест на правильный расчет Q обычного спортсмена
        [TestMethod]
        public void DefaultQCorrect()
        {
            Sportsmen newSport = new Sportsmen(10, 30,12);

            double res = 1247.2;

            double summ = newSport.Calculate_Q();

            Assert.AreEqual(res, summ,0.01);

        }
        //тест на правильный расчет Q необычного спортсмена с параметром True

        [TestMethod]
        public void ModifiedQCorrectWithTrue()
        {
            Fats newSport = new Fats(10, 30, 12,true);

            double res = 647.2;

            double summ = newSport.Calculate_Q();

            Assert.AreEqual(res, summ, 0.01);

        }
        //тест на правильный расчет Q необычного спортсмена с параметром False
        [TestMethod]
        public void ModifiedQCorrectWithFalse()
        {
            Fats newSport = new Fats(10, 30, 12, false);

            double res = 2147.2;

            double summ = newSport.Calculate_Q();

            Assert.AreEqual(res, summ, 0.01);

        }
        //Проверка на неправильный ввод даныных в обычном классе
        [TestMethod]
        public void DefaultInCorrect1()
        {
            Sportsmen newSport = new Sportsmen(-2, 30, 12);

            bool rez = newSport.isValid() ;

            Assert.AreEqual(false, rez);

        }
        //Проверка на неправильный ввод даныных в обычном классе

        [TestMethod]
        public void DefaultInCorrect2()
        {
            Sportsmen newSport = new Sportsmen(2, -123, 12);

            bool rez = newSport.isValid();

            Assert.AreEqual(false, rez);

        }
        //Проверка на неправильный ввод даныных в обычном классе

        [TestMethod]
        public void DefaultInCorrect3()
        {
            Sportsmen newSport = new Sportsmen(44, 30, -22);

            bool rez = newSport.isValid();

            Assert.AreEqual(false, rez);

        }
        //Проверка на неправильный ввод данных в классе наследнике

        [TestMethod]
        public void ModifiedInCorrect1()
        {
            Fats newSport = new Fats(-2, 30, 12,false);

            bool rez = newSport.isValid();

            Assert.AreEqual(false, rez);

        }
        //Проверка на неправильный ввод данных в классе наследнике

        [TestMethod]
        public void ModifiedInCorrect2()
        {
            Fats newSport = new Fats(1, -2, 12, false);

            bool rez = newSport.isValid();

            Assert.AreEqual(false, rez);

        }
        //Проверка на неправильный ввод данных в классе наследнике

        [TestMethod]
        public void ModifiedInCorrect3()
        {
            Fats newSport = new Fats(2, 30, -12, false);

            bool rez = newSport.isValid();

            Assert.AreEqual(false, rez);

        }
        //Проверка на неправильный ввод данных в классе наследнике

        [TestMethod]
        public void ModifiedInCorrect4()
        {
            Fats newSport = new Fats(2, 30, -12, true);

            bool rez = newSport.isValid();

            Assert.AreEqual(false, rez);

        }
        //Проверка на неправильный ввод данных в классе наследнике

        [TestMethod]
        public void ModifiedInCorrect5()
        {
            Fats newSport = new Fats(2, -30, 12, true);

            bool rez = newSport.isValid();

            Assert.AreEqual(false, rez);

        }
        //Проверка на неправильный ввод данных в классе наследнике

        [TestMethod]
        public void ModifiedInCorrect6()
        {
            Fats newSport = new Fats(-2, 30, 12, true);

            bool rez = newSport.isValid();

            Assert.AreEqual(false, rez);

        }
    }
}
