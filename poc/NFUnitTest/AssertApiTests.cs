// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections;
using nanoFramework.TestFramework;
using TestFrameworkShared;

namespace NFUnitTest
{
    [TestClass]
    public class AssertApiTests
    {
        private enum Color
        {
            Red,
            Green
        }

        private struct Point
        {
            public int X;

            public Point(int x)
            {
                X = x;
            }

            public override bool Equals(object obj)
            {
                return obj is Point other && other.X == X;
            }

            public override int GetHashCode()
            {
                return X;
            }
        }

        private class Animal
        {
        }

        private sealed class Dog : Animal
        {
        }

        [TestMethod]
        public void GenericAreEqual()
        {
            Assert.AreEqual<int>(1, 1);
            Assert.AreEqual(Color.Red, Color.Red);
            Assert.AreEqual(new Point(1), new Point(1));
            Assert.AreEqual<string>("a", "a");

            Assert.AreNotEqual(Color.Red, Color.Green);
            Assert.AreNotEqual(new Point(1), new Point(2));

            AssertionHelper.ExpectFailure(() => Assert.AreEqual(Color.Red, Color.Green), "Assert.AreEqual failed");
            AssertionHelper.ExpectFailure(() => Assert.AreEqual(new Point(1), new Point(2)), "Assert.AreEqual failed");
            AssertionHelper.ExpectFailure(() => Assert.AreNotEqual(Color.Red, Color.Red), "Assert.AreNotEqual failed");
        }

        [TestMethod]
        public void MessageAndExpressions()
        {
            int actual = 2;

            AssertionHelper.ExpectFailure(() => Assert.AreEqual(1, actual, "custom text"), "custom text");
            AssertionHelper.ExpectFailure(() => Assert.AreEqual(1, actual), "'actual' expression: 'actual'");
            AssertionHelper.ExpectFailure(() => Assert.IsTrue(actual == 1), "'condition' expression: 'actual == 1'");
            AssertionHelper.ExpectFailure(() => Assert.IsNull(actual), "'value' expression: 'actual'");
        }

        [TestMethod]
        public void GenericAreSame()
        {
            Animal animal = new Dog();
            Animal other = new Dog();

            Assert.AreSame<Animal>(animal, animal);
            Assert.AreNotSame<Animal>(animal, other);

            AssertionHelper.ExpectFailure(() => Assert.AreSame<Animal>(animal, other), "Assert.AreSame failed");
            AssertionHelper.ExpectFailure(() => Assert.AreNotSame<Animal>(animal, animal), "Assert.AreNotSame failed");
        }

        [TestMethod]
        public void ExactInstanceOfType()
        {
            Animal dog = new Dog();

            Assert.IsInstanceOfType<Animal>(dog);
            Assert.IsExactInstanceOfType<Dog>(dog);
            Assert.IsNotExactInstanceOfType<Animal>(dog);
            Assert.IsNotExactInstanceOfType<Dog>(null);
            Assert.IsExactInstanceOfType(dog, typeof(Dog));

            AssertionHelper.ExpectFailure(() => Assert.IsExactInstanceOfType<Animal>(dog), "IsExactInstanceOfType");
            AssertionHelper.ExpectFailure(() => Assert.IsExactInstanceOfType<Dog>(null), "IsExactInstanceOfType");
            AssertionHelper.ExpectFailure(() => Assert.IsNotExactInstanceOfType<Dog>(dog), "IsNotExactInstanceOfType");
        }

        [TestMethod]
        public void ThrowsAndThrowsExactly()
        {
            ArgumentException thrown = Assert.Throws<ArgumentException>(() => throw new ArgumentNullException("x"));
            Assert.IsInstanceOfType<ArgumentNullException>(thrown);

            ArgumentException exact = Assert.ThrowsExactly<ArgumentException>(() => throw new ArgumentException("y"));
            Assert.AreEqual("y", exact.Message);

            AssertionHelper.ExpectFailure(() => Assert.ThrowsExactly<ArgumentException>(() => throw new ArgumentNullException("x")), "Threw exception ArgumentNullException");
            AssertionHelper.ExpectFailure(() => Assert.Throws<ArgumentException>(() => throw new InvalidOperationException()), "Threw exception InvalidOperationException");
            AssertionHelper.ExpectFailure(() => Assert.Throws<Exception>(() => { }), "No exception thrown");
            AssertionHelper.ExpectFailure(() => Assert.Throws<Exception>(null), "action");
        }

        [TestMethod]
        public void StringAsserts()
        {
            Assert.DoesNotStartWith("x", "abc");
            Assert.DoesNotEndWith("x", "abc");
            Assert.DoesNotContain("x", "abc");

            AssertionHelper.ExpectFailure(() => Assert.DoesNotStartWith("ab", "abc"), "Assert.DoesNotStartWith failed");
            AssertionHelper.ExpectFailure(() => Assert.DoesNotEndWith("bc", "abc"), "Assert.DoesNotEndWith failed");
            AssertionHelper.ExpectFailure(() => Assert.DoesNotStartWith(null, "abc"), "notExpected");
        }

        [TestMethod]
        public void GenericCollectionAsserts()
        {
            int[] values = new int[] { 1, 2, 3 };
            string[] names = new string[] { "a", null };

            Assert.Contains(2, values);
            Assert.DoesNotContain(4, values);
            Assert.Contains<string>(null, names);
            Assert.AreEqual(5, Assert.ContainsSingle<int>(new int[] { 5 }));

            AssertionHelper.ExpectFailure(() => Assert.Contains(4, values), "Assert.Contains failed");
            AssertionHelper.ExpectFailure(() => Assert.DoesNotContain(2, values), "Assert.DoesNotContain failed");
            AssertionHelper.ExpectFailure(() => Assert.ContainsSingle<int>(values), "Assert.ContainsSingle failed");
            AssertionHelper.ExpectFailure(() => Assert.Contains<int>(1, null), "collection");
        }

        [TestMethod]
        public void CollectionCountAsserts()
        {
            ArrayList list = new ArrayList();
            Assert.IsEmpty(list);
            list.Add(1);
            Assert.IsNotEmpty(list);
            Assert.HasCount(1, list);

            AssertionHelper.ExpectFailure(() => Assert.IsEmpty(list), "Assert.IsEmpty failed");
            AssertionHelper.ExpectFailure(() => Assert.HasCount(2, list), "Expected count:<2>");
        }
    }
}
