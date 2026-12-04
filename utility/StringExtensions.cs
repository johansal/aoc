namespace aoc.utility;

public static class StringExtensions
{
    extension(string str)
    {
        /// <summary>
        /// Repeats the string until it reaches the specified length.
        /// </summary>
        /// <param name="length">The length to which the string should be repeated.</param>
        /// <returns>The repeated string truncated to the specified length.</returns>
        /// <exception cref="ArgumentException">Thrown when the string is null or empty.</exception>
        public string Repeat(int length)
        {
            if(string.IsNullOrEmpty(str))
                throw new ArgumentException("String cannot be null or empty.", nameof(str));
            var times = (length + str.Length - 1) / str.Length;
            return string.Concat(Enumerable.Repeat(str, times))[..length];
        }

    }
}