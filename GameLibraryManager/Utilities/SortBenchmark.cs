using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace GameLibraryManager.Utilities;

/// <summary>Times the manual sorts against the built-in sort on real system data.</summary>
public static class SortBenchmark
{
    public static string Compare<T>(IReadOnlyList<T> items, Comparison<T> comparison, int iterations = 1000)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Records sorted: {items.Count}   Iterations: {iterations}");
        sb.AppendLine(Measure("Insertion sort (manual)", () => SortAlgorithms.InsertionSort(items, comparison), iterations));
        sb.AppendLine(Measure("Bubble sort (manual)", () => SortAlgorithms.BubbleSort(items, comparison), iterations));
        sb.Append(Measure("Built-in OrderBy", () => SortAlgorithms.BuiltInSort(items, comparison), iterations));
        return sb.ToString();
    }

    private static string Measure<T>(string label, Func<List<T>> sortAction, int iterations)
    {
        sortAction(); // warm-up so JIT time is not measured

        var stopwatch = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            sortAction();
        }

        stopwatch.Stop();
        double averageMs = stopwatch.Elapsed.TotalMilliseconds / iterations;
        return $"  {label,-26}: {averageMs.ToString("F5", CultureInfo.InvariantCulture)} ms per sort";
    }
}
