// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using TestFrameworkShared;

namespace nanoFramework.TestFramework
{
    public sealed partial class Assert
    {
        /// <summary>Fails the test with the supplied message.</summary>
        /// <param name="message">The message to include in the test result.</param>
        /// <exception cref="AssertFailedException">Always thrown.</exception>
        public static void Fail(string message = "")
        {
            HandleFail("Assert.Fail", message);
        }

        /// <summary>Marks the test as skipped (inconclusive), like MSTest's <c>Assert.Inconclusive</c>.</summary>
        /// <param name="message">The message to include in the test result.</param>
        /// <exception cref="SkipTestException">Always thrown.</exception>
        [DoesNotReturn]
        public static void Inconclusive(string message = "")
        {
            throw new SkipTestException(message);
        }

        /// <summary>Tests whether two values of the same type are equal.</summary>
        /// <typeparam name="T">The type of the values.</typeparam>
        /// <param name="expected">The value the test expects.</param>
        /// <param name="actual">The value produced by the code under test.</param>
        /// <param name="message">The message to include on failure.</param>
        /// <param name="expectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if the values are not equal.</exception>
        public static void AreEqual<T>(
            T expected,
            T actual,
            string message = "",
            [CallerArgumentExpression(nameof(expected))] string expectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (!Equals(expected, actual))
            {
                HandleAreEqualFail(expected, actual, message, expectedExpression, actualExpression);
            }
        }

        /// <summary>Tests whether two values of the same type are not equal.</summary>
        /// <typeparam name="T">The type of the values.</typeparam>
        /// <param name="notExpected">The value the test expects not to match <paramref name="actual"/>.</param>
        /// <param name="actual">The value produced by the code under test.</param>
        /// <param name="message">The message to include on failure.</param>
        /// <param name="notExpectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if the values are equal.</exception>
        public static void AreNotEqual<T>(
            T notExpected,
            T actual,
            string message = "",
            [CallerArgumentExpression(nameof(notExpected))] string notExpectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (Equals(notExpected, actual))
            {
                HandleAreNotEqualFail(notExpected, actual, message, notExpectedExpression, actualExpression);
            }
        }

        /// <summary>Tests whether two references of the same type point to the same object.</summary>
        /// <typeparam name="T">The type of the references.</typeparam>
        /// <param name="expected">The reference the test expects.</param>
        /// <param name="actual">The reference produced by the code under test.</param>
        /// <param name="message">The message to include on failure.</param>
        /// <param name="expectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if the references differ.</exception>
        public static void AreSame<T>(
            T expected,
            T actual,
            string message = "",
            [CallerArgumentExpression(nameof(expected))] string expectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            AreSame((object)expected, (object)actual, message, expectedExpression, actualExpression);
        }

        /// <summary>Tests whether two references of the same type point to different objects.</summary>
        /// <typeparam name="T">The type of the references.</typeparam>
        /// <param name="notExpected">The reference the test expects not to match <paramref name="actual"/>.</param>
        /// <param name="actual">The reference produced by the code under test.</param>
        /// <param name="message">The message to include on failure.</param>
        /// <param name="notExpectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if both references point to the same object.</exception>
        public static void AreNotSame<T>(
            T notExpected,
            T actual,
            string message = "",
            [CallerArgumentExpression(nameof(notExpected))] string notExpectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            AreNotSame((object)notExpected, (object)actual, message, notExpectedExpression, actualExpression);
        }

        /// <summary>Tests whether a string does not contain another string.</summary>
        /// <param name="notExpected">The string that must not be found.</param>
        /// <param name="value">The string to check.</param>
        /// <param name="message">The message to include on failure.</param>
        /// <param name="valueExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if either string is null or the value contains the unexpected string.</exception>
        public static void DoesNotContain(
            string notExpected,
            string value,
            string message = "",
            [CallerArgumentExpression(nameof(value))] string valueExpression = "")
        {
            EnsureParameterIsNotNull(notExpected, "Assert.DoesNotContain", message, "value", valueExpression);
            EnsureParameterIsNotNull(value, "Assert.DoesNotContain", message, "value", valueExpression);

            if (ContainsOrdinal(value, notExpected))
            {
                HandleFail("Assert.DoesNotContain", $"'{value}' should not contain '{notExpected}'. {BuildUserMessage(message, "value", valueExpression)}");
            }
        }

