namespace TaskTracker.Algorithms;

/// <summary>Hand-written sorting algorithm, used to compare with the built-in List.Sort.</summary>
public static class SortAlgorithms
{
    /// <summary>
    /// Insertion sort. Works like sorting playing cards in your hand:
    /// take the next item and slide it left until it is in the right place.
    /// Time: O(n^2) worst case, O(n) if already sorted. Stable (equal items keep their order).
    /// </summary>
    public static void InsertionSort<T>(IList<T> items, Comparison<T> compare)
    {
        for (int i = 1; i < items.Count; i++)
        {
            T current = items[i];
            int j = i - 1;

            // Shift bigger items one place to the right.
            while (j > 0 && compare(items[j], current) > 0)
            {
                items[j + 1] = items[j];
                j--;
            }

            items[j + 1] = current;
        }
    }
}
