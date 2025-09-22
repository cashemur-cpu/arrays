using System;

namespace arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
              Random rnd = new Random();
            #region task1_2
            Console.WriteLine("Enter a random value's boundary");
            if (int.TryParse(Console.ReadLine(), out int boundary))
            {
                int sum = 0;
                int[] array = new int[10];
                for (int i = 0; i < 10; i++)
                {
                    array[i] = rnd.Next(-boundary, boundary);
                    sum += array[i];
                    if (i % 2 == 0)
                    {
                        Console.WriteLine(array[i]); // output elements with double indexes
                    }
                    if (sum > 0)
                    {
                        Console.WriteLine("Sum array's elements is positive");
                    }
                    else if (sum == 0)
                    {
                        Console.WriteLine("Sum array's elements is Zero");

                    }
                    else
                    {
                        Console.WriteLine("Sum array's elements is negative");

                    }
                }

            }
            #endregion

            #region task3
            int[,] array2 = new int[9,9];
            for (int i = 0; i < array2.GetLength(0); i++)
            {
                for (int j = 0; j < array2.GetLength(1); j++)
                {
                    array2[i,j] = (i+1) * (j+1);//seems i need some advice to write that more elegant
                    Console.Write($" {i+1} * {j+1} = "+array2[i,j]);
                }
                Console.WriteLine();
            }
            #endregion

            #region task4
            int[,] array3 = new int[5, 5];

            int min = array3[0, 0];
            int max = array3[0, 0];
            int minRow = 0, minCol = 0;
            int maxRow = 0, maxCol = 0;

            for (int i = 0; i < array3.GetLength(0); i++)
            {
                for (int j = 0; j < array3.GetLength(1); j++)
                {
                    array3[i, j] = rnd.Next(-100, 100);

                    if (array3[i, j] < min)
                    {
                        min = array3[i, j];
                        minRow = i;
                        minCol = j;
                    }
                    else if (array3[i, j] > max)
                    {
                        max = array3[i, j];
                        maxRow = i;
                        maxCol = j;
                    }
                }
            }

            Console.WriteLine($"Min element of array is {min}, located at array[{minRow},{minCol}]");
            Console.WriteLine($"Max element of array is {max}, located at array[{maxRow},{maxCol}]");
            #endregion

            #region task5
            Console.WriteLine("Input a weekday");
            if (int.TryParse(Console.ReadLine(), out int input)) {
                int dayIndex = input % 7;
                Console.WriteLine("Next is " + (WeekDays)dayIndex);
            }
            #endregion
        }
    }
}