        /// <summary>Tests whether a string does not start with another string.</summary>
        /// <param name="notExpected">The prefix that must not be found.</param>
        /// <param name="value">The string to check.</param>
        /// <param name="message">The message to include on failure.</param>
        /// <param name="valueExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if either string is null or the value starts with the unexpected string.</exception>
        public static void DoesNotStartWith(
            string notExpected,
            string value,
            string message = "",
            [CallerArgumentExpression(nameof(value))] string valueExpression = "")
        {
            EnsureParameterIsNotNull(notExpected, "Assert.DoesNotStartWith", message, "value", valueExpression);
            EnsureParameterIsNotNull(value, "Assert.DoesNotStartWith", message, "value", valueExpression);

            if (StartsWithOrdinal(value, notExpected))
            {
                HandleFail("Assert.DoesNotStartWith", $"'{value}' should not start with '{notExpected}'. {BuildUserMessage(message, "value", valueExpression)}");
            }
        }

        /// <summary>Tests whether a string does not end with another string.</summary>
        /// <param name="notExpected">The suffix that must not be found.</param>
        /// <param name="value">The string to check.</param>
        /// <param name="message">The message to include on failure.</param>
        /// <param name="valueExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if either string is null or the value ends with the unexpected string.</exception>
        public static void DoesNotEndWith(
            string notExpected,
            string value,
            string message = "",
            [CallerArgumentExpression(nameof(value))] string valueExpression = "")
        {
            EnsureParameterIsNotNull(notExpected, "Assert.DoesNotEndWith", message, "value", valueExpression);
            EnsureParameterIsNotNull(value, "Assert.DoesNotEndWith", message, "value", valueExpression);

            if (EndsWithOrdinal(value, notExpected))
            {
                HandleFail("Assert.DoesNotEndWith", $"'{value}' should not end with '{notExpected}'. {BuildUserMessage(message, "value", valueExpression)}");
            }
        }

        /// <summary>Tests whether a value is an instance of the expected type.</summary>
        /// <typeparam name="T">The expected type.</typeparam>
        /// <param name="value">The value to test.</param>
        /// <param name="message">The message to include on failure.</param>
        /// <param name="valueExpression">Filled in by the compiler.</param>
        /// <returns>The value cast to the expected type.</returns>
        /// <exception cref="AssertFailedException">Thrown if the value is null or is not assignable to the expected type.</exception>
        public static T IsInstanceOfType<T>(
            object value,
            string message = "",
            [CallerArgumentExpression(nameof(value))] string valueExpression = "")
        {
            IsInstanceOfType(value, typeof(T), message, valueExpression);
            return (T)value;
        }

        /// <summary>Tests whether a value is not an instance of the specified type.</summary>
        /// <typeparam name="T">The unexpected type.</typeparam>
        /// <param name="value">The value to test.</param>
        /// <param name="message">The message to include on failure.</param>
        /// <param name="valueExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if the value is assignable to the unexpected type.</exception>
        public static void IsNotInstanceOfType<T>(
            object value,
            string message = "",
            [CallerArgumentExpression(nameof(value))] string valueExpression = "")
        {
            IsNotInstanceOfType(value, typeof(T), message, valueExpression);
        }

        /// <summary>Tests whether a value is exactly of the expected type (not of a derived type).</summary>
        /// <param name="value">The value to test.</param>
        /// <param name="expected">The expected type.</param>
        /// <param name="message">The message to include on failure.</param>
        /// <param name="valueExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if the value is null or its type is not exactly the expected type.</exception>
        public static void IsExactInstanceOfType(
            object value,
            Type expected,
            string message = "",
            [CallerArgumentExpression(nameof(value))] string valueExpression = "")
        {
            EnsureParameterIsNotNull(expected, "Assert.IsExactInstanceOfType", message, "value", valueExpression);

            if (value is not null && value.GetType() == expected)
            {
                return;
            }

            HandleFail("Assert.IsExactInstanceOfType", $"Expected exact type:<{expected}>. Actual type:<{(value is null ? NullAsString : value.GetType().ToString())}>. {BuildUserMessage(message, "value", valueExpression)}");
        }

        /// <summary>Tests whether a value is exactly of the expected type (not of a derived type).</summary>
        /// <typeparam name="T">The expected type.</typeparam>
        /// <param name="value">The value to test.</param>
        /// <param name="message">The message to include on failure.</param>
        /// <param name="valueExpression">Filled in by the compiler.</param>
        /// <returns>The value cast to the expected type.</returns>
        /// <exception cref="AssertFailedException">Thrown if the value is null or its type is not exactly <typeparamref name="T"/>.</exception>
        public static T IsExactInstanceOfType<T>(
            object value,
            string message = "",
            [CallerArgumentExpression(nameof(value))] string valueExpression = "")
        {
            IsExactInstanceOfType(value, typeof(T), message, valueExpression);
            return (T)value;
        }

