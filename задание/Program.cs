using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        int[] array = new int[10];

        for (int i = 0; i < 5; i++)
        {
            array[i] = i + 1;
        }

        Console.WriteLine("В одну строку: " + string.Join(" ", array));
        Console.WriteLine("Построчно:");
        foreach (int num in array)
        {
            Console.WriteLine(num);
        }

        int min = array[0];
        for (int i = 1; i < array.Length; i++)
        {
            if (array[i] < min) min = array[i];
        }
        Console.WriteLine($"Минимальный элемент: {min}");

        int max = array[0];
        for (int i = 1; i < array.Length; i++)
        {
            if (array[i] > max) max = array[i];
        }
        Console.WriteLine($"Максимальный элемент: {max}");

        int sum = 0;
        foreach (int num in array)
        {
            sum += num;
        }
        Console.WriteLine($"Сумма элементов: {sum}");

        double average = (double)sum / array.Length;
        Console.WriteLine($"Среднее арифметическое: {average}");

        int positiveCount = 0;
        foreach (int num in array)
        {
            if (num > 0) positiveCount++;
        }
        Console.WriteLine($"Количество положительных: {positiveCount}");

        int negativeCount = 0;
        foreach (int num in array)
        {
            if (num < 0) negativeCount++;
        }
        Console.WriteLine($"Количество отрицательных: {negativeCount}");

        int target = 3;
        bool found = false;
        foreach (int num in array)
        {
            if (num == target)
            {
                found = true;
                break;
            }
        }
        Console.WriteLine($"Число {target} найдено: {found}");

        int[] reversed = new int[array.Length];
        for (int i = 0; i < array.Length; i++)
        {
            reversed[i] = array[array.Length - 1 - i];
        }
        Console.WriteLine("Развернутый массив: " + string.Join(" ", reversed));

        int[] copy = new int[array.Length];
        Array.Copy(array, copy, array.Length);
        Console.WriteLine("Копия массива: " + string.Join(" ", copy));

        int[] sortedAsc = new int[array.Length];
        Array.Copy(array, sortedAsc, array.Length);
        Array.Sort(sortedAsc);
        Console.WriteLine("Сортировка по возрастанию: " + string.Join(" ", sortedAsc));

        int[] sortedDesc = new int[array.Length];
        Array.Copy(array, sortedDesc, array.Length);
        Array.Sort(sortedDesc);
        Array.Reverse(sortedDesc);
        Console.WriteLine("Сортировка по убыванию: " + string.Join(" ", sortedDesc));

        int[] uniqueSorted = array.Distinct().OrderByDescending(x => x).ToArray();
        int secondMax = uniqueSorted.Length > 1 ? uniqueSorted[1] : uniqueSorted[0];
        Console.WriteLine($"Второй максимум: {secondMax}");

        int[] withoutZeros = array.Where(x => x != 0).ToArray();
        Console.WriteLine("Без нулей: " + string.Join(" ", withoutZeros));
        int[] shiftedRight = new int[array.Length];
for (int i = 0; i < array.Length; i++)
{
    shiftedRight[(i + 1) % array.Length] = array[i];
}
Console.WriteLine("Сдвиг вправо: " + string.Join(" ", shiftedRight));

int[] shiftedLeft = new int[array.Length];
for (int i = 0; i < array.Length; i++)
{
    shiftedLeft[i] = array[(i + 1) % array.Length];
}
Console.WriteLine("Сдвиг влево: " + string.Join(" ", shiftedLeft));

int[] array2 = { 6, 7, 8 };
int[] concatenated = array.Concat(array2).ToArray();
Console.WriteLine("Объединенный массив: " + string.Join(" ", concatenated));

int[] intersection = array.Intersect(array2).ToArray();
Console.WriteLine("Пересечение: " + string.Join(" ", intersection));

int[] unique = array.Distinct().ToArray();
Console.WriteLine("Уникальные элементы: " + string.Join(" ", unique));

var frequency = array.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());
Console.WriteLine("Частоты элементов:");
foreach (var item in frequency)
{
    Console.WriteLine($"{item.Key}: {item.Value}");
}

int[] even = array.Where(x => x % 2 == 0).ToArray();
Console.WriteLine("Четные элементы: " + string.Join(" ", even));

int[] arrayA = { 1, 2, 3 };
int[] arrayB = { 4, 5, 6 };
int[] sumArray = new int[Math.Min(arrayA.Length, arrayB.Length)];
for (int i = 0; i < sumArray.Length; i++)
{
    sumArray[i] = arrayA[i] + arrayB[i];
}
Console.WriteLine("Сумма массивов: " + string.Join(" ", sumArray));

int[] bubbleArray = new int[array.Length];
Array.Copy(array, bubbleArray, array.Length);
for (int i = 0; i < bubbleArray.Length - 1; i++)
{
    for (int j = 0; j < bubbleArray.Length - i - 1; j++)
    {
        if (bubbleArray[j] > bubbleArray[j + 1])
        {
            int temp = bubbleArray[j];
            bubbleArray[j] = bubbleArray[j + 1];
            bubbleArray[j + 1] = temp;
        }
    }
}
Console.WriteLine("Сортировка пузырьком: " + string.Join(" ", bubbleArray));
    }
}