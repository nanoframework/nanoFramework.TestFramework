// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using nanoFramework.TestFramework;
using TestFrameworkShared;

namespace NFUnitTest
{
    [TestClass]
    public class OpenGenericClass<T>
    {
        [TestMethod]
        public void ShouldNotRun()
        {
            Assert.Fail("open generic class must not run");
        }
    }

    [TestClass]
    public class GenericMethodHolder
    {
        [TestMethod]
        public void RegularTest()
        {
        }

        [TestMethod]
        public void GenericMethod<T>()
        {
            Assert.Fail("generic method must not run");
        }
    }
}
