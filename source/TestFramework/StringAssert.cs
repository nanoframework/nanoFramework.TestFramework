// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using TestFrameworkShared;

namespace nanoFramework.TestFramework
{
    /// <summary>
    /// A collection of helper classes to test various conditions associated with strings within unit tests.
    /// If the condition being tested is not met, an exception is thrown.
    /// </summary>
    public sealed class StringAssert
    {
        /// <summary>
        /// Tests whether a string contains the specified substring.
        /// </summary>
        /// <param name="value">The string expected to contain <paramref name="substring"/>.</param>
        /// <param name="substring">The string expected to be a substring of <paramref name="value"/>.</param>
        /// <param name="message">The message to include in the exception when <paramref name="substring"/> is not found.</param>
        /// <exception cref="AssertFailedException">Thrown if a string is null or the substring is not found.</exception>
        public static void Contains(
            string value,
            string substring,
            string message = "")
        {
            Assert.Contains(substring, value, message);
        }

        /// <summary>
        /// Tests whether a string starts with the specified substring.
        /// </summary>
        /// <param name="value">The string expected to start with <paramref name="substring"/>.</param>
        /// <param name="substring">The string expected to be a prefix of <paramref name="value"/>.</param>
        /// <param name="message">The message to include in the exception when the string does not start with <paramref name="substring"/>.</param>
        /// <exception cref="AssertFailedException">Thrown if a string is null or <paramref name="value"/> does not start with <paramref name="substring"/>.</exception>
        public static void StartsWith(
            string value,
            string substring,
            string message = "")
        {
            Assert.StartsWith(substring, value, message);
        }

        /// <summary>
        /// Tests whether a string ends with the specified substring.
        /// </summary>
        /// <param name="value">The string expected to end with <paramref name="substring"/>.</param>
        /// <param name="substring">The string expected to be a suffix of <paramref name="value"/>.</param>
        /// <param name="message">The message to include in the exception when the string does not end with <paramref name="substring"/>.</param>
        /// <exception cref="AssertFailedException">Thrown if a string is null or <paramref name="value"/> does not end with <paramref name="substring"/>.</exception>
        public static void EndsWith(string value, string substring, string message = "")
        {
            Assert.EndsWith(substring, value, message);
        }
    }
}
