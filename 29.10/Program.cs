using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _29._10
{
    class Program
    {
        // Процедура проверки строки
        static bool CheckRow(int[] row)
        {
            int sum = 0;
            for (int i = 0; i < row.Length; i++)
                if ((i % 2 != 0)) // элементы на нечетных позициях
                    sum += row[i];

            return sum > 0;
        }
        static void Main()
        {
            Console.WriteLine("Программа подсчета строк с положительной суммой элементов на нечетных позициях.");
            int[,] array1 = new int[,]
            {
            {1, 2, 3},
            {-1, -2, -3},
            {5, 8, 7}
            };
            int[,] array2 = new int[,]
            {
            {4, -3, 2},
            {1, 2, 3},
            {0, 0, 0}
            };

            int countArray1 = 0;
            int countArray2 = 0;
            for (int i = 0; i < array1.GetLength(0); i++)
            {
                int[] currentRow = new int[array1.GetLength(1)];

                for (int j = 0; j < array1.GetLength(1); j++)
                    currentRow[j] = array1[i, j];

                if (CheckRow(currentRow))
                    countArray1++;
            }
            for (int i = 0; i < array2.GetLength(0); i++)
            {
                int[] currentRow = new int[array2.GetLength(1)];

                for (int j = 0; j < array2.GetLength(1); j++)
                    currentRow[j] = array2[i, j]; 

                if (CheckRow(currentRow))
                    countArray2++;
            }
            Console.WriteLine($"Количество строк первого массива с положительной суммой элементов на нечетных позициях: {countArray1}");
            Console.WriteLine($"Количество строк второго массива с положительной суммой элементов на нечетных позициях: {countArray2}");

            if (countArray1 + countArray2 == 0)
                Console.WriteLine("Нет строк с положительными суммами в обоих массивах.");
        }
    }
}
    
