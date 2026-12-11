static class StringExtensions {
    extension(string value) {
        public int ToInt() => int.Parse(value);
        public long ToLong() => long.Parse(value);
    }
}