        /// <summary>Tests whether a value is not exactly of the specified type.</summary>
        /// <param name="value">The value to test.</param>
        /// <param name="notExpected">The type the value must not have.</param>
        /// <param name="message">The message to include on failure.</param>
        /// <param name="valueExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if the type of the value is exactly the unexpected type.</exception>
        public static void IsNotExactInstanceOfType(
            object value,
            Type notExpected,
            string message = "",
            [CallerArgumentExpression(nameof(value))] string valueExpression = "")
        {
            EnsureParameterIsNotNull(notExpected, "Assert.IsNotExactInstanceOfType", message, "value", valueExpression);

            if (value is null || value.GetType() != notExpected)
            {
                return;
            }

            HandleFail("Assert.IsNotExactInstanceOfType", $"Wrong type:<{notExpected}>. Actual type:<{value.GetType()}>. {BuildUserMessage(message, "value", valueExpression)}");
        }

        /// <summary>Tests whether a value is not exactly of the specified type.</summary>
        /// <typeparam name="T">The type the value must not have.</typeparam>
        /// <param name="value">The value to test.</param>
        /// <param name="message">The message to include on failure.</param>
        /// <param name="valueExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if the type of the value is exactly <typeparamref name="T"/>.</exception>
        public static void IsNotExactInstanceOfType<T>(
            object value,
            string message = "",
            [CallerArgumentExpression(nameof(value))] string valueExpression = "")
        {
            IsNotExactInstanceOfType(value, typeof(T), message, valueExpression);
        }

        /// <summary>Tests whether the action throws an exception of type <typeparamref name="T"/> or a type derived from it.</summary>
        /// <typeparam name="T">The expected exception type.</typeparam>
        /// <param name="action">The code expected to throw.</param>
        /// <param name="message">The message to include on failure.</param>
        /// <param name="actionExpression">Filled in by the compiler.</param>
        /// <returns>The exception that was thrown.</returns>
        /// <exception cref="AssertFailedException">Thrown if nothing is thrown or the exception is of another type.</exception>
        public static T Throws<T>(
            Action action,
            string message = "",
            [CallerArgumentExpression(nameof(action))] string actionExpression = "")
            where T : Exception
        {
            return RunThrows<T>(action, false, "Assert.Throws", message, actionExpression);
        }

        /// <summary>Tests whether the action throws an exception of exactly type <typeparamref name="T"/>.</summary>
        /// <typeparam name="T">The expected exception type.</typeparam>
        /// <param name="action">The code expected to throw.</param>
        /// <param name="message">The message to include on failure.</param>
        /// <param name="actionExpression">Filled in by the compiler.</param>
        /// <returns>The exception that was thrown.</returns>
        /// <exception cref="AssertFailedException">Thrown if nothing is thrown or the exception is not exactly of type <typeparamref name="T"/>.</exception>
        public static T ThrowsExactly<T>(
            Action action,
            string message = "",
            [CallerArgumentExpression(nameof(action))] string actionExpression = "")
            where T : Exception
        {
            return RunThrows<T>(action, true, "Assert.ThrowsExactly", message, actionExpression);
        }

        /// <summary>Tests whether a collection is empty.</summary>
        /// <param name="collection">The collection to test.</param>
        /// <param name="message">The message to include on failure.</param>
        /// <param name="collectionExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if the collection is null or not empty.</exception>
        public static void IsEmpty(
            ICollection collection,
            string message = "",
            [CallerArgumentExpression(nameof(collection))] string collectionExpression = "")
        {
            EnsureParameterIsNotNull(collection, "Assert.IsEmpty", message, "collection", collectionExpression);

            if (collection.Count != 0)
            {
                HandleFail("Assert.IsEmpty", $"Expected an empty collection, actual count:<{collection.Count}>. {BuildUserMessage(message, "collection", collectionExpression)}");
            }
        }

        /// <summary>Tests whether a collection is not empty.</summary>
        /// <param name="collection">The collection to test.</param>
        /// <param name="message">The message to include on failure.</param>
        /// <param name="collectionExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if the collection is null or empty.</exception>
        public static void IsNotEmpty(
            ICollection collection,
            string message = "",
            [CallerArgumentExpression(nameof(collection))] string collectionExpression = "")
        {
            EnsureParameterIsNotNull(collection, "Assert.IsNotEmpty", message, "collection", collectionExpression);

            if (collection.Count == 0)
            {
                HandleFail("Assert.IsNotEmpty", $"Expected a collection with elements. {BuildUserMessage(message, "collection", collectionExpression)}");
            }
        }

