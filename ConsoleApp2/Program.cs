using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[5];
            // Добавление элементов (в массиве мы указываем значения по индексам)
            numbers[0] = 10;
            numbers[1] = 20;
            numbers[2] = 30;
            numbers[3] = 40;
            numbers[4] = 50;
            // Вывод элементов
            Console.WriteLine("Элементы списка:");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write(numbers[i] + " ");
            }
            Console.WriteLine();
            // Доступ по индексу
            Console.WriteLine($"Первый элемент: {numbers[0]}");
            Console.WriteLine($"Третий элемент: {numbers[2]}");
            // Количество элементов
            Console.WriteLine($"Количество элементов: {numbers.Length}");



            //Массив имеет фиксированный размер (new int[5]), который нельзя изменить после создания
            //Для получения количества элементов используется свойство Length вместо Count
            //Для перебора элементов используется цикл for с индексом или foreach           
            //В массиве нельзя динамически добавлять элементы - нужно заранее знать размер
        }
    }
}
