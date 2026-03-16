using NUnit.Framework;
using System;
using Lib.Batching.Streams;

namespace Lib.Batching.Tests
{
    public class ArrayTokenStreamTests
    {
        [Test]
        public void Constructor_NullTokens_ThrowsArgumentNullException()
        {
            //Act+Assert
            Assert.Throws<ArgumentNullException>(() => new ArrayTokenStream(null!));
        }

        [Test]
        public void GetTokens_ReturnsCorrectData()
        {
            //Arrange
            int[] data = { 1, 2, 3, 4, 5 };
            //Act
            var stream = new ArrayTokenStream(data);
            //Assert
            Assert.That(stream.Length, Is.EqualTo(5));
            Assert.That(stream.GetTokens().ToArray(), Is.EqualTo(data));
        }
    }
}