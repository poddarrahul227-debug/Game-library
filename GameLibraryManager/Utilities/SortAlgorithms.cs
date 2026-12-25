namespace GameLibraryManager.Utilities;

/// <summary>Manually implemented sorting algorithms plus a built-in sort for comparison.</summary>
public static class SortAlgorithms
{
    /// <summary>Insertion sort (stable). Returns a new sorted list; the source is untouched.</summary>
    public static List<T> InsertionSort<T>(IEnumerable<T> source, Comparison<T> comparison)
    {
        var list = new List<T>(source);

        for (int i = 1; i < list.Count; i++)
        {
            T key = list[i];
            int j = i - 1;

            while (j >= 0 && comparison(list[j], key) > 0)
            {
                list[j + 1] = list[j];
                j--;
            }

            list[j + 1] = key;
        }

        return list;
    }

    /// <summary>Bubble sort with early exit. Returns a new sorted list.</summary>
    public static List<T> BubbleSort<T>(IEnumerable<T> source, Comparison<T> comparison)
    {
        var list = new List<T>(source);

        for (int pass = 0; pass < list.Count - 1; pass++)
        {
            bool swapped = false;

            for (int i = 0; i < list.Count - 1 - pass; i++)
            {
                if (comparison(list[i], list[i + 1]) > 0)
                {
                    (list[i], list[i + 1]) = (list[i + 1], list[i]);
                    swapped = true;
                }
            }

            if (!swapped)
            {
                break;
            }
        }

        return list;
    }

    /// <summary>The .NET built-in sort (stable LINQ OrderBy) used as a comparison baseline.</summary>
    public static List<T> BuiltInSort<T>(IEnumerable<T> source, Comparison<T> comparison)
    {
        return source.OrderBy(item => item, Comparer<T>.Create(comparison)).ToList();
    }
}
