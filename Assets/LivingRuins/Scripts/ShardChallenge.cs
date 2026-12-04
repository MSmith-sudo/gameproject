using BuriedShardsRetro;

namespace BuriedShardsAdventure
{
    // The run stays in memory while an arcade scene hosts one assigned puzzle.
    public static class ShardChallenge
    {
        public static bool Active { get; private set; }
        public static int Shard { get; private set; }
        public static int Puzzle { get; private set; }
        public static string LevelScene { get; private set; }
        public static bool Complete => Active && AdventureSession.Current != null && AdventureSession.Current.ShardsSolved[Shard];
        public static void Begin(int shard, string levelScene)
        {
            var run = AdventureSession.Current;
            if (run.PuzzleAssignments[shard] < 0)
            {
                var choice = AdaptivePuzzleSelector.Choose(run.Stats, run.PuzzleAssignments, shard);
                run.PuzzleAssignments[shard] = choice.Index; run.AssignmentReasons[shard] = choice.Explanation;
            }
            Active = true; Shard = shard; Puzzle = run.PuzzleAssignments[shard]; LevelScene = levelScene;
        }
        public static void PuzzleWon(int index)
        {
            if (Active && index == Puzzle && AdventureSession.Current != null) AdventureSession.Current.SolveShard(Shard);
        }
        public static void ReturnToLevel() { RetroSceneFlow.Get().Go(LevelScene, out _); }
        public static void Clear() { Active = false; Shard = Puzzle = -1; LevelScene = null; }
    }
}
