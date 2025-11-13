//средний уровень вариант 19
int[,] matrix = new int[8, 5];
Console.WriteLine("Матрица 8x5:");
Random random = new Random();

for (int i = 0; i < 8; i++)
{
    for (int j = 0; j < 5; j++)
    {
        matrix[i, j] = random.Next(1, 21); 
        Console.Write(matrix[i, j] + "\t");
    }
    Console.WriteLine();
}
int sumSecondColumn = 0;
for (int i = 0; i < 8; i++)
{
    sumSecondColumn += matrix[i, 1];
}
int sumThirdRow = 0;
for (int j = 0; j < 5; j++)
{
    sumThirdRow += matrix[2, j];
}

Console.WriteLine($"\na) Сумма элементов второго столбца: {sumSecondColumn}");
Console.WriteLine($"б) Сумма элементов третьей строки: {sumThirdRow}");
   
