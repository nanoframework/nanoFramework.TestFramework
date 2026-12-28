// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections.Generic;
using nanoFramework.TestFramework;
using TestFrameworkShared;

namespace NFUnitTest
{
    [TestClass]
    public class GenericClrTests
    {
        private sealed class Sequence<T> : IEnumerable<T>
        {
            private readonly T[] _items;

            internal Sequence(T[] items)
            {
                _items = items;
            }

            public IEnumerator<T> GetEnumerator()
            {
                return new SequenceEnumerator(_items);
            }

            System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
            {
                return new SequenceEnumerator(_items);
            }

            private sealed class SequenceEnumerator : IEnumerator<T>
            {
                private readonly T[] _items;
                private int _index = -1;

                internal SequenceEnumerator(T[] items)
                {
                    _items = items;
                }

                public T Current
                {
                    get { return _items[_index]; }
                }

                object System.Collections.IEnumerator.Current
                {
                    get { return _items[_index]; }
                }

                public bool MoveNext()
                {
                    _index++;
                    return _index < _items.Length;
                }

                public void Reset()
                {
                    _index = -1;
                }

                public void Dispose()
                {
                }
            }
        }

        [TestMethod]
        public void NullableArguments()
        {
            int? five = 5;
            int? nothing = null;

            Assert.AreEqual<int?>(5, five);
            Assert.AreNotEqual<int?>(6, five);
            Assert.AreEqual<int?>(null, nothing);
            Assert.AreNotEqual<int?>(5, nothing);

            AssertionHelper.ExpectFailure(() => Assert.AreEqual<int?>(5, nothing), "Assert.AreEqual failed");
            AssertionHelper.ExpectFailure(() => Assert.AreNotEqual<int?>(5, five), "Assert.AreNotEqual failed");
        }

        [TestMethod]
        public void ArrayAsEnumerable()
        {
            int[] values = new int[] { 1, 2, 3 };
            IEnumerable<int> asEnumerable = values;

            Assert.Contains(3, asEnumerable);
            Assert.DoesNotContain(4, asEnumerable);
            Assert.AreEqual(3, Assert.ContainsSingle<int>(new int[] { 3 }));
        }

        [TestMethod]
        public void CustomEnumerable()
        {
            Sequence<string> names = new Sequence<string>(new string[] { "a", "b", null });

            Assert.Contains("b", names);
            Assert.Contains<string>(null, names);
            Assert.DoesNotContain("c", names);
            Assert.AreEqual("x", Assert.ContainsSingle<string>(new Sequence<string>(new string[] { "x" })));

            AssertionHelper.ExpectFailure(() => Assert.Contains("c", names), "Assert.Contains failed");
            AssertionHelper.ExpectFailure(() => Assert.ContainsSingle<string>(names), "Assert.ContainsSingle failed");
        }

        [TestMethod]
        public void ThrowsReturnsAssertFailedException()
        {
            AssertFailedException failure = Assert.ThrowsExactly<AssertFailedException>(() => Assert.Fail("boom"));

            Assert.IsNotNull(failure);
        }

        [TestMethod]
        public void NullActionIsReportedAsFailure()
        {
            Assert.ThrowsExactly<AssertFailedException>(() => Assert.Throws<Exception>(null));
        }

        [TestMethod]
        public void NullArgumentKeepsMessageAndExpression()
        {
            int[] missing = null;

            AssertionHelper.ExpectFailure(() => Assert.IsEmpty(missing, "custom text"), "custom text");
            AssertionHelper.ExpectFailure(() => Assert.IsEmpty(missing, "custom text"), "'collection' expression: 'missing'");
            AssertionHelper.ExpectFailure(() => StringAssert.Contains("abc", "x", "custom text"), "'value' expression: '\"abc\"'");
        }
    }
}
