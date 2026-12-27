using GameLibraryManager.Interfaces;
using GameLibraryManager.Utilities;

namespace GameLibraryManager.Strategies;

/// <summary>
/// Base strategy: sorts with the manually written insertion sort.
/// Subclasses only decide how two items are compared.
/// </summary>
public abstract class ManualSortStrategy<T> : ISortStrategy<T>
{
    public abstract string Name { get; }

    public abstract int Compare(T x, T y);

    public List<T> Sort(IEnumerable<T> items) => SortAlgorithms.InsertionSort(items, Compare);
}
