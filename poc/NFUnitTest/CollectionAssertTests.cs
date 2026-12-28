// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using nanoFramework.TestFramework;
using TestFrameworkShared;

namespace NFUnitTest
{
    [TestClass]
    public class CollectionAssertTests
    {
        [TestMethod]
        public void Equivalence()
        {
            int[] first = new int[] { 1, 2, 2, 3 };
            int[] second = new int[] { 3, 2, 1, 2 };
            int[] different = new int[] { 1, 2, 3, 3 };

            CollectionAssert.AreEquivalent(first, second);
            CollectionAssert.AreNotEquivalent(first, different);
            CollectionAssert.AreNotEquivalent(first, new int[] { 1 });

            AssertionHelper.ExpectFailure(() => CollectionAssert.AreEquivalent(first, different), "CollectionAssert.AreEquivalent failed");
            AssertionHelper.ExpectFailure(() => CollectionAssert.AreNotEquivalent(first, second), "CollectionAssert.AreNotEquivalent failed");
            AssertionHelper.ExpectFailure(() => CollectionAssert.AreEquivalent(null, second), "expected");
        }

        [TestMethod]
        public void ContainsAndUnique()
        {
            string[] values = new string[] { "a", "b" };

            CollectionAssert.Contains(values, "a");
            CollectionAssert.DoesNotContain(values, "c");
            CollectionAssert.AllItemsAreUnique(values);
            CollectionAssert.AllItemsAreNotNull(values);

            AssertionHelper.ExpectFailure(() => CollectionAssert.Contains(values, "c"), "CollectionAssert.Contains failed");
            AssertionHelper.ExpectFailure(() => CollectionAssert.DoesNotContain(values, "a"), "CollectionAssert.DoesNotContain failed");
            AssertionHelper.ExpectFailure(() => CollectionAssert.AllItemsAreUnique(new string[] { "a", "a" }), "Duplicate element");
            AssertionHelper.ExpectFailure(() => CollectionAssert.AllItemsAreNotNull(new string[] { "a", null }), "index 1");
        }

        [TestMethod]
        public void TypesAndSubsets()
        {
            object[] mixed = new object[] { "a", 1 };

            CollectionAssert.AllItemsAreInstancesOfType(new string[] { "a", "b" }, typeof(string));
            CollectionAssert.IsSubsetOf(new int[] { 1, 2 }, new int[] { 1, 2, 3 });
            CollectionAssert.IsNotSubsetOf(new int[] { 1, 4 }, new int[] { 1, 2, 3 });
            CollectionAssert.IsNotSubsetOf(new int[] { 1, 1 }, new int[] { 1, 2, 3 });

            AssertionHelper.ExpectFailure(() => CollectionAssert.AllItemsAreInstancesOfType(mixed, typeof(string)), "index 1");
            AssertionHelper.ExpectFailure(() => CollectionAssert.IsSubsetOf(new int[] { 1, 4 }, new int[] { 1, 2, 3 }), "CollectionAssert.IsSubsetOf failed");
            AssertionHelper.ExpectFailure(() => CollectionAssert.IsNotSubsetOf(new int[] { 1 }, new int[] { 1, 2 }), "CollectionAssert.IsNotSubsetOf failed");
        }
    }

    [TestClass]
    public class StringAssertTests
    {
        [TestMethod]
        public void Basics()
        {
            StringAssert.Contains("hello world", "lo wo");
            StringAssert.StartsWith("hello world", "hello");
            StringAssert.EndsWith("hello world", "world");

            AssertionHelper.ExpectFailure(() => StringAssert.Contains("hello", "xyz"), "Assert.Contains failed");
            AssertionHelper.ExpectFailure(() => StringAssert.StartsWith("hello", "xyz"), "Assert.StartsWith failed");
            AssertionHelper.ExpectFailure(() => StringAssert.EndsWith("hello", "xyz"), "Assert.EndsWith failed");
        }
    }
}
