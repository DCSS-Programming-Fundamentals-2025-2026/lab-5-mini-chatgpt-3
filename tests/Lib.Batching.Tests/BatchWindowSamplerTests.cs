using NUnit.Framework;
using System;
using Lib.Batching.Sampling;

namespace Lib.Batching.Tests
{
    public class BatchWindowSamplerTests
    {
        [Test]
        public void GetRandomStartIndex_TooFewTokens_ThrowsException()
        {
            //Arrange
            var rng = new Random();
            //Act+Assert
            Assert.Throws<InvalidOperationException>(() => BatchWindowSampler.GetRandomStartIndex(1, 5, rng));
        }

        [Test]
        public void GetRandomStartIndex_ShortStream_ReturnsZero()
        {
            //Arrange
            var rng = new Random();
            //Act
            int index = BatchWindowSampler.GetRandomStartIndex(totalTokens: 5, blockSize: 8, rng);
            //Assert
            Assert.That(index, Is.EqualTo(0));
        }
    }
}