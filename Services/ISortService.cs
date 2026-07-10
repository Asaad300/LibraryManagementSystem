namespace LibraryManagementSystem.Services;

/// <summary>
/// Provides manual QuickSort for any list, sorted by a user-supplied key selector.
/// No built-in LINQ OrderBy / Array.Sort is used inside the algorithm itself.
/// </summary>
public interface ISortService
{
    /// <summary>
    /// Sorts <paramref name="list"/> in-place using QuickSort.
    /// </summary>
    /// <typeparam name="T">Element type.</typeparam>
    /// <typeparam name="TKey">Comparable sort-key type.</typeparam>
    /// <param name="list">List to sort (modified in-place).</param>
    /// <param name="keySelector">Function that extracts the sort key from an element.</param>
    /// <param name="ascending">True = ascending, False = descending.</param>
    void QuickSort<T, TKey>(List<T> list, Func<T, TKey> keySelector, bool ascending = true)
        where TKey : IComparable<TKey>;
}
