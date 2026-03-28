using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Elia.Sephirot.Filings.Xbrl.Extensions;

/// Extension methods for collections.
public static class CollectionsExtensions
{
	/// Determines whether the collection is null or contains no elements.
	public static bool IsNullOrEmpty<T>([NotNullWhen(false)] this ICollection<T>? collection)
	{
		return collection == null || collection.Count == 0;
	}

	/// Determines whether the enumerable is null or contains no elements.
	public static bool IsNullOrEmpty<T>([NotNullWhen(false)] this IEnumerable<T>? enumerable)
	{
		return enumerable == null || !enumerable.Any();
	}

	/// Determines whether any element of the IEnumerable satisfies a condition.
	public static bool Any(this IEnumerable source, Func<object, bool> predicate)
	{
		foreach (object element in source)
		{
			if (predicate(element))
			{
				return true;
			}
		}

		return false;
	}

	/// Performs the specified action on each element of the IEnumerable.
	public static void ForEach<T>(this IEnumerable<T> collection, Action<T> action)
	{
		foreach (var item in collection)
			action(item);
	}

	/// Enumerates pairs of items from two collections. If the second collection is null, pairs will contain items from the first collection and nulls.
	public static IEnumerable<Tuple<object?, object?>> EnumeratePairsFromLists(this IEnumerable collection1, IEnumerable? collection2 = null)
	{
		if (collection2 == null)
		{
			foreach (var item in collection1)
				yield return new(item, default);
			yield break;
		}

		IEnumerator enumerator1 = collection1.GetEnumerator();
		IEnumerator enumerator2 = collection2!.GetEnumerator();

		while (true)
		{
			bool moved1 = enumerator1.MoveNext();
			bool moved2 = enumerator2.MoveNext();
			if (!moved1 && !moved2)
				break;

			yield return new(moved1 ? enumerator1.Current : null, moved2 ? enumerator2.Current : null);
		}
	}

	/// Enumerates pairs of items from two collections. If the second collection is null, pairs will contain items from the first collection and default values.
	public static IEnumerable<Tuple<T1?, T2?>> EnumeratePairsFromLists<T1, T2>(this IEnumerable<T1> collection1, IEnumerable<T2>? collection2 = null)
	{
		if (collection2 == null)
		{
			foreach (var item in collection1)
				yield return new(item, default);
			yield break;
		}

		IEnumerator<T1> enumerator1 = collection1.GetEnumerator();
		IEnumerator<T2> enumerator2 = collection2!.GetEnumerator();

		while (true)
		{
			bool moved1 = enumerator1.MoveNext();
			bool moved2 = enumerator2.MoveNext();
			if (!moved1 && !moved2)
				break;

			yield return new(moved1 ? enumerator1.Current : default, moved2 ? enumerator2.Current : default);
		}
	}

	/// Determines whether two IList instances contain the same elements in the same order.
	public static bool SequenceEqual(this IList first, IList second)
	{
		Type listType = typeof(IList<object>);
		MethodInfo sequenceEqualMethod = typeof(Enumerable)
			.GetMethods(BindingFlags.Static | BindingFlags.Public)
			.First(m => m.Name == "SequenceEqual" && m.GetParameters().Length == 2)
			.MakeGenericMethod(listType.GetGenericArguments()[0]);

		bool result = (bool)sequenceEqualMethod.Invoke(null, new object[] { first, second })!;
		return result;
	}

	/// Enumerates a range of items from an IReadOnlyList.
	public static IEnumerable<T> EnumerateRange<T>(this IReadOnlyList<T> list, int startIndex, int count)
	{
		int listCount = list.Count;
		int endIndex = startIndex + count;

		if (endIndex > listCount) endIndex = listCount;
		if (startIndex < 0) startIndex = 0;

		for (int index = startIndex; index < endIndex; index++)
		{
			yield return list[index];
		}
	}

	/// <summary>
	/// Shuffles the order of the list using the Fisher-Yates shuffle algorithm.
	/// A custom random can be provided
	/// </summary>
	public static void Shuffle<T>(this List<T> list, Random? random = null)
	{
		random ??= Random.Shared;

		int n = list.Count;
		while (n > 1)
		{
			n--;
			int k = random.Next(n + 1);
			(list[n], list[k]) = (list[k], list[n]);
		}
	}

