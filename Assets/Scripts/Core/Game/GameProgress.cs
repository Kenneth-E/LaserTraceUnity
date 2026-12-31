using System;
using System.Collections.Generic;

namespace LaserTrace.Core
{
    /// <summary>Level-select layout and unlock constants from the original app.</summary>
    public sealed class ProgressRules
    {
        public const int DefaultInitialHighestUnlockedLevel = 5;

        /// <summary>Levels are shown in sets of this many.</summary>
        public int LevelsPerSet = 5;
        /// <summary>Stars needed across a set to unlock the next set.</summary>
        public int StarsRequiredPerSet = 10;
    }

    /// <summary>What changed when a level run was recorded.</summary>
    public sealed class LevelCompletion
    {
        public LevelResult Result { get; private set; }
        public bool IsNewBestScore { get; private set; }
        /// <summary>True when this run beat the previous best star rating.</summary>
        public bool IsNewBestStars { get; private set; }
        public int BestScore { get; private set; }
        public int BestStars { get; private set; }
        /// <summary>The level this run newly unlocked, or 0 if nothing new was unlocked.</summary>
        public int NewlyUnlockedLevel { get; private set; }

        public LevelCompletion(LevelResult result, bool isNewBestScore, bool isNewBestStars, int bestScore, int bestStars, int newlyUnlockedLevel)
        {
            Result = result;
            IsNewBestScore = isNewBestScore;
            IsNewBestStars = isNewBestStars;
            BestScore = bestScore;
            BestStars = bestStars;
            NewlyUnlockedLevel = newlyUnlockedLevel;
        }
    }

    /// <summary>
    /// Campaign progression: best scores, stars, which levels/sets are unlocked, challenge high score.
    ///
    /// Unlock rules (unchanged from the original): the first set is open from the start; later sets open once
    /// the previous set holds enough stars; inside an open set the first level is always playable and every other
    /// level needs <c>level &lt;= HighestUnlockedLevel</c>, which advances by one each time you finish that level.
    /// </summary>
    public sealed class GameProgress
    {
        private readonly LevelCatalog _catalog;
        private readonly IProgressStore _store;
        private readonly ProgressRules _rules;

        public ProgressData Data { get; private set; }

        public GameProgress(LevelCatalog catalog, IProgressStore store = null, ProgressRules rules = null)
        {
            if (catalog == null) throw new ArgumentNullException("catalog");
            _catalog = catalog;
            _store = store ?? new InMemoryProgressStore();
            _rules = rules ?? new ProgressRules();
            if (_rules.LevelsPerSet < 1) throw new ArgumentException("LevelsPerSet must be at least 1", "rules");

            Data = _store.Load();
            if (Data.HighestUnlockedLevel < ProgressRules.DefaultInitialHighestUnlockedLevel)
                Data.HighestUnlockedLevel = ProgressRules.DefaultInitialHighestUnlockedLevel;
        }

        public LevelCatalog Catalog { get { return _catalog; } }
        public ProgressRules Rules { get { return _rules; } }

        public int SetCount
        {
            get { return (_catalog.HighestLevelIndex + _rules.LevelsPerSet - 1) / _rules.LevelsPerSet; }
        }

        public bool UnlockAllLevels
        {
            get { return Data.UnlockAllLevels; }
            set
            {
                Data.UnlockAllLevels = value;
                Save();
            }
        }

        /// <summary>Zero-based set a level belongs to.</summary>
        public int SetOfLevel(int level)
        {
            return (level - 1) / _rules.LevelsPerSet;
        }

        /// <summary>Level numbers that exist in a set (zero-based set index).</summary>
        public List<int> LevelsInSet(int set)
        {
            var levels = new List<int>();
            int first = set * _rules.LevelsPerSet + 1;
            int last = Math.Min(first + _rules.LevelsPerSet - 1, _catalog.HighestLevelIndex);
            for (int level = first; level <= last; level++)
                if (_catalog.HasLevel(level)) levels.Add(level);
            return levels;
        }

