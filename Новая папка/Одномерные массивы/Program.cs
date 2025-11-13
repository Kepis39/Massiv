//Средний уровень Вариант 1
int[] array = new int[14];
Console.WriteLine("Введите 14 целых чисел");
for (int i = 0; i < 14; i++)
{
    Console.WriteLine($"Элемент{i + 1}: ");
    array[i] = Convert.ToInt32(Console.ReadLine());
}
int evenCount = 0;
for (int i = 0; i < 14; i++)
{
    if (array[i] % 2 == 0)
    {
        evenCount++;
    }
}
Console.WriteLine($"Количество четных элементов в массиве: {evenCount}");