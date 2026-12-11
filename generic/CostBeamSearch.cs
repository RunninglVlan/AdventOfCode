class CostBeamSearch<T>(CostBeamSearch<T>.IGame game, int beamWidth = 10) where T : IEquatable<T> {
    readonly List<T> currentLevel = [];
    readonly PriorityQueue<T, int> nextLevel = new();
    readonly HashSet<T> visited = [];

    public bool TryFind(T start, int levels, out T end) {
        end = default!;
        currentLevel.Add(start);
        for (var level = 0; level < levels; level++) {
            nextLevel.Clear();
            visited.Clear();
            foreach (var current in currentLevel) {
                if (game.HasReachedEnd(current)) {
                    end = current;
                    return true;
                }
                foreach ((var next, int cost) in game.Next(current, level)) {
                    nextLevel.Enqueue(next, cost);
                }
            }
            currentLevel.Clear();
            while (nextLevel.TryDequeue(out var state, out int _) && currentLevel.Count < beamWidth) {
                if (!visited.Add(state)) {
                    continue;
                }
                currentLevel.Add(state);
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