        public int GetBestScore(int level)
        {
            LevelRecord rec;
            return Data.Levels.TryGetValue(level, out rec) ? rec.BestScore : 0;
        }

        public int GetStars(int level)
        {
            LevelRecord rec;
            if (!Data.Levels.TryGetValue(level, out rec) || !_catalog.HasLevel(level)) return 0;
            return ScoringRules.Stars(rec.BestCorrect, _catalog.GetLevel(level).SubLevels.Count);
        }

        public int GetStarsForSet(int set)
        {
            int total = 0;
            foreach (int level in LevelsInSet(set)) total += GetStars(level);
            return total;
        }

        public int MaxStarsForSet(int set)
        {
            return LevelsInSet(set).Count * 3;
        }

        public bool IsSetUnlocked(int set)
        {
            if (set < 0 || set >= SetCount) return false;
            if (Data.UnlockAllLevels || set == 0) return true;
            return GetStarsForSet(set - 1) >= _rules.StarsRequiredPerSet;
        }

        public bool IsLevelUnlocked(int level)
        {
            if (!_catalog.HasLevel(level)) return false;
            if (Data.UnlockAllLevels) return true;
            if (!IsSetUnlocked(SetOfLevel(level))) return false;
            bool firstInSet = (level - 1) % _rules.LevelsPerSet == 0;
            return firstInSet || level <= Data.HighestUnlockedLevel;
        }

        /// <summary>Stores the result of a finished level run (best score, best stars, unlock) and saves.</summary>
        public LevelCompletion RecordLevelCompleted(LevelResult result)
        {
            if (result == null) throw new ArgumentNullException("result");

            LevelRecord rec;
            bool hadRecord = Data.Levels.TryGetValue(result.Level, out rec);
            if (!hadRecord)
            {
                rec = new LevelRecord();
                Data.Levels[result.Level] = rec;
            }

            int total = _catalog.HasLevel(result.Level) ? _catalog.GetLevel(result.Level).SubLevels.Count : result.TotalSubLevels;
            int starsBefore = ScoringRules.Stars(rec.BestCorrect, total);

            bool newBestScore = !hadRecord || result.Score > rec.BestScore;
            if (result.Score > rec.BestScore) rec.BestScore = result.Score;
            if (result.CorrectAnswers > rec.BestCorrect) rec.BestCorrect = result.CorrectAnswers;

            int starsAfter = ScoringRules.Stars(rec.BestCorrect, total);

            int unlocked = 0;
            if (result.Level >= Data.HighestUnlockedLevel)
            {
                Data.HighestUnlockedLevel = result.Level + 1;
                unlocked = Data.HighestUnlockedLevel;
            }

            Save();
            return new LevelCompletion(result, newBestScore, starsAfter > starsBefore, rec.BestScore, starsAfter, unlocked);
        }

        /// <summary>Stores a challenge run; returns true if it set a new high score.</summary>
        public bool RecordChallengeResult(ChallengeResult result)
        {
            if (result == null) throw new ArgumentNullException("result");
            bool newHigh = result.Score > Data.ChallengeHighScore;
            if (newHigh) Data.ChallengeHighScore = result.Score;
            if (result.LevelReached > Data.ChallengeBestLevel) Data.ChallengeBestLevel = result.LevelReached;
            if (result.BestStreak > Data.ChallengeBestStreak) Data.ChallengeBestStreak = result.BestStreak;
            Save();
            return newHigh;
        }

        // ------------------------------------------------------------------ route it

        /// <summary>Route levels are shown in the same sets as the campaign.</summary>
        public int RouteSetCount
        {
            get { return (_catalog.RouteLevelCount + _rules.LevelsPerSet - 1) / _rules.LevelsPerSet; }
        }

