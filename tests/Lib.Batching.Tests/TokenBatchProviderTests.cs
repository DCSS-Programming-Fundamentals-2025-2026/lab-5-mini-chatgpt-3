using NUnit.Framework;
using System;
using Lib.Batching.Streams;

namespace Lib.Batching.Tests
{
    [TestFixture]
    public class TokenBatchProviderTests
    {
        [Test]
        public void GetBatch_NormalFlow_ReturnsCorrectBatchDimensions()
        {
            //Arrange
            int[] data = { 10, 20, 30, 40, 50, 60, 70, 80 };
            var stream = new ArrayTokenStream(data);
            var provider = new TokenBatchProvider(stream);
            //Act
            var batch = provider.GetBatch(batchSize: 2, blockSize: 3, rng: new Random(42));
            //Assert
            Assert.That(batch.Contexts.Length, Is.EqualTo(2));
            Assert.That(batch.Contexts[0].Length, Is.EqualTo(3));
            Assert.That(batch.Targets.Length, Is.EqualTo(2));
        }

        [Test]
        public void GetBatch_Determinism_SameSeedReturnsSameBatch()
        {
            //Arrange
            int[] data = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            var stream = new ArrayTokenStream(data);
            var provider = new TokenBatchProvider(stream);
            //Act
            var batch1 = provider.GetBatch(2, 3, new Random(123));
            var batch2 = provider.GetBatch(2, 3, new Random(123));
            //Assert
            Assert.That(batch1.Targets, Is.EqualTo(batch2.Targets));
            Assert.That(batch1.Contexts, Is.EqualTo(batch2.Contexts));
        }

        [Test]
        public void GetBatch_MinimumPossibleStream_ReturnsValidBatch()
        {
            //Arrange
            int[] data = { 100, 200 };
            var stream = new ArrayTokenStream(data);
            var provider = new TokenBatchProvider(stream);
            //Act
            var batch = provider.GetBatch(batchSize: 1, blockSize: 5, rng: null);
            //Assert
            Assert.That(batch.Contexts.Length, Is.EqualTo(1));
            Assert.That(batch.Contexts[0].Length, Is.EqualTo(1));
            Assert.That(batch.Contexts[0][0], Is.EqualTo(100));
            Assert.That(batch.Targets[0], Is.EqualTo(200));
        }

        [Test]
        public void GetBatch_NoSeed_ReturnsDifferentResults()
        {
            //Arrange
            int[] data = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            var stream = new ArrayTokenStream(data);
            var provider = new TokenBatchProvider(stream);
            //Act
            var batch1 = provider.GetBatch(5, 2, null);
            System.Threading.Thread.Sleep(10);
            var batch2 = provider.GetBatch(5, 2, null);
            //Assert
            Assert.That(batch1.Targets, Is.Not.EqualTo(batch2.Targets));
        }
    }
}