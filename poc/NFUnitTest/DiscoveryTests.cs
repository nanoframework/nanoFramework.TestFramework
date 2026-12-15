// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using nanoFramework.TestFramework;

namespace NFUnitTest
{
    /// <summary>
    /// An attribute that is not part of the test framework.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class MarkerAttribute : Attribute
    {
    }

    /// <summary>
    /// Other attributes on a test method must not change the numbering of the tests.
    /// </summary>
    [TestClass]
    public class TestWithExtraAttributes
    {
        [Marker]
        [TestMethod]
        public void MarkerBeforeTestMethod()
        {
            Assert.IsTrue(true);
        }

        [TestMethod]
        [Marker]
        public void MarkerAfterTestMethod()
        {
            Assert.IsTrue(true);
        }

        [Marker]
        [DataRow(1)]
        [DataRow(2)]
        public void MarkersAmongDataRows(int value)
        {
            Assert.IsTrue(value > 0);
        }
    }

    /// <summary>
    /// Base class without [TestClass]: its tests belong to the classes that derive from it.
    /// </summary>
    public abstract class BaseTests
    {
        [TestMethod]
        public void InheritedTest()
        {
            Assert.IsTrue(true);
        }

        [TestMethod]
        [DataRow("one")]
        [DataRow("two")]
        public void InheritedDataRowTest(string value)
        {
            Assert.IsNotNull(value);
        }
    }

    [TestClass]
    public class InheritingTests : BaseTests
    {
        [TestMethod]
        public void OwnTest()
        {
            Assert.IsTrue(true);
        }
    }

    [TestClass]
    public class OtherInheritingTests : BaseTests
    {
    }

    /// <summary>
    /// A test class declared inside another class.
    /// </summary>
    public class OuterClass
    {
        [TestClass]
        public class NestedTests
        {
            [TestMethod]
            public void NestedTest()
            {
                Assert.IsTrue(true);
            }
        }
    }
}