	/// <summary>
	/// Materializes a sequence into a List(T) but returns null if the sequence is empty.
	/// Unlike ToList(), this avoids allocating when there are no items.
	/// Includes a fast path for collections with a known Count.
	/// </summary>
	public static List<T>? ToListIfNotEmpty<T>(this IEnumerable<T> source)
	{
		ArgumentNullException.ThrowIfNull(source);

		// fast path for ICollection<T>
		if (source is ICollection<T> collection)
		{
			if (collection.Count == 0) return null;

			return new List<T>(source);
		}

		// fast path for IReadOnlyCollection<T>
		else if (source is IReadOnlyCollection<T> roCollection)
		{
			// not supported in the List<T> constructor directly for fast copy, but we save the enumeration for empty collections
			if (roCollection.Count == 0) return null;
			return new List<T>(source);
		}

		// fallback: manual enumeration without extra allocation if empty
		using var enumerator = source.GetEnumerator();
		if (!enumerator.MoveNext()) return null;

		var list = new List<T> { enumerator.Current };

		while (enumerator.MoveNext())
		{
			list.Add(enumerator.Current);
		}

		return list;
	}

	/// Ensures that the collection is a List<T> instance. If the collection is not a List, it will be converted to a new one.
	public static List<T> AsList<T>(this IEnumerable<T> collection)
	{
		if (collection is List<T> list) return list;
		return collection.ToList();
	}

	/// <summary>
	/// Converts an IAsyncEnumerable<T> to a List<T> asynchronously.
	/// </summary>
	/// <typeparam name="T"></typeparam>
	/// <param name="source"></param>
	/// <returns></returns>
	public static async Task<List<T>> ToListAsync<T>(this IAsyncEnumerable<T> source)
	{
		var list = new List<T>();
		await foreach (var item in source)
		{
			list.Add(item);
		}
		return list;
	}

	/// <summary>
	/// Determines if the elements in a collection are sorted according to a specified property and predicate.
	/// </summary>
	/// <typeparam name="T">The type of elements in the collection.</typeparam>
	/// <typeparam name="TKey">The type of the property to evaluate.</typeparam>
	/// <param name="source">The collection to check for monotonic order.</param>
	/// <param name="keySelector">A function to select the property to evaluate for sorting.</param>
	/// <param name="ascending">True to check for ascending order; false for descending order.</param>
	/// <param name="allowDuplicates">True to allow equal adjacent elements; otherwise, false.</param>
	/// <returns>True if the collection is sorted as specified; otherwise, false.</returns>
	public static bool IsSequenceSortedBy<T, TKey>(
		this IEnumerable<T> source,
		Func<T, TKey> keySelector,
		bool ascending = true,
		bool allowDuplicates = false)
		where TKey : IComparable<TKey>
	{
		using var enumerator = source.GetEnumerator();
		if (!enumerator.MoveNext()) return true;

		var previous = keySelector(enumerator.Current);

		while (enumerator.MoveNext())
		{
			var current = keySelector(enumerator.Current);
			int comparison = previous.CompareTo(current);

			if ((ascending && comparison > 0) ||
				(!ascending && comparison < 0) ||
				(!allowDuplicates && comparison == 0))
			{
				return false;
			}

			previous = current;
		}

		return true;
	}

	/// <summary>
	/// Determines if the elements in a collection have unique values for a specified property.
	/// </summary>
	/// <typeparam name="T">The type of elements in the collection.</typeparam>
	/// <typeparam name="TKey">The type of the property to evaluate for uniqueness.</typeparam>
	/// <param name="source">The collection to check for unique values.</param>
	/// <param name="keySelector">A function to select the property to evaluate for uniqueness.</param>
	/// <returns>True if all selected property values are unique; otherwise, false.</returns>
	public static bool HasUniqueValuesBy<T, TKey>(this IEnumerable<T> source, Func<T, TKey> keySelector)
	{
		var seenKeys = new HashSet<TKey>();
		foreach (var element in source)
		{
			var key = keySelector(element);
			if (!seenKeys.Add(key)) // Returns false if the key already exists in the set
			{
				return false;
			}
		}
		return true;
	}
}
