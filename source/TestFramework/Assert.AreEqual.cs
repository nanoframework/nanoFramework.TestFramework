// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using TestFrameworkShared;

namespace nanoFramework.TestFramework
{
    // ReSharper disable StringCompareIsCultureSpecific.1
    public sealed partial class Assert
    {
        /// <summary>
        /// Tests whether the specified values are equal and throws an exception if the two values are unequal. 
        /// </summary>
        /// <param name="expected">The first value to compare. This is the value the tests expects.</param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is not equal to <paramref name="expected"/>. The message is shown in test results.</param>
        /// <param name="expectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="expected"/> is not equal to <paramref name="actual"/>.</exception>
        public static void AreEqual(
            bool expected,
            bool actual,
            string message = "",
            [CallerArgumentExpression(nameof(expected))] string expectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (!Equals(expected, actual))
            {
                HandleAreEqualFail(expected, actual, message, expectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are equal and throws an exception if the two values are unequal. 
        /// </summary>
        /// <param name="expected">The first value to compare. This is the value the tests expects.</param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is not equal to <paramref name="expected"/>. The message is shown in test results.</param>
        /// <param name="expectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="expected"/> is not equal to <paramref name="actual"/>.</exception>
        public static void AreEqual(
            byte expected,
            byte actual,
            string message = "",
            [CallerArgumentExpression(nameof(expected))] string expectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (!Equals(expected, actual))
            {
                HandleAreEqualFail(expected, actual, message, expectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are equal and throws an exception if the two values are unequal. 
        /// </summary>
        /// <param name="expected">The first value to compare. This is the value the tests expects.</param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is not equal to <paramref name="expected"/>. The message is shown in test results.</param>
        /// <param name="expectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="expected"/> is not equal to <paramref name="actual"/>.</exception>
        public static void AreEqual(
            char expected,
            char actual,
            string message = "",
            [CallerArgumentExpression(nameof(expected))] string expectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (!Equals(expected, actual))
            {
                HandleAreEqualFail(expected, actual, message, expectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are equal and throws an exception if the two values are unequal. 
        /// </summary>
        /// <param name="expected">The first value to compare. This is the value the tests expects.</param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is not equal to <paramref name="expected"/>. The message is shown in test results.</param>
        /// <param name="expectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="expected"/> is not equal to <paramref name="actual"/>.</exception>
        public static void AreEqual(
            DateTime expected,
            DateTime actual,
            string message = "",
            [CallerArgumentExpression(nameof(expected))] string expectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (!Equals(expected, actual))
            {
                HandleAreEqualFail(expected, actual, message, expectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are equal and throws an exception if the two values are unequal. 
        /// </summary>
        /// <param name="expected">The first value to compare. This is the value the tests expects.</param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is not equal to <paramref name="expected"/>. The message is shown in test results.</param>
        /// <param name="expectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="expected"/> is not equal to <paramref name="actual"/>.</exception>
        public static void AreEqual(
            double expected,
            double actual,
            string message = "",
            [CallerArgumentExpression(nameof(expected))] string expectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (!Equals(expected, actual))
            {
                HandleAreEqualFail(expected, actual, message, expectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are equal and throws an exception if the two values are unequal. 
        /// </summary>
        /// <param name="expected">The first value to compare. This is the value the tests expects.</param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is not equal to <paramref name="expected"/>. The message is shown in test results.</param>
        /// <param name="expectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="expected"/> is not equal to <paramref name="actual"/>.</exception>
        public static void AreEqual(
            float expected,
            float actual,
            string message = "",
            [CallerArgumentExpression(nameof(expected))] string expectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (!Equals(expected, actual))
            {
                HandleAreEqualFail(expected, actual, message, expectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are equal and throws an exception if the two values are unequal. 
        /// </summary>
        /// <param name="expected">The first value to compare. This is the value the tests expects.</param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is not equal to <paramref name="expected"/>. The message is shown in test results.</param>
        /// <param name="expectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="expected"/> is not equal to <paramref name="actual"/>.</exception>
        public static void AreEqual(
            int expected,
            int actual,
            string message = "",
            [CallerArgumentExpression(nameof(expected))] string expectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (!Equals(expected, actual))
            {
                HandleAreEqualFail(expected, actual, message, expectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are equal and throws an exception if the two values are unequal. 
        /// </summary>
        /// <param name="expected">The first value to compare. This is the value the tests expects.</param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is not equal to <paramref name="expected"/>. The message is shown in test results.</param>
        /// <param name="expectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="expected"/> is not equal to <paramref name="actual"/>.</exception>
        public static void AreEqual(
            long expected,
            long actual,
            string message = "",
            [CallerArgumentExpression(nameof(expected))] string expectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (!Equals(expected, actual))
            {
                HandleAreEqualFail(expected, actual, message, expectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified objects are equal and throws an exception if the two objects are unequal. 
        /// </summary>
        /// <param name="expected">The first objects to compare. This is the objects the tests expects.</param>
        /// <param name="actual">The second objects to compare. This is the objects produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is not equal to <paramref name="expected"/>. The message is shown in test results.</param>
        /// <param name="expectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="expected"/> is not equal to <paramref name="actual"/>.</exception>
        public static void AreEqual(
            object expected,
            object actual,
            string message = "",
            [CallerArgumentExpression(nameof(expected))] string expectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (!Equals(expected, actual))
            {
                HandleAreEqualFail(expected, actual, message, expectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are equal and throws an exception if the two values are unequal. 
        /// </summary>
        /// <param name="expected">The first value to compare. This is the value the tests expects.</param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is not equal to <paramref name="expected"/>. The message is shown in test results.</param>
        /// <param name="expectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="expected"/> is not equal to <paramref name="actual"/>.</exception>
        public static void AreEqual(
            sbyte expected,
            sbyte actual,
            string message = "",
            [CallerArgumentExpression(nameof(expected))] string expectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (!Equals(expected, actual))
            {
                HandleAreEqualFail(expected, actual, message, expectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are equal and throws an exception if the two values are unequal. 
        /// </summary>
        /// <param name="expected">The first value to compare. This is the value the tests expects.</param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is not equal to <paramref name="expected"/>. The message is shown in test results.</param>
        /// <param name="expectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="expected"/> is not equal to <paramref name="actual"/>.</exception>
        public static void AreEqual(
            short expected,
            short actual,
            string message = "",
            [CallerArgumentExpression(nameof(expected))] string expectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (!Equals(expected, actual))
            {
                HandleAreEqualFail(expected, actual, message, expectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are equal and throws an exception if the two values are unequal. 
        /// </summary>
        /// <param name="expected">The first value to compare. This is the value the tests expects.</param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is not equal to <paramref name="expected"/>. The message is shown in test results.</param>
        /// <param name="expectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="expected"/> is not equal to <paramref name="actual"/>.</exception>
        public static void AreEqual(
            string expected,
            string actual,
            string message = "",
            [CallerArgumentExpression(nameof(expected))] string expectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (EqualsOrdinal(expected, actual))
            {
                return;
            }

            HandleAreEqualFail(expected, actual, message, expectedExpression, actualExpression);
        }

        /// <summary>
        /// Tests whether the specified values are equal and throws an exception if the two values are unequal. 
        /// </summary>
        /// <param name="expected">The first value to compare. This is the value the tests expects.</param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is not equal to <paramref name="expected"/>. The message is shown in test results.</param>
        /// <param name="expectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="expected"/> is not equal to <paramref name="actual"/>.</exception>
        public static void AreEqual(
            uint expected,
            uint actual,
            string message = "",
            [CallerArgumentExpression(nameof(expected))] string expectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (!Equals(expected, actual))
            {
                HandleAreEqualFail(expected, actual, message, expectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are equal and throws an exception if the two values are unequal. 
        /// </summary>
        /// <param name="expected">The first value to compare. This is the value the tests expects.</param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is not equal to <paramref name="expected"/>. The message is shown in test results.</param>
        /// <param name="expectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="expected"/> is not equal to <paramref name="actual"/>.</exception>
        public static void AreEqual(
            ulong expected,
            ulong actual,
            string message = "",
            [CallerArgumentExpression(nameof(expected))] string expectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (!Equals(expected, actual))
            {
                HandleAreEqualFail(expected, actual, message, expectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are equal and throws an exception if the two values are unequal. 
        /// </summary>
        /// <param name="expected">The first value to compare. This is the value the tests expects.</param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is not equal to <paramref name="expected"/>. The message is shown in test results.</param>
        /// <param name="expectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="expected"/> is not equal to <paramref name="actual"/>.</exception>
        public static void AreEqual(
            ushort expected,
            ushort actual,
            string message = "",
            [CallerArgumentExpression(nameof(expected))] string expectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (!Equals(expected, actual))
            {
                HandleAreEqualFail(expected, actual, message, expectedExpression, actualExpression);
            }
        }

        [DoesNotReturn]
        private static void HandleAreEqualFail(
            object expected,
            object actual,
            string message,
            string expectedExpression,
            string actualExpression)
        {
            HandleFail("Assert.AreEqual", $"Expected:<{ReplaceNulls(expected)}>. Actual:<{ReplaceNulls(actual)}>. {BuildUserMessage(message, "expected", expectedExpression, "actual", actualExpression)}");
        }
    }
}
