// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using nanoFramework.TestFramework;
using TestFrameworkShared;

namespace NFUnitTest
{
    [TestClass]
    public class GenericRuntimeTests
    {
        [TestMethod]
        public void GenericExceptionAndTypeOperations()
        {
            ArgumentException expected = new ArgumentException("expected");
            Exception actual = Capture<Exception>(() => throw expected);

            Assert.AreSame(expected, actual);
            Assert.IsTrue(IsType<Exception>(expected));
            Assert.IsFalse(IsType<ArgumentException>(new Exception()));
            Assert.IsFalse(IsType<Exception>(null));
        }

        [TestMethod]
        public void GenericTypeAssertions()
        {
            DerivedValue value = new DerivedValue();

            Assert.AreSame(value, Assert.IsInstanceOfType<DerivedValue>(value));
            Assert.AreSame(value, Assert.IsInstanceOfType<BaseValue>(value));
            Assert.AreSame(value, Assert.IsInstanceOfType<IMarker>(value));
            Assert.AreEqual(42, Assert.IsInstanceOfType<int>(42));
            Assert.IsNotInstanceOfType<string>(value);
            Assert.IsNotInstanceOfType<BaseValue>(null);

            ExpectFailure(() => Assert.IsInstanceOfType<string>(value), "IsInstanceOfType");
            ExpectFailure(() => Assert.IsInstanceOfType<int>("42"), "IsInstanceOfType");
            ExpectFailure(() => Assert.IsInstanceOfType<BaseValue>(null), "IsInstanceOfType");
            ExpectFailure(() => Assert.IsNotInstanceOfType<IMarker>(value), "IsNotInstanceOfType");
        }

        [TestMethod]
        public void BasicAssertions()
        {
            int[] empty = new int[0];
            int[] values = new int[] { 1, 2 };

            Assert.IsEmpty(empty);
            Assert.IsNotEmpty(values);
            Assert.HasCount(2, values);
            Assert.DoesNotContain("x", "abc");
            Assert.DoesNotContain("x", "abc");

            ExpectFailure(() => Assert.Fail("explicit failure"), "explicit failure");
            ExpectFailure(() => Assert.IsEmpty(values), "IsEmpty");
            ExpectFailure(() => Assert.IsNotEmpty(empty), "IsNotEmpty");
            ExpectFailure(() => Assert.HasCount(1, values), "HasCount");
            ExpectFailure(() => Assert.IsEmpty(null), "collection");
            ExpectFailure(() => Assert.IsNotEmpty(null), "collection");
            ExpectFailure(() => Assert.HasCount(0, null), "collection");
            ExpectFailure(() => Assert.DoesNotContain("b", "abc"), "Assert.DoesNotContain failed");
            ExpectFailure(() => Assert.DoesNotContain(null, "abc"), "notExpected");
            ExpectFailure(() => Assert.DoesNotContain("b", "abc"), "Assert.DoesNotContain failed");
        }

        private static void ExpectFailure(Action action, string expectedMessage)
        {
            try
            {
                action();
            }
            catch (AssertFailedException exception)
            {
                Assert.Contains(expectedMessage, exception.Message);
                return;
            }

            throw new Exception("Expected AssertFailedException.");
        }

        private interface IMarker
        {
        }

        private class BaseValue
        {
        }

        private sealed class DerivedValue : BaseValue, IMarker
        {
        }

        private static T Capture<T>(Action action)
            where T : Exception
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                if (exception is T)
                {
                    return (T)exception;
                }

                throw;
            }

            throw new InvalidOperationException();
        }

        private static bool IsType<T>(object value)
        {
            return value is T;
        }
    }
}
