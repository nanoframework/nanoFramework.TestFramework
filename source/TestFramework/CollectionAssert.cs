// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.


using System;
using System.Collections;
using TestFrameworkShared;

namespace nanoFramework.TestFramework
{
    /// <summary>
    /// A collection of helper classes to test various conditions associated
    /// with collections within unit tests. If the condition being tested is not
    /// met, an exception is thrown.
    /// </summary>
    public sealed class CollectionAssert
    {
        private const string CollectionEqualReason = "{0}({1})";
        private const string NumberOfElementsDiff = "Different number of elements.";
        private const string ElementsAtIndexDontMatch = "Element at index {0} do not match. Expected:<{1}>. Actual:<{2}>.";
        private const string BothCollectionsSameReference = "Both collection references point to the same collection object. {0}";
        private const string BothCollectionsSameElements = "Both collection contain same elements.";

        #region collection

        /// <summary>
        /// Tests whether the specified collections are equal and throws an exception if the two collections are not equal. Equality is defined as having the same elements in the same order and quantity. Different references to the same value are considered equal.
        /// </summary>
        /// <param name="expected">The first collection to compare. This is the collection the tests expects.</param>
        /// <param name="actual"> The second collection to compare. This is the collection produced by the code under test.</param>
        /// <param name="message">The message to include in the exception when <paramref name="actual"/> is not equal to <paramref name="expected"/>. The message is shown in test results.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="expected"/> is not equal to <paramref name="actual"/>.</exception>
        public static void AreEqual(
            ICollection expected,
            ICollection actual,
            string message = "")
        {
            string reason = string.Empty;

            if (!AreCollectionsEqual(expected,
                                    actual,
                                    ref reason))
            {
                Assert.HandleFail(
                    "CollectionAssert.AreEqual",
                    string.Format(CollectionEqualReason, new object[2]
                    {
                        message,
                        reason
                    }));
            }
        }

        /// <summary>
        /// Tests whether the specified collections are unequal and throws an exception if the two collections are equal. Equality is defined as having the same elements in the same order and quantity. Different references to the same value are considered equal.
        /// </summary>
        /// <param name="notExpected">The first collection to compare. This is the collection the tests expects not to match <paramref name="actual"/>.</param>
        /// <param name="actual"> The second collection to compare. This is the collection produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when actual is equal to <paramref name="notExpected"/>. The message is shown in test results.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="notExpected"/> is equal to <paramref name="actual"/>.</exception>
        public static void AreNotEqual(
            ICollection notExpected,
            ICollection actual,
            string message = "")
        {
            string reason = string.Empty;

            if (AreCollectionsEqual(notExpected,
                                     actual,
                                     ref reason))
            {
                Assert.HandleFail(
                    "CollectionAssert.AreNotEqual",
                    string.Format(CollectionEqualReason, new object[2]
                    {
                        message,
                        reason
                    }));
            }
        }

        /// <summary>
        /// Tests whether two collections contain the same elements, in any order, with the same number of occurrences.
        /// </summary>
        /// <param name="expected">The first collection to compare. This is the collection the test expects.</param>
        /// <param name="actual">The second collection to compare. This is the collection produced by the code under test.</param>
        /// <param name="message">The message to include in the exception when the collections are not equivalent.</param>
        /// <exception cref="AssertFailedException">Thrown if a collection is null or the collections are not equivalent.</exception>
        public static void AreEquivalent(ICollection expected, ICollection actual, string message = "")
        {
            Assert.EnsureParameterIsNotNull(expected, "CollectionAssert.AreEquivalent", message);
            Assert.EnsureParameterIsNotNull(actual, "CollectionAssert.AreEquivalent", message);

            string reason;

            if (!AreEquivalentCollections(expected, actual, out reason))
            {
                Assert.HandleFail("CollectionAssert.AreEquivalent", $"{reason} {Assert.ReplaceNulls(message)}");
            }
        }

        /// <summary>
        /// Tests whether two collections do not contain the same elements with the same number of occurrences.
        /// </summary>
        /// <param name="notExpected">The first collection to compare. This is the collection the test expects not to be equivalent to <paramref name="actual"/>.</param>
        /// <param name="actual">The second collection to compare. This is the collection produced by the code under test.</param>
        /// <param name="message">The message to include in the exception when the collections are equivalent.</param>
        /// <exception cref="AssertFailedException">Thrown if a collection is null or the collections are equivalent.</exception>
        public static void AreNotEquivalent(ICollection notExpected, ICollection actual, string message = "")
        {
            Assert.EnsureParameterIsNotNull(notExpected, "CollectionAssert.AreNotEquivalent", message);
            Assert.EnsureParameterIsNotNull(actual, "CollectionAssert.AreNotEquivalent", message);

            string reason;

            if (AreEquivalentCollections(notExpected, actual, out reason))
            {
                Assert.HandleFail("CollectionAssert.AreNotEquivalent", $"Both collections contain the same elements. {Assert.ReplaceNulls(message)}");
            }
        }

