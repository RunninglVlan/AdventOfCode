using System.Numerics;

static class Gauss<T> where T : ISubtractionOperators<T, T, T>,
        IMultiplyOperators<T, T, T>, IDivisionOperators<T, T, T>,
        IEqualityOperators<T, T, bool> {
    /// Gaussian elimination
    public static void Eliminate(T[,] matrix) {
        int width = matrix.GetLength(0);
        int height = matrix.GetLength(1);
        for (int x = 0, y = 0; x < width && y < height; x++, y++) {
            if (matrix[x, y] == default) {
                Swap2Rows(x, y);
            }
            for (int yBelow = y + 1; yBelow < height; yBelow++) {
                if (matrix[x, yBelow] != default) {
                    SubtractMultipleOfRow(x, yBelow);
                }
            }
        }
        return;

        void Swap2Rows(int pivotX, int pivotY) {
            if (!TryFindRow(matrix, pivotX, pivotY, +1, out int y)) {
                return;
            }
            for (var x = 0; x < width; x++) {
                (matrix[x, pivotY], matrix[x, y]) = (matrix[x, y], matrix[x, pivotY]);
            }
        }

        void SubtractMultipleOfRow(int pivotX, int cellY) {
            TryFindRow(matrix, pivotX, cellY, -1, out int y);
            var multiple = matrix[pivotX, cellY] / matrix[pivotX, y];
            for (var x = 0; x < width; x++) {
                matrix[x, cellY] -= matrix[x, y] * multiple;
            }
        }
    }

    static bool TryFindRow(T[,] matrix, int x, int y, int direction, out int row) {
        int height = matrix.GetLength(1);
        row = y + direction;
        while (row < height && matrix[x, row] == default) {
            row += direction;
        }
        return row < height;
    }
}
