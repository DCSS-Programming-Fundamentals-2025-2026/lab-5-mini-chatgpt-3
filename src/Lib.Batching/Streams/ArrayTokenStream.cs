using System;

namespace Lib.Batching.Streams
{
    public class ArrayTokenStream : ITokenStream
    {
        private readonly int[] _tokens;

        public ArrayTokenStream(int[] tokens)
        {
            if (tokens == null)
            {
                throw new ArgumentNullException(nameof(tokens));
            }
            _tokens = tokens;
        }

        public int Length => _tokens.Length;

        public ReadOnlySpan<int> GetTokens() => _tokens.AsSpan();
    }
}