        /// <summary>Tests whether a collection has the expected number of elements.</summary>
        /// <param name="expected">The expected number of elements.</param>
        /// <param name="collection">The collection to test.</param>
        /// <param name="message">The message to include on failure.</param>
        /// <param name="collectionExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if the collection is null or has a different count.</exception>
        public static void HasCount(
            int expected,
            ICollection collection,
            string message = "",
            [CallerArgumentExpression(nameof(collection))] string collectionExpression = "")
        {
            EnsureParameterIsNotNull(collection, "Assert.HasCount", message, "collection", collectionExpression);

            if (collection.Count != expected)
            {
                HandleFail("Assert.HasCount", $"Expected count:<{expected}>. Actual count:<{collection.Count}>. {BuildUserMessage(message, "collection", collectionExpression)}");
            }
        }

        /// <summary>Tests whether a collection contains the expected element.</summary>
        /// <typeparam name="T">The type of the elements.</typeparam>
        /// <param name="expected">The element that must be found.</param>
        /// <param name="collection">The collection to search.</param>
        /// <param name="message">The message to include on failure.</param>
        /// <param name="collectionExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if the collection is null or does not contain the element.</exception>
        public static void Contains<T>(
            T expected,
            IEnumerable<T> collection,
            string message = "",
            [CallerArgumentExpression(nameof(collection))] string collectionExpression = "")
        {
            EnsureParameterIsNotNull(collection, "Assert.Contains", message, "collection", collectionExpression);

            if (!ContainsElement(expected, collection))
            {
                HandleFail("Assert.Contains", $"Collection does not contain <{ReplaceNulls(expected)}>. {BuildUserMessage(message, "collection", collectionExpression)}");
            }
        }

        /// <summary>Tests whether a collection does not contain the specified element.</summary>
        /// <typeparam name="T">The type of the elements.</typeparam>
        /// <param name="notExpected">The element that must not be found.</param>
        /// <param name="collection">The collection to search.</param>
        /// <param name="message">The message to include on failure.</param>
        /// <param name="collectionExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if the collection is null or contains the element.</exception>
        public static void DoesNotContain<T>(
            T notExpected,
            IEnumerable<T> collection,
            string message = "",
            [CallerArgumentExpression(nameof(collection))] string collectionExpression = "")
        {
            EnsureParameterIsNotNull(collection, "Assert.DoesNotContain", message, "collection", collectionExpression);

            if (ContainsElement(notExpected, collection))
            {
                HandleFail("Assert.DoesNotContain", $"Collection should not contain <{ReplaceNulls(notExpected)}>. {BuildUserMessage(message, "collection", collectionExpression)}");
            }
        }

        /// <summary>Tests whether a collection has exactly one element.</summary>
        /// <typeparam name="T">The type of the elements.</typeparam>
        /// <param name="collection">The collection to test.</param>
        /// <param name="message">The message to include on failure.</param>
        /// <param name="collectionExpression">Filled in by the compiler.</param>
        /// <returns>The only element of the collection.</returns>
        /// <exception cref="AssertFailedException">Thrown if the collection is null or does not have exactly one element.</exception>
        public static T ContainsSingle<T>(
            IEnumerable<T> collection,
            string message = "",
            [CallerArgumentExpression(nameof(collection))] string collectionExpression = "")
        {
            EnsureParameterIsNotNull(collection, "Assert.ContainsSingle", message, "collection", collectionExpression);

            int count = 0;
            T single = default(T);

            foreach (T item in collection)
            {
                if (count == 0)
                {
                    single = item;
                }

                count++;
            }

            if (count != 1)
            {
                HandleFail("Assert.ContainsSingle", $"Expected exactly one element. Actual count:<{count}>. {BuildUserMessage(message, "collection", collectionExpression)}");
            }

            return single;
        }

        private static bool ContainsElement<T>(
            T value,
            IEnumerable<T> collection)
        {
            foreach (T item in collection)
            {
                if (Equals(item, value))
                {
                    return true;
                }
            }

            return false;
        }

        private static T RunThrows<T>(
            Action action,
            bool exact,
            string assertion,
            string message,
            string actionExpression)
            where T : Exception
        {
            EnsureParameterIsNotNull(action, assertion, message, "action", actionExpression);

            try
            {
                action.Invoke();
            }
            catch (Exception ex)
            {
                Type thrown = ex.GetType();

                if (exact ? thrown == typeof(T) : IsInstanceOfType(thrown, typeof(T)))
                {
                    return (T)ex;
                }

                HandleFail(assertion, $"Threw exception {thrown.Name}, but exception {typeof(T).Name} was expected. {BuildUserMessage(message, "action", actionExpression)}\r\nException Message: {ex.Message}");
            }

            HandleFail(assertion, $"No exception thrown. {typeof(T).Name} exception was expected. {BuildUserMessage(message, "action", actionExpression)}");
            return null;
        }
    }
}
