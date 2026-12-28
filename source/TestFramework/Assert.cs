// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using TestFrameworkShared;

namespace nanoFramework.TestFramework
{
    /// <summary>
    /// A collection of helper classes to test various conditions within unit tests. If the condition being tested is not met, an exception is thrown.
    /// </summary>
    public sealed partial class Assert
    {
        private const string ObjectAsString = "(object)";
        private const string NullAsString = "(null)";

        /// <summary>
        /// Tests whether the specified objects refer to different objects and throws an exception if the two inputs refer to the same object.
        /// </summary>
        /// <param name="notExpected">The first object to compare. This is the value the test expects not to match actual.</param>
        /// <param name="actual">The second object to compare. This is the value produced by the code under test.</param>
        /// <param name="message">The message to include in the exception when <paramref name="actual"/> is the same as <paramref name="notExpected"/>. The message is shown in test results.</param>
        /// <param name="notExpectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="notExpected"/> refers to the same object as <paramref name="actual"/>.</exception>
        public static void AreNotSame(
            object notExpected,
            object actual,
            string message = "",
            [CallerArgumentExpression(nameof(notExpected))] string notExpectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (!ReferenceEquals(notExpected, actual))
            {
                return;
            }

            HandleFail("Assert.AreNotSame", BuildUserMessage(message, "notExpected", notExpectedExpression, "actual", actualExpression));
        }

        /// <summary>
        /// Tests whether the specified objects both refer to the same object and throws an exception if the two inputs do not refer to the same object.
        /// </summary>
        /// <param name="expected">The first object to compare. This is the value the test expects.</param>
        /// <param name="actual">The second object to compare. This is the value produced by the code under test.</param>
        /// <param name="message">The message to include in the exception when <paramref name="actual"/> is not the same as <paramref name="expected"/>. The message is shown in test results.</param>
        /// <param name="expectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="expected"/> does not refer to the same object as <paramref name="actual"/>.</exception>
        public static void AreSame(
            object expected,
            object actual,
            string message = "",
            [CallerArgumentExpression(nameof(expected))] string expectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (ReferenceEquals(expected, actual))
            {
                return;
            }

            if (expected is ValueType || actual is ValueType)
            {
                HandleFail("Assert.AreSame", $"Do not pass value types to AreSame(). Values converted to Object will never be the same. Consider using AreEqual(). {BuildUserMessage(message, "expected", expectedExpression, "actual", actualExpression)}");

            }

            HandleFail("Assert.AreSame", BuildUserMessage(message, "expected", expectedExpression, "actual", actualExpression));
        }

        /// <summary>
        /// Tests whether a string contains another string.
        /// </summary>
        /// <param name="expected">The string that is expected to be found on the <paramref name="value"/> string.</param>
        /// <param name="value">The string to check for the <paramref name="expected"/> string.</param>
        /// <param name="message">The message to include in the exception when the <paramref name="expected"/> string is not contained in the <paramref name="value"/> string. The message is shown in test results.</param>
        /// <param name="valueExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if the <paramref name="value"/> string contains the <paramref name="expected"/> string.</exception>
        public static void Contains(
            string expected,
            string value,
            string message = "",
            [CallerArgumentExpression(nameof(value))] string valueExpression = "")
        {
            EnsureParameterIsNotNull(expected, "Assert.Contains", message, "value", valueExpression);
            EnsureParameterIsNotNull(value, "Assert.Contains", message, "value", valueExpression);

            if (ContainsOrdinal(value, expected))
            {
                return;
            }

            HandleFail("Assert.Contains", $"'{value}' does not contain '{expected}'. {BuildUserMessage(message, "value", valueExpression)}");
        }

        /// <summary>
        /// Tests whether a string ends with another string.
        /// </summary>
        /// <param name="expected">The string that is expected to be found at the end of the <paramref name="value"/> string.</param>
        /// <param name="value">The string to check for the <paramref name="expected"/> string.</param>
        /// <param name="message">The message to include in the exception when the <paramref name="expected"/> string is not found at the end of the <paramref name="value"/> string. The message is shown in test results.</param>
        /// <param name="valueExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if the <paramref name="value"/> string does not end with the <paramref name="expected"/> string.</exception>
        public static void EndsWith(
            string expected,
            string value,
            string message = "",
            [CallerArgumentExpression(nameof(value))] string valueExpression = "")
        {
            EnsureParameterIsNotNull(expected, "Assert.EndsWith", message, "value", valueExpression);
            EnsureParameterIsNotNull(value, "Assert.EndsWith", message, "value", valueExpression);

            if (EndsWithOrdinal(value, expected))
            {
                return;
            }

            HandleFail("Assert.EndsWith", $"'{value}' does not end with '{expected}'. {BuildUserMessage(message, "value", valueExpression)}");
        }

        internal static void EnsureParameterIsNotNull(
            object value,
            string assertion,
            string message = "",
            string expressionName = null,
            string expression = null,
            [CallerArgumentExpression(nameof(value))] string parameter = null)
        {
            if (value is not null)
            {
                return;
            }

            HandleFail(assertion, $"The parameter '{parameter}' is invalid. The value cannot be null. {BuildUserMessage(message, expressionName, expression)}");
        }

