using System.Numerics;

readonly record struct Point(int X, int Y) :
        ISubtractionOperators<Point, Point, Point>,
        IMultiplyOperators<Point, Point, Point>, IDivisionOperators<Point, Point, Point>,
        IEqualityOperators<Point, Point, bool> {
    public static readonly Point ZERO = new(0, 0);
    public static readonly Point UP = new(0, 1);
    static readonly Point DOWN = new(0, -1);
    static readonly Point LEFT = new(-1, 0);
    public static readonly Point RIGHT = new(1, 0);
    static readonly Point TOP_LEFT = new(-1, 1);
    public static readonly Point ONE = new(1, 1);
    static readonly Point BOTTOM_LEFT = new(-1, -1);
    static readonly Point BOTTOM_RIGHT = new(1, -1);

    public static Point[] Directions8 { get; } = [
        RIGHT, LEFT, UP, DOWN,
        ONE, TOP_LEFT, BOTTOM_RIGHT, BOTTOM_LEFT
    ];

    public static Point Parse(string point) {
        string[] data = point.Split(',');
        string x = data.First();
        string y = data.Last();
        return new Point(int.Parse(x), int.Parse(y));
    }

    public Point TurnLeft() => new(-Y, X);
    public Point TurnRight() => new(Y, -X);

    public bool InBounds(int width, int? height = null) {
        return X >= 0 && X < width && Y >= 0 && Y < (height ?? width);
    }

    public static int ManhattanDistance(Point a, Point b) {
        return Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
    }

    public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);
    public static Point operator -(Point a, Point b) => new(a.X - b.X, a.Y - b.Y);
    public static Point operator *(Point a, Point b) => new(a.X * b.X, a.Y * b.Y);
    public static Point operator /(Point a, Point b) => new(a.X / b.X, a.Y / b.Y);
    public static Point operator *(Point a, int value) => new(a.X * value, a.Y * value);
    public static Point operator /(Point a, int value) => new(a.X / value, a.Y / value);

    public override string ToString() => $"{X},{Y}";
}

static class Screen {
    public static readonly Point UP = new(0, -1);
    public static readonly Point DOWN = new(0, 1);
    public static readonly Point LEFT = new(-1, 0);
    public static readonly Point RIGHT = new(1, 0);

    public static Point[] Directions4 { get; } = [
        RIGHT, LEFT, UP, DOWN
    ];

    public static Point TurnRight(Point point) => new(-point.Y, point.X);

    public static Point ParseDirection(char direction, bool arrows = true) => arrows
            ? ParseArrowDirection(direction)
            : ParseLetterDirection(direction);

    static Point ParseArrowDirection(char direction) => direction switch {
        '>' => RIGHT,
        '<' => LEFT,
        '^' => UP,
        'v' => DOWN,
        _ => throw new ArgumentOutOfRangeException(nameof(direction), $"Unexpected: {direction}")
    };

    static Point ParseLetterDirection(char direction) => direction switch {
        'R' => RIGHT,
        'L' => LEFT,
        'U' => UP,
        'D' => DOWN,
        _ => throw new ArgumentOutOfRangeException(nameof(direction), $"Unexpected: {direction}")
    };
}
