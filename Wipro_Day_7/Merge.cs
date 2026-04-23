using System;

public class BankingSort
{
    // Step 1: The Merge Logic
    static void Merge(int[] arr, int left, int mid, int right)
    {
        int n1 = mid - left + 1;
        int n2 = right - mid;
        int[] L = new int[n1];
        int[] R = new int[n2];

        for (int i = 0; i < n1; ++i) L[i] = arr[left + i];
        for (int j = 0; j < n2; ++j) R[j] = arr[mid + 1 + j];

        int k = left, i_idx = 0, j_idx = 0;
        while (i_idx < n1 && j_idx < n2)
        {
            if (L[i_idx] <= R[j_idx]) arr[k++] = L[i_idx++];
            else arr[k++] = R[j_idx++];
        }
        while (i_idx < n1) arr[k++] = L[i_idx++];
        while (j_idx < n2) arr[k++] = R[j_idx++];
    }

    // Step 2: Recursive Sort
    public static void Sort(int[] arr, int left, int right)
    {
        if (left < right)
        {
            int mid = left + (right - left) / 2;
            Sort(arr, left, mid);
            Sort(arr, mid + 1, right);
            Merge(arr, left, mid, right);
        }
    }

    public static void Main()
    {
        int[] transactions = { 500, 100, 1200, 50, 300 };
        Console.WriteLine("Sorting Banking Transactions...");
        Sort(transactions, 0, transactions.Length - 1);
        Console.WriteLine("Sorted: " + string.Join(", ", transactions));
    }
}