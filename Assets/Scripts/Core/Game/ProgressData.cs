using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace LaserTrace.Core
{
    /// <summary>Best result for one campaign level.</summary>
    public sealed class LevelRecord
    {
        public int BestScore;
        /// <summary>Most sub-levels answered correctly in a single run (drives the star rating).</summary>
        public int BestCorrect;
    }

    /// <summary>Everything that is saved between sessions.</summary>
    public sealed class ProgressData
    {
        public const int CurrentVersion = 1;

        public int Version = CurrentVersion;
        public int HighestUnlockedLevel = ProgressRules.DefaultInitialHighestUnlockedLevel;
        /// <summary>Debug/cheat switch from the original settings screen.</summary>
        public bool UnlockAllLevels;
        public int ChallengeHighScore;
        public int ChallengeBestLevel;
        public int ChallengeBestStreak;
        public readonly Dictionary<int, LevelRecord> Levels = new Dictionary<int, LevelRecord>();
        /// <summary>Best stars (1-3) per solved route-it level.</summary>
        public readonly Dictionary<int, int> RouteStars = new Dictionary<int, int>();
        /// <summary>Best stars (1-3) per solved deduce-it level.</summary>
        public readonly Dictionary<int, int> HiddenStars = new Dictionary<int, int>();

        /// <summary>Story mode: true once a story has been started (so the menu can offer Continue).</summary>
        public bool StoryStarted;
        /// <summary>Story mode: ids of solved panels.</summary>
        public readonly HashSet<string> StorySolved = new HashSet<string>();
        /// <summary>Story mode: where the player was standing when last saved (only meaningful when <see cref="StoryHasPosition"/>).</summary>
        public bool StoryHasPosition;
        public double StoryX;
        public double StoryY;
        /// <summary>Story mode: for Branch panels, which exit (0-based) the player last routed the laser to.</summary>
        public readonly Dictionary<string, int> StoryChoices = new Dictionary<string, int>();
        /// <summary>Story mode: fewest tries/taps the player has needed per panel (lower is better).</summary>
        public readonly Dictionary<string, int> StoryBest = new Dictionary<string, int>();
        /// <summary>Story mode: ids of rooms the player has entered (drives the map).</summary>
        public readonly HashSet<string> StoryVisited = new HashSet<string>();
        /// <summary>Story mode: ids of the prism shards the player has picked up.</summary>
        public readonly HashSet<string> StoryFound = new HashSet<string>();
        /// <summary>Story mode: ids of tutorial panels whose first-time intro demo has already auto-played.</summary>
        public readonly HashSet<string> StoryDemosSeen = new HashSet<string>();

        public string ToJson()
        {
            var levels = new Dictionary<string, object>();
            var keys = new List<int>(Levels.Keys);
            keys.Sort();
            foreach (int k in keys)
            {
                var rec = new Dictionary<string, object>();
                rec["bestScore"] = Levels[k].BestScore;
                rec["bestCorrect"] = Levels[k].BestCorrect;
                levels[k.ToString(CultureInfo.InvariantCulture)] = rec;
            }

            var root = new Dictionary<string, object>();
            root["version"] = Version;
            root["highestUnlockedLevel"] = HighestUnlockedLevel;
            root["unlockAllLevels"] = UnlockAllLevels;
            root["challengeHighScore"] = ChallengeHighScore;
            root["challengeBestLevel"] = ChallengeBestLevel;
            root["challengeBestStreak"] = ChallengeBestStreak;
            root["levels"] = levels;

            var route = new Dictionary<string, object>();
            var routeKeys = new List<int>(RouteStars.Keys);
            routeKeys.Sort();
            foreach (int k in routeKeys) route[k.ToString(CultureInfo.InvariantCulture)] = RouteStars[k];
            root["route"] = route;

            var hiddenStars = new Dictionary<string, object>();
            var hiddenKeys = new List<int>(HiddenStars.Keys);
            hiddenKeys.Sort();
            foreach (int k in hiddenKeys) hiddenStars[k.ToString(CultureInfo.InvariantCulture)] = HiddenStars[k];
            root["hidden"] = hiddenStars;

            var story = new Dictionary<string, object>();
            story["started"] = StoryStarted;
            var solved = new List<string>(StorySolved);
            solved.Sort(StringComparer.Ordinal);
            story["solved"] = solved;
            var choices = new Dictionary<string, object>();
            foreach (KeyValuePair<string, int> kv in StoryChoices) choices[kv.Key] = kv.Value;
            story["choices"] = choices;
            var best = new Dictionary<string, object>();
            foreach (KeyValuePair<string, int> kv in StoryBest) best[kv.Key] = kv.Value;
            story["best"] = best;
            var visited = new List<string>(StoryVisited);
            visited.Sort(StringComparer.Ordinal);
            story["visited"] = visited;
            var found = new List<string>(StoryFound);
            found.Sort(StringComparer.Ordinal);
            story["found"] = found;
            var demos = new List<string>(StoryDemosSeen);
            demos.Sort(StringComparer.Ordinal);
            story["demosSeen"] = demos;
            if (StoryHasPosition)
            {
                story["x"] = StoryX;
                story["y"] = StoryY;
            }
            root["story"] = story;
            return MiniJson.Serialize(root, true);
        }

        /// <summary>Parses saved JSON. Missing fields keep their defaults; malformed JSON throws <see cref="FormatException"/>.</summary>
        public static ProgressData FromJson(string json)
        {
            var root = MiniJson.Parse(json) as Dictionary<string, object>;
            if (root == null) throw new FormatException("Progress file must contain a JSON object");

            var data = new ProgressData();
            data.Version = ReadInt(root, "version", CurrentVersion);
            data.HighestUnlockedLevel = ReadInt(root, "highestUnlockedLevel", data.HighestUnlockedLevel);
            data.ChallengeHighScore = ReadInt(root, "challengeHighScore", 0);
            data.ChallengeBestLevel = ReadInt(root, "challengeBestLevel", 0);
            data.ChallengeBestStreak = ReadInt(root, "challengeBestStreak", 0);

            object storyNode;
            var story = root.TryGetValue("story", out storyNode) ? storyNode as Dictionary<string, object> : null;
            if (story != null)
            {
                object started;
                if (story.TryGetValue("started", out started) && started is bool) data.StoryStarted = (bool)started;
                object solvedNode;
                var solvedList = story.TryGetValue("solved", out solvedNode) ? solvedNode as List<object> : null;
                if (solvedList != null)
                    foreach (object id in solvedList)
                        if (id is string && ((string)id).Length > 0) data.StorySolved.Add((string)id);
                object choicesNode;
                var choicesDict = story.TryGetValue("choices", out choicesNode) ? choicesNode as Dictionary<string, object> : null;
                if (choicesDict != null)
                    foreach (KeyValuePair<string, object> kv in choicesDict)
                        if (kv.Key.Length > 0 && kv.Value is double && (double)kv.Value >= 0) data.StoryChoices[kv.Key] = (int)(double)kv.Value;
                object bestNode;
                var bestDict = story.TryGetValue("best", out bestNode) ? bestNode as Dictionary<string, object> : null;
                if (bestDict != null)
                    foreach (KeyValuePair<string, object> kv in bestDict)
                        if (kv.Key.Length > 0 && kv.Value is double && (double)kv.Value >= 1) data.StoryBest[kv.Key] = (int)(double)kv.Value;
                object visitedNode;
                var visitedList = story.TryGetValue("visited", out visitedNode) ? visitedNode as List<object> : null;
                if (visitedList != null)
                    foreach (object id in visitedList)
                        if (id is string && ((string)id).Length > 0) data.StoryVisited.Add((string)id);
                object foundNode;
                var foundList = story.TryGetValue("found", out foundNode) ? foundNode as List<object> : null;
                if (foundList != null)
                    foreach (object id in foundList)
                        if (id is string && ((string)id).Length > 0) data.StoryFound.Add((string)id);
                object demosNode;
                var demosList = story.TryGetValue("demosSeen", out demosNode) ? demosNode as List<object> : null;
                if (demosList != null)
                    foreach (object id in demosList)
                        if (id is string && ((string)id).Length > 0) data.StoryDemosSeen.Add((string)id);
                object x, y;
                if (story.TryGetValue("x", out x) && x is double && story.TryGetValue("y", out y) && y is double)
                {
                    data.StoryHasPosition = true;
                    data.StoryX = (double)x;
                    data.StoryY = (double)y;
                }
            }

            object routeNode;
            var route = root.TryGetValue("route", out routeNode) ? routeNode as Dictionary<string, object> : null;
            if (route != null)
            {
                foreach (KeyValuePair<string, object> kv in route)
                {
                    int level;
                    if (!(kv.Value is double) || !int.TryParse(kv.Key, NumberStyles.Integer, CultureInfo.InvariantCulture, out level)) continue;
                    int stars = (int)(double)kv.Value;
                    if (stars >= 1) data.RouteStars[level] = Math.Min(3, stars);
                }
            }
            object hiddenNode;
            var hiddenDict = root.TryGetValue("hidden", out hiddenNode) ? hiddenNode as Dictionary<string, object> : null;
            if (hiddenDict != null)
            {
                foreach (KeyValuePair<string, object> kv in hiddenDict)
                {
                    int level;
                    if (!(kv.Value is double) || !int.TryParse(kv.Key, NumberStyles.Integer, CultureInfo.InvariantCulture, out level)) continue;
                    int stars = (int)(double)kv.Value;
                    if (stars >= 1) data.HiddenStars[level] = Math.Min(3, stars);
                }
            }
            object unlock;
            if (root.TryGetValue("unlockAllLevels", out unlock) && unlock is bool) data.UnlockAllLevels = (bool)unlock;

            object levelsNode;
            var levels = root.TryGetValue("levels", out levelsNode) ? levelsNode as Dictionary<string, object> : null;
            if (levels != null)
            {
                foreach (KeyValuePair<string, object> kv in levels)
                {
                    int level;
                    var rec = kv.Value as Dictionary<string, object>;
                    if (rec == null || !int.TryParse(kv.Key, NumberStyles.Integer, CultureInfo.InvariantCulture, out level)) continue;
                    data.Levels[level] = new LevelRecord
                    {
                        BestScore = Math.Max(0, ReadInt(rec, "bestScore", 0)),
                        BestCorrect = Math.Max(0, ReadInt(rec, "bestCorrect", 0))
                    };
                }
            }
            return data;
        }

        private static int ReadInt(Dictionary<string, object> dict, string key, int fallback)
        {
            object value;
            if (dict.TryGetValue(key, out value) && value is double) return (int)(double)value;
            return fallback;
        }
    }

    public interface IProgressStore
    {
        /// <summary>Loads saved progress, or fresh progress if nothing usable is saved.</summary>
        ProgressData Load();
        void Save(ProgressData data);
        void Clear();
    }

    public sealed class InMemoryProgressStore : IProgressStore
    {
        private string _json;

        public ProgressData Load()
        {
            return _json == null ? new ProgressData() : ProgressData.FromJson(_json);
        }

        public void Save(ProgressData data)
        {
            _json = data.ToJson();
        }

        public void Clear()
        {
            _json = null;
        }
    }

    /// <summary>Stores progress as a JSON file (pass <c>Application.persistentDataPath</c> from the Unity side).</summary>
    public sealed class JsonFileProgressStore : IProgressStore
    {
        private readonly string _path;

        public JsonFileProgressStore(string filePath)
        {
            if (string.IsNullOrEmpty(filePath)) throw new ArgumentException("File path is required", "filePath");
            _path = filePath;
        }

        public string FilePath { get { return _path; } }

        public ProgressData Load()
        {
            try
            {
                if (!File.Exists(_path)) return new ProgressData();
                return ProgressData.FromJson(File.ReadAllText(_path));
            }
            catch (FormatException)
            {
                // A corrupt save must never stop the game from starting; keep the bad file for inspection.
                try
                {
                    File.Copy(_path, _path + ".corrupt", true);
                }
                catch (IOException)
                {
                }
                return new ProgressData();
            }
        }

        public void Save(ProgressData data)
        {
            string directory = Path.GetDirectoryName(_path);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

            // Write to a temp file first so a crash mid-write cannot destroy the existing save.
            string temp = _path + ".tmp";
            File.WriteAllText(temp, data.ToJson());
            if (File.Exists(_path)) File.Delete(_path);
            File.Move(temp, _path);
        }

        public void Clear()
        {
            if (File.Exists(_path)) File.Delete(_path);
        }
    }
}