        public List<int> RouteLevelsInSet(int set)
        {
            var levels = new List<int>();
            int first = set * _rules.LevelsPerSet + 1;
            int last = Math.Min(first + _rules.LevelsPerSet - 1, _catalog.RouteLevelCount);
            for (int level = first; level <= last; level++) levels.Add(level);
            return levels;
        }

        public int GetRouteStars(int level)
        {
            int stars;
            return Data.RouteStars.TryGetValue(level, out stars) ? stars : 0;
        }

        public int GetRouteStarsForSet(int set)
        {
            int total = 0;
            foreach (int level in RouteLevelsInSet(set)) total += GetRouteStars(level);
            return total;
        }

        /// <summary>Route level 1 is always open; each later one opens when the previous one has been solved.</summary>
        public bool IsRouteLevelUnlocked(int level)
        {
            if (!_catalog.HasRouteLevel(level)) return false;
            if (Data.UnlockAllLevels || level == 1) return true;
            return GetRouteStars(level - 1) > 0;
        }

        /// <summary>Saves the stars for a solved route level (keeping the best). Returns true if this improved the record.</summary>
        public bool RecordRouteResult(int level, int stars)
        {
            if (stars < 1) return false;
            stars = Math.Min(3, stars);
            bool improved = stars > GetRouteStars(level);
            if (improved) Data.RouteStars[level] = stars;
            Save();
            return improved;
        }

        // ------------------------------------------------------------------ deduce it

        /// <summary>Deduce-it levels are shown in the same sets of five as the campaign.</summary>
        public int HiddenSetCount
        {
            get { return (_catalog.HiddenLevelCount + _rules.LevelsPerSet - 1) / _rules.LevelsPerSet; }
        }

        public List<int> HiddenLevelsInSet(int set)
        {
            var levels = new List<int>();
            int first = set * _rules.LevelsPerSet + 1;
            int last = Math.Min(first + _rules.LevelsPerSet - 1, _catalog.HiddenLevelCount);
            for (int level = first; level <= last; level++) levels.Add(level);
            return levels;
        }

        public int GetHiddenStars(int level)
        {
            int stars;
            return Data.HiddenStars.TryGetValue(level, out stars) ? stars : 0;
        }

        public int GetHiddenStarsForSet(int set)
        {
            int total = 0;
            foreach (int level in HiddenLevelsInSet(set)) total += GetHiddenStars(level);
            return total;
        }

        /// <summary>Deduce-it level 1 is always open; each later one opens when the previous one has been solved.</summary>
        public bool IsHiddenLevelUnlocked(int level)
        {
            if (!_catalog.HasHiddenLevel(level)) return false;
            if (Data.UnlockAllLevels || level == 1) return true;
            return GetHiddenStars(level - 1) > 0;
        }

        /// <summary>Saves the stars for a solved deduce-it level (keeping the best). Returns true if this improved the record.</summary>
        public bool RecordHiddenResult(int level, int stars)
        {
            if (stars < 1) return false;
            stars = Math.Min(3, stars);
            bool improved = stars > GetHiddenStars(level);
            if (improved) Data.HiddenStars[level] = stars;
            Save();
            return improved;
        }

        // ------------------------------------------------------------------ story

        public bool HasStory { get { return Data.StoryStarted; } }

        public int StorySolvedCount { get { return Data.StorySolved.Count; } }

        /// <summary>The exit a Branch panel was last routed to, or -1 if it has no recorded choice.</summary>
        public int GetStoryChoice(string panelId)
        {
            int exit;
            return !string.IsNullOrEmpty(panelId) && Data.StoryChoices.TryGetValue(panelId, out exit) ? exit : -1;
        }

        public void SetStoryChoice(string panelId, int exit)
        {
            if (string.IsNullOrEmpty(panelId)) throw new ArgumentException("Panel id is required", "panelId");
            if (exit < 0) throw new ArgumentOutOfRangeException("exit", exit, "Exit index cannot be negative");
            Data.StoryStarted = true;
            Data.StoryChoices[panelId] = exit;
            Save();
        }