        /// <summary>
        /// Tests whether the specified condition is false and throws an exception if the condition is true.
        /// </summary>
        /// <param name="condition">The condition the test expects to be false.</param>
        /// <param name="message">The message to include in the exception when condition is true. The message is shown in test results.</param>
        /// <param name="conditionExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if condition is <see langword="true"/>.</exception>
        public static void IsFalse(bool condition, string message = "", [CallerArgumentExpression(nameof(condition))] string conditionExpression = "")
        {
            if (condition)
            {
                HandleFail("Assert.IsFalse", BuildUserMessage(message, "condition", conditionExpression));
            }
        }

        /// <summary>
        /// Tests whether the specified object is an instance of the expected type and throws an exception if the expected type is not in the inheritance hierarchy of the object.
        /// </summary>
        /// <param name="expected">The expected type of value.</param>
        /// <param name="value">The object the test expects to be of the specified type.</param>
        /// <param name="message">The message to include in the exception when value is not an instance of expected. The message is shown in test results.</param>
        /// <param name="valueExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="value"/> is <see langword="null"/> or <paramref name="expected"/> is not in the inheritance hierarchy of <paramref name="value"/>.</exception>
        public static void IsInstanceOfType(object value, Type expected, string message = "", [CallerArgumentExpression(nameof(value))] string valueExpression = "")
        {
            EnsureParameterIsNotNull(expected, "Assert.IsInstanceOfType", message, "value", valueExpression);

            if (value is not null && IsInstanceOfType(value.GetType(), expected))
            {
                return;
            }

            // ReSharper disable once MergeConditionalExpression
#pragma warning disable IDE0031 // IDE keeps suggesting I change this to value?.GetType() but since we don't have Nullable<T> this won't work in all cases.
            var actual = value is null ? null : value.GetType();
#pragma warning restore IDE0031

            HandleFail("Assert.IsInstanceOfType", $"Expected type:<{expected}>. Actual type:<{ReplaceNulls(actual)}>. {BuildUserMessage(message, "value", valueExpression)}");
        }

        /// <summary>
        /// Tests whether the specified object is not an instance of the wrong type and throws an exception if the specified type is in the inheritance hierarchy of the object.
        /// </summary>
        /// <param name="value">The object the test expects not to be of the specified type.</param>
        /// <param name="notExpected">The type that value should not be.</param>
        /// <param name="message">The message to include in the exception when value is an instance of notExpected. The message is shown in test results.</param>
        /// <param name="valueExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="value"/> is not <see langword="null"/> and <paramref name="notExpected"/> is in the inheritance hierarchy of <paramref name="value"/>.</exception>
        public static void IsNotInstanceOfType(object value, Type notExpected, string message = "", [CallerArgumentExpression(nameof(value))] string valueExpression = "")
        {
            EnsureParameterIsNotNull(notExpected, "Assert.IsNotInstanceOfType", message, "value", valueExpression);

            if (value is null || !IsInstanceOfType(value.GetType(), notExpected))
            {
                return;
            }

            HandleFail("Assert.IsNotInstanceOfType", $"Wrong type:<{notExpected}>. Actual type:<{value.GetType()}>. {BuildUserMessage(message, "value", valueExpression)}");
        }

        /// <summary>
        /// Tests whether the specified object is non-null and throws an exception if it is null.
        /// </summary>
        /// <param name="value">The object the test expects not to be null.</param>
        /// <param name="message">The message to include in the exception when value is null. The message is shown in test results.</param>
        /// <param name="valueExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if value is null.</exception>
        public static void IsNotNull([NotNull] object value, string message = "", [CallerArgumentExpression(nameof(value))] string valueExpression = "")
        {
            if (value is not null)
            {
                return;
            }

            HandleFail("Assert.IsNotNull", BuildUserMessage(message, "value", valueExpression));
        }

        /// <summary>
        /// Tests whether the specified object is null and throws an exception if it is not.
        /// </summary>
        /// <param name="value">The object the test expects to be null.</param>
        /// <param name="message">The message to include in the exception when value is not null. The message is shown in test results.</param>
        /// <param name="valueExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if value is not null.</exception>
        public static void IsNull(object value, string message = "", [CallerArgumentExpression(nameof(value))] string valueExpression = "")
        {
            if (value is null)
            {
                return;
            }

            HandleFail("Assert.IsNull", BuildUserMessage(message, "value", valueExpression));
        }

        /// <summary>
        /// Tests whether the specified condition is true and throws an exception if the condition is false.
        /// </summary>
        /// <param name="condition">The condition the test expects to be true.</param>
        /// <param name="message">The message to include in the exception when condition is false. The message is shown in test results.</param>
        /// <param name="conditionExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if condition is <see langword="false"/>.</exception>
        public static void IsTrue(bool condition, string message = "", [CallerArgumentExpression(nameof(condition))] string conditionExpression = "")
        {
            if (!condition)
            {
                HandleFail("Assert.IsTrue", BuildUserMessage(message, "condition", conditionExpression));
            }
        }

