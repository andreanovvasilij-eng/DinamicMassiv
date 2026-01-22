using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DinamicMassiv
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Пример 1: Базовое использование List<T>
            // 1 Создание динамического массива (списка)
            List<int> numbers = new List<int>();
            // Добавление элементов
            numbers.Add(10);
            numbers.Add(20);
            numbers.Add(30);
            numbers.Add(40);
            numbers.Add(50);
            // Вывод элементов
            Console.WriteLine("Элементы списка:");
            foreach (int num in numbers)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();
            // Доступ по индексу
            Console.WriteLine($"Первый элемент: {numbers[0]}");
            Console.WriteLine($"Третий элемент: {numbers[2]}");
            // Количество элементов
            Console.WriteLine($"Количество элементов: {numbers.Count}");





            // Пример 2: Инициализация с начальными значениями

            //Способ 1: Создание с начальной емкостью
            List<string> names = new List<string>(10);
            //Способ 2: Инициализация с элементами
            List<int> number = new List<int> { 1, 2, 3, 4, 5 };
            //Способ 3: Из массива
            int[] array = { 10, 20, 30 };
            List<int> listFromArray = new List<int>(array);
            //Вывод всех способов
            Console.WriteLine("Способ 2 (инициализация):");
            foreach (int num in number)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();

            Console.WriteLine("Способ 3 (из массива):");
            foreach (int num in listFromArray)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();






            // Пример 3: Основные методы List<T>            
                List<string> fruits = new List<string>();

                //Добавление элементов
                fruits.Add("Яблоко");
                fruits.Add("Банан");
                fruits.Add("Апельсин");

                Console.WriteLine("После добавления:");
                for (int i = 0; i < fruits.Count; i++)
                {
                    Console.WriteLine($"[{i}] = {fruits[i]}");
                }

                //Вставка элемента
                fruits.Insert(1, "Виноград");
                Console.WriteLine("После вставки на позицию 1:");
                for (int i = 0; i < fruits.Count; i++)
                {
                    Console.WriteLine($"[{i}] = {fruits[i]}");
                }

                //Удаление элементов
                fruits.Remove("Банан"); //Удаление по значению
                Console.WriteLine("После удаления 'Банан':");
                for (int i = 0; i < fruits.Count; i++)
                {
                    Console.WriteLine($"[{i}] = {fruits[i]}");
                }

                fruits.RemoveAt(0); //Удаление по индексу
                Console.WriteLine("После удаления по индексу 0:");
                for (int i = 0; i < fruits.Count; i++)
                {
                    Console.WriteLine($"[{i}] = {fruits[i]}");
                }

                //Проверка наличия элемента
                bool hasOrange = fruits.Contains("Апельсин");
                Console.WriteLine($"Содержит 'Апельсин'? {hasOrange}");

                //Очистка списка
                fruits.Clear();
                Console.WriteLine($"После Clear, количество элементов: {fruits.Count}");

                //Дополнительные операции
                Console.WriteLine("Дополнительные операции:");

                //Добавим снова фрукты
                fruits.Add("Киви");
                fruits.Add("Манго");
                fruits.Add("Папайя");
                fruits.Add("Гранат");

                Console.WriteLine("Новый список фруктов:");
                for (int i = 0; i < fruits.Count; i++)
                {
                    Console.WriteLine($"[{i}] = {fruits[i]}");
                }

                //Получение элемента по индексу
                Console.WriteLine($"\nПервый фрукт: {fruits[0]}");
                Console.WriteLine($"Последний фрукт: {fruits[fruits.Count - 1]}");

                //Изменение элемента
                fruits[1] = "Мангостин";
                Console.WriteLine("После изменения элемента с индексом 1:");
                for (int i = 0; i < fruits.Count; i++)
                {
                    Console.WriteLine($"[{i}] = {fruits[i]}");
                }

                // Проверка количества элементов
                Console.WriteLine($"Количество фруктов в списке: {fruits.Count}");

                //Поиск элемента с помощью LINQ
                string foundFruit = fruits.Find(f => f.StartsWith("П"));
                Console.WriteLine($"Первый фрукт на букву 'П': {foundFruit}");

                //Сортировка списка
                fruits.Sort();
                Console.WriteLine("После сортировки по алфавиту:");
                for (int i = 0; i < fruits.Count; i++)
                {
                    Console.WriteLine($"[{i}] = {fruits[i]}");
                }

                //Проверка на пустой список
                if (fruits.Count > 0)
                {
                    Console.WriteLine("Список не пустой!");
                }
                else
                {
                    Console.WriteLine("Список пустой!");
                }

                //Использование foreach для вывода
                Console.WriteLine("Вывод с помощью foreach:");
                foreach (string fruit in fruits)
                {
                    Console.WriteLine(fruit);
                }
        }
    }
}
    

    
    

    
