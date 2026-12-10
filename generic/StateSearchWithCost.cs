class StateSearchWithCost<T>(IGameWithCost<T> game) where T : IEquatable<T> {
    readonly PriorityQueue<T, int> queue = new();
    readonly Dictionary<T, int> visited = [];

    /// Dijkstra
    public bool TryFind(T start, out (T value, int cost) end) {
        end = default!;
        queue.Clear();
        queue.Enqueue(start, 0);
        visited.Clear();
        visited.Add(start, 0);
        while (queue.TryDequeue(out var current, out int currentCost)) {
            if (game.HasReachedEnd(current)) {
                end = (current, currentCost);
                return true;
            }
            foreach ((var next, int cost) in game.NextWithCost(current)) {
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
}

interface IGameWithCost<TState> {
    bool HasReachedEnd(TState state);
    IEnumerable<(TState, int cost)> NextWithCost(TState current);
}
