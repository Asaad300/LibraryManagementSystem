namespace LibraryManagementSystem.Services;

/// <summary>
/// Manual QuickSort implementation (3-way / Lomuto partition scheme).
///
/// Algorithm overview
/// ──────────────────
/// 1. If the sub-array has fewer than 2 elements, return immediately.
/// 2. Choose the last element as the pivot.
/// 3. Partition: walk an index i from lo to hi-1.
///      • If element[i] ≤ pivot → swap element[i] with element[storeIndex++].
/// 4. Place the pivot at storeIndex.
/// 5. Recurse on [lo .. storeIndex-1] and [storeIndex+1 .. hi].
///
/// Worst-case O(n²) on already-sorted data; average O(n log n).
/// For a production library app this is perfectly adequate.
/// </summary>
public class SortService : ISortService
{
    /// <inheritdoc />
    public void QuickSort<T, TKey>(List<T> list, Func<T, TKey> keySelector, bool ascending = true)
        where TKey : IComparable<TKey>
    {
        if (list == null || list.Count <= 1) return;
        QuickSortInternal(list, keySelector, ascending, 0, list.Count - 1);
    }

    // ── Core recursive implementation ─────────────────────────────────────

    private static void QuickSortInternal<T, TKey>(
        List<T>       list,
        Func<T, TKey> keySelector,
        bool          ascending,
        int           lo,
        int           hi)
        where TKey : IComparable<TKey>
    {
        if (lo >= hi) return;

        int pivotIndex = Partition(list, keySelector, ascending, lo, hi);

        // Recurse on left partition (elements smaller than pivot)
        QuickSortInternal(list, keySelector, ascending, lo, pivotIndex - 1);

        // Recurse on right partition (elements greater than pivot)
        QuickSortInternal(list, keySelector, ascending, pivotIndex + 1, hi);
    }

    /// <summary>
    /// Lomuto partition: uses the last element as pivot, returns its final position.
    /// </summary>
    private static int Partition<T, TKey>(
        List<T>       list,
        Func<T, TKey> keySelector,
        bool          ascending,
        int           lo,
        int           hi)
        where TKey : IComparable<TKey>
    {
        TKey pivotKey  = keySelector(list[hi]);
        int  storeIdx  = lo;   // next position for an element ≤ pivot

        for (int i = lo; i < hi; i++)
        {
            TKey currentKey = keySelector(list[i]);

            // Compare current element to pivot
            int cmp = currentKey.CompareTo(pivotKey);

            // Condition flipped for descending order
            bool shouldSwap = ascending ? cmp <= 0 : cmp >= 0;

            if (shouldSwap)
            {
                Swap(list, i, storeIdx);
                storeIdx++;
            }
        }

        // Place the pivot in its correct position
        Swap(list, hi, storeIdx);
        return storeIdx;
    }

    /// <summary>Swaps two elements in the list.</summary>
    private static void Swap<T>(List<T> list, int a, int b)
    {
        if (a == b) return;
        (list[a], list[b]) = (list[b], list[a]);
    }
}
