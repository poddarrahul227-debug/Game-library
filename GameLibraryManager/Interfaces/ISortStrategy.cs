namespace GameLibraryManager.Interfaces;

/// <summary>Strategy contract: each implementation defines one way of ordering items.</summary>
public interface ISortStrategy<T>
{
    string Name { get; }
    int Compare(T x, T y);
    List<T> Sort(IEnumerable<T> items);
}