        /// <summary>
        /// Tests whether a collection contains the specified element.
        /// </summary>
        /// <param name="collection">The collection to search.</param>
        /// <param name="element">The element expected to be found.</param>
        /// <param name="message">The message to include in the exception when the element is not found.</param>
        /// <exception cref="AssertFailedException">Thrown if the collection is null or does not contain the element.</exception>
        public static void Contains(ICollection collection, object element, string message = "")
        {
            Assert.EnsureParameterIsNotNull(collection, "CollectionAssert.Contains", message);

            if (IndexOf(collection, element) < 0)
            {
                Assert.HandleFail("CollectionAssert.Contains", $"Element <{Assert.ReplaceNulls(element)}> not found in the collection. {Assert.ReplaceNulls(message)}");
            }
        }

        /// <summary>
        /// Tests whether a collection does not contain the specified element.
        /// </summary>
        /// <param name="collection">The collection to search.</param>
        /// <param name="element">The element expected not to be found.</param>
        /// <param name="message">The message to include in the exception when the element is found.</param>
        /// <exception cref="AssertFailedException">Thrown if the collection is null or contains the element.</exception>
        public static void DoesNotContain(ICollection collection, object element, string message = "")
        {
            Assert.EnsureParameterIsNotNull(collection, "CollectionAssert.DoesNotContain", message);

            if (IndexOf(collection, element) >= 0)
            {
                Assert.HandleFail("CollectionAssert.DoesNotContain", $"Element <{Assert.ReplaceNulls(element)}> found in the collection. {Assert.ReplaceNulls(message)}");
            }
        }

        /// <summary>
        /// Tests whether all the elements of a collection are not null.
        /// </summary>
        /// <param name="collection">The collection to search for null elements.</param>
        /// <param name="message">The message to include in the exception when a null element is found.</param>
        /// <exception cref="AssertFailedException">Thrown if the collection is null or contains a null element.</exception>
        public static void AllItemsAreNotNull(ICollection collection, string message = "")
        {
            Assert.EnsureParameterIsNotNull(collection, "CollectionAssert.AllItemsAreNotNull", message);

            int index = 0;

            foreach (object item in collection)
            {
                if (item is null)
                {
                    Assert.HandleFail("CollectionAssert.AllItemsAreNotNull", $"Null element found at index {index}. {Assert.ReplaceNulls(message)}");
                }

                index++;
            }
        }

        /// <summary>
        /// Tests whether all the elements of a collection are unique.
        /// </summary>
        /// <param name="collection">The collection to search for duplicates.</param>
        /// <param name="message">The message to include in the exception when a duplicate is found.</param>
        /// <exception cref="AssertFailedException">Thrown if the collection is null or contains a duplicate element.</exception>
        public static void AllItemsAreUnique(ICollection collection, string message = "")
        {
            Assert.EnsureParameterIsNotNull(collection, "CollectionAssert.AllItemsAreUnique", message);

            object[] items = ToArray(collection);

            for (int i = 0; i < items.Length; i++)
            {
                for (int j = i + 1; j < items.Length; j++)
                {
                    if (object.Equals(items[i], items[j]))
                    {
                        Assert.HandleFail("CollectionAssert.AllItemsAreUnique", $"Duplicate element <{Assert.ReplaceNulls(items[i])}> found at indexes {i} and {j}. {Assert.ReplaceNulls(message)}");
                    }
                }
            }
        }

        /// <summary>
        /// Tests whether all the elements of a collection are instances of the expected type.
        /// </summary>
        /// <param name="collection">The collection to test.</param>
        /// <param name="expectedType">The expected type of every element.</param>
        /// <param name="message">The message to include in the exception when an element is not of the expected type.</param>
        /// <exception cref="AssertFailedException">Thrown if the collection or the type is null, or an element is not an instance of the type.</exception>
        public static void AllItemsAreInstancesOfType(ICollection collection, Type expectedType, string message = "")
        {
            Assert.EnsureParameterIsNotNull(collection, "CollectionAssert.AllItemsAreInstancesOfType", message);
            Assert.EnsureParameterIsNotNull(expectedType, "CollectionAssert.AllItemsAreInstancesOfType", message);

            int index = 0;

            foreach (object item in collection)
            {
                if (item is null || !IsInstanceOfType(item.GetType(), expectedType))
                {
                    Assert.HandleFail("CollectionAssert.AllItemsAreInstancesOfType", $"Element at index {index} is not of type <{expectedType}>. Actual type:<{(item is null ? "(null)" : item.GetType().ToString())}>. {Assert.ReplaceNulls(message)}");
                }

                index++;
            }
        }

