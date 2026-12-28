// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using nanoFramework.TestFramework;
using TestFrameworkShared;

namespace NFUnitTest
{
    public abstract class GenericBaseTests<T>
    {
        protected abstract T Create();

        [TestMethod]
        public void InheritedFromGenericBase()
        {
            Assert.IsNotNull(Create());
        }
    }

    [TestClass]
    public class IntBaseTests : GenericBaseTests<int>
    {
        protected override int Create()
        {
            return 42;
        }
    }

    [TestClass]
    public class StringBaseTests : GenericBaseTests<string>
    {
        protected override string Create()
        {
            return "text";
        }

        [TestMethod]
        public void GenericHelperInTest()
        {
            Assert.AreEqual<string>("a", Echo("a"));
            Assert.AreEqual<int>(3, Echo(3));
        }

        private static T Echo<T>(T value)
        {
            return value;
        }
    }
}
