namespace GameLibraryManager.Utilities;

/// <summary>Manually implemented searching algorithms.</summary>
public static class SearchAlgorithms
{
    /// <summary>Linear search: returns the index of the first match, or -1.</summary>
    public static int LinearSearch<T>(IReadOnlyList<T> items, Predicate<T> match)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (match(items[i]))
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>Linear search that collects every match.</summary>
    public static List<T> LinearSearchAll<T>(IReadOnlyList<T> items, Predicate<T> match)
    {
        var results = new List<T>();
        for (int i = 0; i < items.Count; i++)
        {
            if (match(items[i]))
            {
                results.Add(items[i]);
            }
        }

        return results;
    }

    /// <summary>
    /// Binary search on a list that is already sorted ascending by the selected key.
    /// Returns the index of the item or -1 if it does not exist.
    /// </summary>
    public static int BinarySearch<T, TKey>(IReadOnlyList<T> sortedItems, TKey key, Func<T, TKey> keySelector)
        where TKey : IComparable<TKey>
    {
        int low = 0;
        int high = sortedItems.Count - 1;

        while (low <= high)
        {
            int mid = low + (high - low) / 2;
            int comparison = keySelector(sortedItems[mid]).CompareTo(key);

            if (comparison == 0)
            {
                return mid;
            }

            if (comparison < 0)
            {
                low = mid + 1;
            }
            else
            {
                high = mid - 1;
            }
        }

        return -1;
    }
}
