using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // типы данных:
            // int, long (4l) - целые числа
            // float (3.14f), double (3.14), decimal (3.14m) - числа с плавающей точкой (запятой)
            // bool - булево значение (правда / ложь)
            // char - одиночный символ (в одинарных кавычках)
            // string - набор символов (в двойных кавычках)

            Console.WriteLine("Введите Ваше имя:"); // выводим текст в консоль
            string name = Console.ReadLine(); // получаем от пользователя ввод, сохраняем его в переменную name

            int age = 19; // объявляем переменную myAge, присваиваем в нее значение 20

            Console.WriteLine(); // выводим пустую строку

            Console.WriteLine("Ваши данные:");
            Console.WriteLine(name); // выводим значение переменной name
            Console.WriteLine(age); // выводим значение переменной age

            // арифметические операции
            // +, -, *, /
            // % (процент) - остаток от деления, 
            // // (два слеша) - целая часть от деления

            Console.WriteLine();
            Console.WriteLine("Введите Ваш возраст:");
            int myAge = int.Parse(Console.ReadLine()); // преобразуем строку в число
            int myAgeNY = myAge + 1;
            Console.WriteLine($"Через год Вам будет {myAgeNY} лет"); // вывод текста и переменных

            // операции сравнение
            // == (равно), != (не равно), >, <, >=, <=

            Console.WriteLine();

            // условные выражения. конструкция if..else:

            if (myAge == 20)
            {
                // выводится если myAge равен 20
                Console.WriteLine("А я знаю, что Вам 20 лет");
            }
            else if (myAge == 21)
            {
                // выводится если не сработали ветки выше, а myAge равен 21
                Console.WriteLine("А я знаю, что Вам 21 год");
            }
            else
            {
                // выводится если не сработали ветки выше
                Console.WriteLine("Вам не 20 лет");
            }

            // логические операции
            // || - (ИЛИ) когда хотя бы одно условие верное
            // && - (И) когда ВСЕ условия верные
            // ! - (НЕ) меняет значение на противоположение (true на false, а false на true)

            Console.WriteLine();

            int num1 = 10;
            int num2 = 20;

            if (num1 == 10 && num2 == 20)
            {
                Console.WriteLine("Первое число = 10, а второе = 20");
            }

            if (num1 == 10 || num2 == 20)
            {
                Console.WriteLine("Либо первое число = 10, либо второе = 20");
            }

            if (!(num1 == 10)) // num1 != 10
            {
                Console.WriteLine("Первое число не равно 10");
            }

            // циклы:
            // for - выполняется определенное количество раз, до выполнения условия
            // foreach - перебор элементов коллекции (списка, массива)
            // while - пока выполняется условие
            // do..while - пока выполняется условие, но хотя бы 1 раз

            Console.WriteLine();

            for (int i = 0; i < 5; i++) // начали с 0. выполняется пока i < 5. с каждым выполнением цикла i увеличивается на 1.
            {
                Console.WriteLine(i);
            }

            Console.WriteLine();

            foreach (char c in name) // строка (string) состоит из символов (char)
            {
                Console.WriteLine(c);
            }

            Console.WriteLine();

            int num = 10;
            while (num < 50) // остановится, когда num будет равно 50 или больше
            {
                Console.WriteLine("Сейчас num = " + num); // если складывать строку и число/строку, то они склеиваются
                num = int.Parse(Console.ReadLine()); // меняем (перезаписываем) значение num на ввод пользователя
            }

            Console.WriteLine();

            for (int i = 0; i < 10; i++)
            {
                if (i == 3)
                {
                    // начинаем сдедующую итерацию
                    continue;
                }
                else if (i == 5)
                {
                    // заканчиваем цикл
                    break;
                }
                Console.WriteLine(i);
            }
        }
    }
}
