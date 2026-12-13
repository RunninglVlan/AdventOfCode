class CostBeamSearch<T>(CostBeamSearch<T>.IGame game, int beamWidth = 10) where T : IEquatable<T> {
    readonly List<(T state, int cost)> currentLevel = [];
    readonly PriorityQueue<T, int> nextLevel = new();
    readonly HashSet<T> visited = [];

    public bool TryFind(T start, int levels, out T end) {
        end = default!;
        currentLevel.Clear();
        currentLevel.Add((start, 0));
        for (var level = 0; level < levels; level++) {
            nextLevel.Clear();
            visited.Clear();
            foreach (var current in currentLevel) {
                if (game.HasReachedEnd(current.state)) {
                    end = current.state;
                    return true;
                }
                foreach ((var next, int cost) in game.Next(current.state, level)) {
                    nextLevel.Enqueue(next, current.cost + cost);
                }
            }
            currentLevel.Clear();
            while (nextLevel.TryDequeue(out var state, out int cost) && currentLevel.Count < beamWidth) {
                if (!visited.Add(state)) {
                    continue;
                }
                currentLevel.Add((state, cost));
            }
            if (currentLevel.Count == 0) {
                break;
            }
        }
        return false;
    }

    public interface IGame {
        bool HasReachedEnd(T state);
        IEnumerable<(T, int cost)> Next(T current, int level);
    }
}
