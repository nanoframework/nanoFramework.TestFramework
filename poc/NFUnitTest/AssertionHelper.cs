// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using nanoFramework.TestFramework;
using TestFrameworkShared;

namespace NFUnitTest
{
    internal static class AssertionHelper
    {
        internal static void ExpectFailure(Action action, string expectedMessage)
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
    }
}
