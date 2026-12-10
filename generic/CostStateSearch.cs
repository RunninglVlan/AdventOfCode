class CostStateSearch<T>(CostStateSearch<T>.IGame game) where T : IEquatable<T> {
    readonly PriorityQueue<T, int> queue = new();
    readonly Dictionary<T, int> visited = [];

    /// Dijkstra
    public bool TryFind(T start, out (T value, int cost) end) {
        end = default;
        queue.Clear();
        queue.Enqueue(start, 0);
        visited.Clear();
        visited.Add(start, 0);
        while (queue.TryDequeue(out var current, out int currentCost)) {
            if (game.HasReachedEnd(current)) {
                end = (current, currentCost);
                return true;
            }
            foreach ((var next, int cost) in game.Next(current)) {
                int newCost = currentCost + cost;
                if (newCost >= visited.GetValueOrDefault(next, int.MaxValue)) {
                    continue;
                }
                queue.Enqueue(next, newCost);
                visited[next] = newCost;
            }
        }
        return false;
    }

    public interface IGame {
        bool HasReachedEnd(T state);
        IEnumerable<(T, int cost)> Next(T current);
    }
}
