using System;

public class EcommerceSort
{
    // Step 1: Partitioning logic
    static int Partition(int[] arr, int low, int high)
    {
        int pivot = arr[high];
        int i = (low - 1);
        for (int j = low; j < high; j++)
        {
            if (arr[j] < pivot)
            {
                i++;
                int temp = arr[i];
                arr[i] = arr[j];
                arr[j] = temp;
            }
        }
        int temp1 = arr[i + 1];
        arr[i + 1] = arr[high];
        arr[high] = temp1;
        return i + 1;
    }

    // Step 2: Recursive Quick Sort
    public static void QuickSort(int[] arr, int low, int high)
    {
        if (low < high)
        {
            int pi = Partition(arr, low, high);
            QuickSort(arr, low, pi - 1);
            QuickSort(arr, pi + 1, high);
        }
    }

    public static void Main()
    {
        int[] prices = { 99, 1500, 45, 299, 850 };
        Console.WriteLine("Sorting Product Prices...");
        QuickSort(prices, 0, prices.Length - 1);
        Console.WriteLine("Sorted: " + string.Join(", ", prices));
    }
}