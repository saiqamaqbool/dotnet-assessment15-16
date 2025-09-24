using System;
using System.Linq;

public class MyArray
{

    public void MethodArray()
    {
        int[,] Num = new int[3, 3] {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
        };

        int Sum = 0;
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {

                Sum += Num[row, col];

            }

        }
        Console.WriteLine("sum of 3 by 3 matrix =" + Sum);
    }
    public void RowwiseSum()
    {
        int[,] matrix = {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
        };

       for (int row = 0; row < matrix.GetLength(0); row++)
        {
            int sum = 0;
            for (int col = 0; col < matrix.GetLength(1); col++)
            {
                sum += matrix[row, col];
            }
            Console.WriteLine($"Sum of row {row} = {sum}");
        }
    }
    public void ColumnwiseSum()
    {
        int[,] matrix = { 
            { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 }
        
        };    

        for (int col = 0; col< matrix.GetLength(1); col++)
        {
            int sum = 0;
            for (int row = 0;row< matrix.GetLength(0); row++)
            {
                sum += matrix[row, col];
            }
            Console.WriteLine($"Sum of column {col} = {sum}");
        }
    }

    public static void Main(string[] args)
    {   
        MyArray arrobj = new MyArray();
        arrobj.RowwiseSum();
        arrobj.MethodArray();
        arrobj.ColumnwiseSum();


        int[] numbers = new int[10]{ 1, 2, 3, 4, 5, 6, 7, 8, 9, 10};
        Console.WriteLine(numbers.Max());
        Console.WriteLine(numbers.Sum());
        Console.WriteLine(numbers.Average());



    }
}