        /// <summary>
        /// Call this method to indicate that a test should be skipped.
        /// </summary>
        /// <param name="message">The message to include in the exception when the test is skipped. The message is shown in test results.</param>
        /// <exception cref="SkipTestException">Thrown to indicate that a test should be skipped.</exception>
        [DoesNotReturn]
        public static void SkipTest(string message = null)
        {
            throw new SkipTestException(message);
        }

        /// <summary>
        /// Tests whether a string starts with another string.
        /// </summary>
        /// <param name="expected">The string that is expected to be found at the beginning of the <paramref name="value"/> string.</param>
        /// <param name="value">The string to check for the <paramref name="expected"/> string.</param>
        /// <param name="message">The message to include in the exception when the <paramref name="expected"/> string is not found at the beginning of the <paramref name="value"/> string. The message is shown in test results.</param>
        /// <param name="valueExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if the <paramref name="value"/> string does not start with the <paramref name="expected"/> string.</exception>
        public static void StartsWith(string expected, string value, string message = "", [CallerArgumentExpression(nameof(value))] string valueExpression = "")
        {
            EnsureParameterIsNotNull(expected, "Assert.StartsWith", message, "value", valueExpression);
            EnsureParameterIsNotNull(value, "Assert.StartsWith", message, "value", valueExpression);

            if (StartsWithOrdinal(value, expected))
            {
                return;
            }

            HandleFail("Assert.StartsWith", $"'{value}' does not start with '{expected}'. {BuildUserMessage(message, "value", valueExpression)}");
        }

        private static bool IsInstanceOfType(Type actual, Type expected)
        {
            if (actual == expected)
            {
                return true;
            }

            if (actual.IsSubclassOf(expected))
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

        private static bool ContainsOrdinal(string value, string search)
        {
            if (search.Length == 0)
            {
                return true;
            }

            if (search.Length > value.Length)
            {
                return false;
            }

            for (int i = 0; i <= value.Length - search.Length; i++)
            {
                int j = 0;
                for (; j < search.Length; j++)
                {
                    if (value[i + j] != search[j])
                    {
                        break;
                    }
                }

                if (j == search.Length)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool StartsWithOrdinal(string value, string prefix)
        {
            if (prefix.Length > value.Length)
            {
                return false;
            }

            for (int i = 0; i < prefix.Length; i++)
            {
                if (value[i] != prefix[i])
                {
                    return false;
                }
            }

            return true;
        }

        private static bool EndsWithOrdinal(string value, string suffix)
        {
            if (suffix.Length > value.Length)
            {
                return false;
            }

            int startIndex = value.Length - suffix.Length;
            for (int i = 0; i < suffix.Length; i++)
            {
                if (value[startIndex + i] != suffix[i])
                {
                    return false;
                }
            }

            return true;
        }

        private static bool EqualsOrdinal(string left, string right)
        {
            if (left == right)
            {
                return true;
            }

            if (left is null || right is null)
            {
                return false;
            }

            if (left.Length != right.Length)
            {
                return false;
            }

            for (int i = 0; i < left.Length; i++)
            {
                if (left[i] != right[i])
                {
                    return false;
                }
            }

            return true;
        }

        [DoesNotReturn]
        internal static void HandleFail(string assertion, string message)
        {
            var safeMessage = string.Empty;

            if (!string.IsNullOrEmpty(message))
            {
                safeMessage = ReplaceNulls(message);
            }

            throw new AssertFailedException($"{assertion} failed. {safeMessage}");
        }

        internal static string BuildUserMessage(string message, string firstName, string firstExpression, string secondName = null, string secondExpression = null)
        {
            string result = string.Empty;

            if (!string.IsNullOrEmpty(firstExpression))
            {
                result = $"'{firstName}' expression: '{firstExpression}'";

                if (!string.IsNullOrEmpty(secondExpression))
                {
                    result += $", '{secondName}' expression: '{secondExpression}'";
                }

                result += ". ";
            }
            else if (!string.IsNullOrEmpty(secondExpression))
            {
                result = $"'{secondName}' expression: '{secondExpression}'. ";
            }

            return result + (message is null ? string.Empty : ReplaceNulls(message));
        }

        internal static string ReplaceNulls(object input)
        {
            if (input == null)
            {
                return NullAsString;
            }

            string text = null;

            try
            {
                text = input.ToString();
            }
            catch (NotImplementedException)
            {
                // Move along
            }

            text ??= ObjectAsString;

            return ReplaceNullChars(text);
        }

        internal static string ReplaceNullChars(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            var replacedString = string.Empty;

            for (var i = 0; i < input.Length; i++)
            {
                if (input[i] == '\0')
                {
                    replacedString += "\\0";
                }
                else
                {
                    replacedString += input[i];
                }
            }

            return replacedString;
        }
    }
}
