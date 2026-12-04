using System;
using UnityEngine;
namespace AstralPuzzles
{
    // Stable IDs keep saved marks attached to their puzzles when the map changes.
    public static class PuzzleProgress
    {
        private static readonly string[] ids = {
            "dial", "momentum", "elements", "mirrors", "memory", "riddles", "maze",
            "jeopardy", "catapult", "sudoku", "tower", "cipher", "constellations"
        };
        public static int Count => ids.Length;
        private static string Key(int index)
        {
            if(index < 0 || index >= ids.Length) throw new ArgumentOutOfRangeException(nameof(index));
            return "BuriedShards.Puzzle.v1." + ids[index];
        }
        public static void Load(bool[] marks)
        {
            if(marks == null || marks.Length != Count) throw new ArgumentException("One mark is required per puzzle.", nameof(marks));
            for(int i = 0; i < marks.Length; i++) marks[i] = PlayerPrefs.GetInt(Key(i), 0) == 1;
        }
        public static void MarkComplete(int index) { PlayerPrefs.SetInt(Key(index), 1); PlayerPrefs.Save(); }
        public static void Reset()
        {
            for(int i = 0; i < Count; i++) PlayerPrefs.DeleteKey(Key(i));
            PlayerPrefs.Save();
        }
    }
}