        /// <summary>Fewest tries/taps recorded for a panel, or 0 if none.</summary>
        public int GetStoryBest(string panelId)
        {
            int best;
            return !string.IsNullOrEmpty(panelId) && Data.StoryBest.TryGetValue(panelId, out best) ? best : 0;
        }

        /// <summary>Keeps the lowest effort (tries for Predict, taps for Route/Branch). Returns true if this improved the record.</summary>
        public bool RecordStoryBest(string panelId, int effort)
        {
            if (string.IsNullOrEmpty(panelId)) throw new ArgumentException("Panel id is required", "panelId");
            if (effort < 1) return false;
            int current = GetStoryBest(panelId);
            if (current != 0 && effort >= current) return false;
            Data.StoryBest[panelId] = effort;
            Save();
            return true;
        }

        public int FoundShardCount { get { return Data.StoryFound.Count; } }

        public bool HasFoundShard(string shardId)
        {
            return !string.IsNullOrEmpty(shardId) && Data.StoryFound.Contains(shardId);
        }

        /// <summary>Records a picked-up prism shard. Returns true if it was new.</summary>
        public bool FindStoryShard(string shardId)
        {
            if (string.IsNullOrEmpty(shardId)) throw new ArgumentException("Shard id is required", "shardId");
            if (!Data.StoryFound.Add(shardId)) return false;
            Data.StoryStarted = true;
            Save();
            return true;
        }

        public bool HasVisitedStoryRoom(string roomId)
        {
            return !string.IsNullOrEmpty(roomId) && Data.StoryVisited.Contains(roomId);
        }

        /// <summary>Marks a room as discovered. Returns true if it was new.</summary>
        public bool VisitStoryRoom(string roomId)
        {
            if (string.IsNullOrEmpty(roomId)) return false;
            if (!Data.StoryVisited.Add(roomId)) return false;
            Data.StoryStarted = true;
            Save();
            return true;
        }

        public bool HasSeenStoryDemo(string panelId)
        {
            return !string.IsNullOrEmpty(panelId) && Data.StoryDemosSeen.Contains(panelId);
        }

        /// <summary>Remembers that a panel's first-time intro demo has played. Returns true if it was new.</summary>
        public bool MarkStoryDemoSeen(string panelId)
        {
            if (string.IsNullOrEmpty(panelId)) return false;
            if (!Data.StoryDemosSeen.Add(panelId)) return false;
            Data.StoryStarted = true;
            Save();
            return true;
        }

        public bool IsStorySolved(string panelId)
        {
            return !string.IsNullOrEmpty(panelId) && Data.StorySolved.Contains(panelId);
        }

        /// <summary>Starts a fresh story: forgets solved panels and position (other modes' progress is kept).</summary>
        public void StartNewStory()
        {
            Data.StoryStarted = true;
            Data.StorySolved.Clear();
            Data.StoryChoices.Clear();
            Data.StoryBest.Clear();
            Data.StoryVisited.Clear();
            Data.StoryFound.Clear();
            Data.StoryDemosSeen.Clear();
            Data.StoryHasPosition = false;
            Save();
        }

        /// <summary>Records a solved panel. Returns true if it was not solved before.</summary>
        public bool SolveStoryPanel(string panelId)
        {
            if (string.IsNullOrEmpty(panelId)) throw new ArgumentException("Panel id is required", "panelId");
            Data.StoryStarted = true;
            bool added = Data.StorySolved.Add(panelId);
            Save();
            return added;
        }

        public void SaveStoryPosition(double x, double y)
        {
            Data.StoryStarted = true;
            Data.StoryHasPosition = true;
            Data.StoryX = x;
            Data.StoryY = y;
            Save();
        }

        /// <summary>Wipes all saved progress.</summary>
        public void Reset()
        {
            _store.Clear();
            Data = _store.Load();
        }

        public void Save()
        {
            _store.Save(Data);
        }
    }
}