        /// <summary>
        /// Tests whether a collection is a subset of another collection.
        /// </summary>
        /// <param name="subset">The collection expected to be a subset of <paramref name="superset"/>.</param>
        /// <param name="superset">The collection expected to contain <paramref name="subset"/>.</param>
        /// <param name="message">The message to include in the exception when the collection is not a subset.</param>
        /// <exception cref="AssertFailedException">Thrown if a collection is null or <paramref name="subset"/> is not a subset of <paramref name="superset"/>.</exception>
        public static void IsSubsetOf(ICollection subset, ICollection superset, string message = "")
        {
            Assert.EnsureParameterIsNotNull(subset, "CollectionAssert.IsSubsetOf", message);
            Assert.EnsureParameterIsNotNull(superset, "CollectionAssert.IsSubsetOf", message);

            if (!IsSubset(subset, superset))
            {
                Assert.HandleFail("CollectionAssert.IsSubsetOf", $"The collection is not a subset. {Assert.ReplaceNulls(message)}");
            }
        }

        /// <summary>
        /// Tests whether a collection is not a subset of another collection.
        /// </summary>
        /// <param name="subset">The collection expected not to be a subset of <paramref name="superset"/>.</param>
        /// <param name="superset">The collection expected not to contain <paramref name="subset"/>.</param>
        /// <param name="message">The message to include in the exception when the collection is a subset.</param>
        /// <exception cref="AssertFailedException">Thrown if a collection is null or <paramref name="subset"/> is a subset of <paramref name="superset"/>.</exception>
        public static void IsNotSubsetOf(ICollection subset, ICollection superset, string message = "")
        {
            Assert.EnsureParameterIsNotNull(subset, "CollectionAssert.IsNotSubsetOf", message);
            Assert.EnsureParameterIsNotNull(superset, "CollectionAssert.IsNotSubsetOf", message);

            if (IsSubset(subset, superset))
            {
                Assert.HandleFail("CollectionAssert.IsNotSubsetOf", $"The collection is a subset. {Assert.ReplaceNulls(message)}");
            }
        }

        private static object[] ToArray(ICollection collection)
        {
            object[] items = new object[collection.Count];
            int index = 0;

            foreach (object item in collection)
            {
                items[index++] = item;
            }

            return items;
        }

        private static int IndexOf(ICollection collection, object element)
        {
            int index = 0;

            foreach (object item in collection)
            {
                if (object.Equals(item, element))
                {
                    return index;
                }

                index++;
            }

            return -1;
        }

        private static int CountOf(object[] items, object element)
        {
            int count = 0;

            for (int i = 0; i < items.Length; i++)
            {
                if (object.Equals(items[i], element))
                {
                    count++;
                }
            }

            return count;
        }

        private static bool AreEquivalentCollections(ICollection expected, ICollection actual, out string reason)
        {
            reason = string.Empty;

            if (expected.Count != actual.Count)
            {
                reason = NumberOfElementsDiff;
                return false;
            }

            object[] expectedItems = ToArray(expected);
            object[] actualItems = ToArray(actual);

            for (int i = 0; i < expectedItems.Length; i++)
            {
                int expectedCount = CountOf(expectedItems, expectedItems[i]);
                int actualCount = CountOf(actualItems, expectedItems[i]);

                if (expectedCount != actualCount)
                {
                    reason = $"Element <{Assert.ReplaceNulls(expectedItems[i])}> found {expectedCount} time(s) in the expected collection and {actualCount} time(s) in the actual collection.";
                    return false;
                }
            }

            return true;
        }

        private static bool IsSubset(ICollection subset, ICollection superset)
        {
            object[] subsetItems = ToArray(subset);
            object[] supersetItems = ToArray(superset);

            for (int i = 0; i < subsetItems.Length; i++)
            {
                if (CountOf(subsetItems, subsetItems[i]) > CountOf(supersetItems, subsetItems[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsInstanceOfType(Type actual, Type expected)
        {
            if (actual == expected || actual.IsSubclassOf(expected))
            {
                return true;
            }

            if (!expected.IsInterface)
            {
                return false;
            }

            foreach (Type interfaceType in actual.GetInterfaces())
            {
                if (interfaceType == expected)
                {
                    return true;
                }
            }

            return false;
        }

        #endregion region

        private static bool AreCollectionsEqual(
            ICollection expected,
            ICollection actual,
            ref string reason)
        {
            if (expected
                != actual)
            {
                if (expected == null
                    || actual == null)
                {
                    return false;
                }

                if (expected.Count
                    != actual.Count)
                {
                    reason = NumberOfElementsDiff;
                    return false;
                }

                IEnumerator enumerator = expected.GetEnumerator();
                IEnumerator enumerator2 = actual.GetEnumerator();

                int num = 0;

                while (enumerator.MoveNext()
                       && enumerator2.MoveNext())
                {
                    if (!object.Equals(
                        enumerator.Current,
                        enumerator2.Current))
                    {
                        reason = string.Format(
                            ElementsAtIndexDontMatch,
                            new object[3]
                            {
                                num,
                                enumerator.Current,
                                enumerator2.Current
                            });

                        return false;
                    }

                    num++;
                }

                reason = BothCollectionsSameElements;

                return true;
            }

            reason = string.Format(BothCollectionsSameReference,
                                   new object[1] { string.Empty });

            return true;
        }
    }
}
