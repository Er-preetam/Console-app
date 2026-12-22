namespace TaskTracker.Algorithms;

/// <summary>Hand-written search algorithms.</summary>
public static class SearchAlgorithms
{
    /// <summary>
    /// Linear search: check every item from start to end. Works on any list.
    /// Time: O(n).
    /// </summary>
    public static List<T> LinearSearch<T>(IEnumerable<T> items, Func<T, bool> isMatch)
    {
        var results = new List<T>();
        foreach (T item in items)
        {
            if (isMatch(item))
                results.Add(item);
        }
        return results;
    }

    /// <summary>
    /// Binary search: the list MUST be sorted by key. Look at the middle item,
    /// then throw away the half that cannot contain the key. Time: O(log n).
    /// </summary>
    /// <returns>The index of the item, or -1 if it is not found.</returns>
    public static int BinarySearch<T>(IList<T> sortedItems, int key, Func<T, int> getKey)
    {
        int low = 0;
        int high = sortedItems.Count - 1;

        while (low < high)
        {
            int mid = low + (high - low) / 2;
            int midKey = getKey(sortedItems[mid]);

            if (midKey == key)
                return mid;
            if (midKey < key)
                low = mid + 1;   // key is in the right half
            else
                high = mid - 1;  // key is in the left half
        }

        return -1;
    }
}
