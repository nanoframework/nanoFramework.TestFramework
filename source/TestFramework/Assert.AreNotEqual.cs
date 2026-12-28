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
        /// Tests whether the specified values are unequal and throws an exception if the two values are equal. 
        /// </summary>
        /// <param name="notExpected">The first value to compare. This is the value the test expects not to match <paramref name="actual"/></param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is equal to <paramref name="notExpected"/>. The message is shown in test results.</param>
        /// <param name="notExpectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="notExpected"/> is equal <paramref name="actual"/>.</exception>
        public static void AreNotEqual(
            bool notExpected,
            bool actual,
            string message = "",
            [CallerArgumentExpression(nameof(notExpected))] string notExpectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (Equals(notExpected, actual))
            {
                HandleAreNotEqualFail(notExpected, actual, message, notExpectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are unequal and throws an exception if the two values are equal. 
        /// </summary>
        /// <param name="notExpected">The first value to compare. This is the value the test expects not to match <paramref name="actual"/></param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is equal to <paramref name="notExpected"/>. The message is shown in test results.</param>
        /// <param name="notExpectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="notExpected"/> is equal <paramref name="actual"/>.</exception>
        public static void AreNotEqual(
            byte notExpected,
            byte actual,
            string message = "",
            [CallerArgumentExpression(nameof(notExpected))] string notExpectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (Equals(notExpected, actual))
            {
                HandleAreNotEqualFail(notExpected, actual, message, notExpectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are unequal and throws an exception if the two values are equal. 
        /// </summary>
        /// <param name="notExpected">The first value to compare. This is the value the test expects not to match <paramref name="actual"/></param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is equal to <paramref name="notExpected"/>. The message is shown in test results.</param>
        /// <param name="notExpectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="notExpected"/> is equal <paramref name="actual"/>.</exception>
        public static void AreNotEqual(
            char notExpected,
            char actual,
            string message = "",
            [CallerArgumentExpression(nameof(notExpected))] string notExpectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (Equals(notExpected, actual))
            {
                HandleAreNotEqualFail(notExpected, actual, message, notExpectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are unequal and throws an exception if the two values are equal. 
        /// </summary>
        /// <param name="notExpected">The first value to compare. This is the value the test expects not to match <paramref name="actual"/></param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is equal to <paramref name="notExpected"/>. The message is shown in test results.</param>
        /// <param name="notExpectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="notExpected"/> is equal <paramref name="actual"/>.</exception>
        public static void AreNotEqual(
            DateTime notExpected,
            DateTime actual,
            string message = "",
            [CallerArgumentExpression(nameof(notExpected))] string notExpectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (Equals(notExpected, actual))
            {
                HandleAreNotEqualFail(notExpected, actual, message, notExpectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are unequal and throws an exception if the two values are equal. 
        /// </summary>
        /// <param name="notExpected">The first value to compare. This is the value the test expects not to match <paramref name="actual"/></param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is equal to <paramref name="notExpected"/>. The message is shown in test results.</param>
        /// <param name="notExpectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="notExpected"/> is equal <paramref name="actual"/>.</exception>
        public static void AreNotEqual(
            double notExpected,
            double actual,
            string message = "",
            [CallerArgumentExpression(nameof(notExpected))] string notExpectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (Equals(notExpected, actual))
            {
                HandleAreNotEqualFail(notExpected, actual, message, notExpectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are unequal and throws an exception if the two values are equal. 
        /// </summary>
        /// <param name="notExpected">The first value to compare. This is the value the test expects not to match <paramref name="actual"/></param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is equal to <paramref name="notExpected"/>. The message is shown in test results.</param>
        /// <param name="notExpectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="notExpected"/> is equal <paramref name="actual"/>.</exception>
        public static void AreNotEqual(
            float notExpected,
            float actual,
            string message = "",
            [CallerArgumentExpression(nameof(notExpected))] string notExpectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (Equals(notExpected, actual))
            {
                HandleAreNotEqualFail(notExpected, actual, message, notExpectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are unequal and throws an exception if the two values are equal. 
        /// </summary>
        /// <param name="notExpected">The first value to compare. This is the value the test expects not to match <paramref name="actual"/></param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is equal to <paramref name="notExpected"/>. The message is shown in test results.</param>
        /// <param name="notExpectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="notExpected"/> is equal <paramref name="actual"/>.</exception>
        public static void AreNotEqual(
            long notExpected,
            long actual,
            string message = "",
            [CallerArgumentExpression(nameof(notExpected))] string notExpectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (Equals(notExpected, actual))
            {
                HandleAreNotEqualFail(notExpected, actual, message, notExpectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are unequal and throws an exception if the two values are equal. 
        /// </summary>
        /// <param name="notExpected">The first value to compare. This is the value the test expects not to match <paramref name="actual"/></param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is equal to <paramref name="notExpected"/>. The message is shown in test results.</param>
        /// <param name="notExpectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="notExpected"/> is equal <paramref name="actual"/>.</exception>
        public static void AreNotEqual(
            int notExpected,
            int actual,
            string message = "",
            [CallerArgumentExpression(nameof(notExpected))] string notExpectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (Equals(notExpected, actual))
            {
                HandleAreNotEqualFail(notExpected, actual, message, notExpectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified object are unequal and throws an exception if the two object are equal. 
        /// </summary>
        /// <param name="notExpected">The first object to compare. This is the object the tests expects.</param>
        /// <param name="actual">The second object to compare. This is the object produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is equal to <paramref name="notExpected"/>. The message is shown in test results.</param>
        /// <param name="notExpectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="notExpected"/> is equal to <paramref name="actual"/>.</exception>
        public static void AreNotEqual(
            object notExpected,
            object actual,
            string message = "",
            [CallerArgumentExpression(nameof(notExpected))] string notExpectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (Equals(notExpected, actual))
            {
                HandleAreNotEqualFail(notExpected, actual, message, notExpectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are unequal and throws an exception if the two values are equal. 
        /// </summary>
        /// <param name="notExpected">The first value to compare. This is the value the test expects not to match <paramref name="actual"/></param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is equal to <paramref name="notExpected"/>. The message is shown in test results.</param>
        /// <param name="notExpectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="notExpected"/> is equal <paramref name="actual"/>.</exception>
        public static void AreNotEqual(
            sbyte notExpected,
            sbyte actual,
            string message = "",
            [CallerArgumentExpression(nameof(notExpected))] string notExpectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (Equals(notExpected, actual))
            {
                HandleAreNotEqualFail(notExpected, actual, message, notExpectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are unequal and throws an exception if the two values are equal. 
        /// </summary>
        /// <param name="notExpected">The first value to compare. This is the value the test expects not to match <paramref name="actual"/></param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is equal to <paramref name="notExpected"/>. The message is shown in test results.</param>
        /// <param name="notExpectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="notExpected"/> is equal <paramref name="actual"/>.</exception>
        public static void AreNotEqual(
            short notExpected,
            short actual,
            string message = "",
            [CallerArgumentExpression(nameof(notExpected))] string notExpectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (Equals(notExpected, actual))
            {
                HandleAreNotEqualFail(notExpected, actual, message, notExpectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are unequal and throws an exception if the two values are equal. 
        /// </summary>
        /// <param name="notExpected">The first value to compare. This is the value the test expects not to match <paramref name="actual"/></param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is equal to <paramref name="notExpected"/>. The message is shown in test results.</param>
        /// <param name="notExpectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="notExpected"/> is equal <paramref name="actual"/>.</exception>
        public static void AreNotEqual(
            string notExpected,
            string actual,
            string message = "",
            [CallerArgumentExpression(nameof(notExpected))] string notExpectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (EqualsOrdinal(notExpected, actual))
            {
                HandleAreNotEqualFail(notExpected, actual, message, notExpectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are unequal and throws an exception if the two values are equal. 
        /// </summary>
        /// <param name="notExpected">The first value to compare. This is the value the test expects not to match <paramref name="actual"/></param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is equal to <paramref name="notExpected"/>. The message is shown in test results.</param>
        /// <param name="notExpectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="notExpected"/> is equal <paramref name="actual"/>.</exception>
        public static void AreNotEqual(
            uint notExpected,
            uint actual,
            string message = "",
            [CallerArgumentExpression(nameof(notExpected))] string notExpectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (Equals(notExpected, actual))
            {
                HandleAreNotEqualFail(notExpected, actual, message, notExpectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are unequal and throws an exception if the two values are equal. 
        /// </summary>
        /// <param name="notExpected">The first value to compare. This is the value the test expects not to match <paramref name="actual"/></param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is equal to <paramref name="notExpected"/>. The message is shown in test results.</param>
        /// <param name="notExpectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="notExpected"/> is equal <paramref name="actual"/>.</exception>
        public static void AreNotEqual(
            ulong notExpected,
            ulong actual,
            string message = "",
            [CallerArgumentExpression(nameof(notExpected))] string notExpectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (Equals(notExpected, actual))
            {
                HandleAreNotEqualFail(notExpected, actual, message, notExpectedExpression, actualExpression);
            }
        }

        /// <summary>
        /// Tests whether the specified values are unequal and throws an exception if the two values are equal. 
        /// </summary>
        /// <param name="notExpected">The first value to compare. This is the value the test expects not to match <paramref name="actual"/></param>
        /// <param name="actual">The second value to compare. This is the value produced by the code under test.</param>
        /// <param name="message"> The message to include in the exception when <paramref name="actual"/> is equal to <paramref name="notExpected"/>. The message is shown in test results.</param>
        /// <param name="notExpectedExpression">Filled in by the compiler.</param>
        /// <param name="actualExpression">Filled in by the compiler.</param>
        /// <exception cref="AssertFailedException">Thrown if <paramref name="notExpected"/> is equal <paramref name="actual"/>.</exception>
        public static void AreNotEqual(
            ushort notExpected,
            ushort actual,
            string message = "",
            [CallerArgumentExpression(nameof(notExpected))] string notExpectedExpression = "",
            [CallerArgumentExpression(nameof(actual))] string actualExpression = "")
        {
            if (Equals(notExpected, actual))
            {
                HandleAreNotEqualFail(notExpected, actual, message, notExpectedExpression, actualExpression);
            }
        }

        [DoesNotReturn]
        private static void HandleAreNotEqualFail(
            object notExpected,
            object actual,
            string message,
            string notExpectedExpression,
            string actualExpression)
        {
            HandleFail("Assert.AreNotEqual", $"Expected any value except:<{ReplaceNulls(notExpected)}>. Actual:<{ReplaceNulls(actual)}>. {BuildUserMessage(message, "notExpected", notExpectedExpression, "actual", actualExpression)}");
        }
    }
}
