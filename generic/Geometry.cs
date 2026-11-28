readonly record struct Point(int X, int Y) {
    public static readonly Point ZERO = new(0, 0);

    public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);
}

static class Screen {
    static readonly Point UP = new(0, -1);
    static readonly Point DOWN = new(0, 1);
    static readonly Point LEFT = new(-1, 0);
    static readonly Point RIGHT = new(1, 0);

    public static Point ParseDirection(char direction) => direction switch {
        '>' => RIGHT,
        '<' => LEFT,
        '^' => UP,
        'v' => DOWN,
        _ => throw new ArgumentOutOfRangeException(nameof(direction), $"Unexpected: {direction}")
    };
}
