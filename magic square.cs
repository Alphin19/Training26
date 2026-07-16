using System;
class Program
{
    static void Main()
    {
        int[,] arr = new int[,]
        {
            { 8, 1, 6 },
            { 3, 5, 7 },
            { 4, 9, 2 }
        };

        Console.WriteLine(IsMagicSquare(arr));
    }

    static bool IsMagicSquare(int[,] arr)
    {
        if (arr.GetLength(0) != 3 || arr.GetLength(1) != 3)
            return false;

        int magicSum = 0;
        for (int j = 0; j < 3; j++)
            magicSum += arr[0, j];

        for (int i = 1; i < 3; i++)
        {
            int rowSum = 0;
            for (int j = 0; j < 3; j++)
                rowSum += arr[i, j];

            if (rowSum != magicSum)
                return false;
        }

        for (int j = 0; j < 3; j++)
        {
            int colSum = 0;
            for (int i = 0; i < 3; i++)
                colSum += arr[i, j];

            if (colSum != magicSum)
                return false;
        }

        int d1 = arr[0, 0] + arr[1, 1] + arr[2, 2];
        int d2 = arr[0, 2] + arr[1, 1] + arr[2, 0];

        if (d1 == magicSum && d2 == magicSum)
		return "true";
	else 
		return "false";

    }
}

