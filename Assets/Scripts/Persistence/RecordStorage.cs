using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ZombieGame
{
    public sealed class RecordStorage
    {
        [Serializable]
        private sealed class RecordList
        {
            public List<MatchResult> results = new();
        }

        private const int Limit = 3;
        private readonly string path;

        public RecordStorage(string filePath = null)
        {
            path = filePath ?? Path.Combine(Application.persistentDataPath, "records.json");
        }

        public List<MatchResult> Load()
        {
            try
            {
                if (!File.Exists(path))
                    return new List<MatchResult>();

                var results = JsonUtility.FromJson<RecordList>(File.ReadAllText(path))?.results;
                if (results == null)
                    return new List<MatchResult>();

                results.RemoveAll(result => !IsValid(result));
                Rank(results);
                return results;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
            {
                return new List<MatchResult>();
            }
        }

        public void Add(MatchResult result)
        {
            if (!IsValid(result))
                return;

            var results = Load();
            results.Add(result);
            Rank(results);

            try
            {
                string temporaryPath = path + ".tmp";
                File.WriteAllText(temporaryPath, JsonUtility.ToJson(new RecordList { results = results }, true));
                if (File.Exists(path))
                    File.Replace(temporaryPath, path, null);
                else
                    File.Move(temporaryPath, path);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
            {
                Debug.LogWarning($"Не удалось сохранить рекорды: {exception.Message}");
            }
        }

        private static bool IsValid(MatchResult result)
        {
            return result.seconds >= 0d && !double.IsInfinity(result.seconds) && result.kills >= 0;
        }

        private static void Rank(List<MatchResult> results)
        {
            results.Sort((left, right) =>
            {
                int timeOrder = right.seconds.CompareTo(left.seconds);
                return timeOrder != 0 ? timeOrder : right.kills.CompareTo(left.kills);
            });

            if (results.Count > Limit)
                results.RemoveRange(Limit, results.Count - Limit);
        }
    }
}
