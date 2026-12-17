using System;
using UnityEngine;

namespace RewindHeist
{
    /// <summary>The data that is written to disk between play sessions.</summary>
    [Serializable]
    public class SaveData
    {
        public int highestUnlocked = 1;
        public int[] stars = new int[LevelCatalog.Count];
        public float[] bestTimes = new float[LevelCatalog.Count];
        public bool[] shards = new bool[LevelCatalog.Count];
        public int spent;
        public string owned = "";
        public string skin = ShopCatalog.DefaultSkin;
        public string trail = ShopCatalog.DefaultTrail;
    }

    /// <summary>
    /// Saves progress (unlocked levels, stars, best times) as JSON in PlayerPrefs.
    /// </summary>
    public static class SaveSystem
    {
        private const string Key = "rewind_heist_save";

        private static SaveData _data;

        public static SaveData Data
        {
            get
            {
                if (_data == null)
                {
                    Load();
                }

                return _data;
            }
        }

        /// <summary>The double jump gadget is a reward for beating the gadget level.</summary>
        public static bool DoubleJumpUnlocked => Data.stars[LevelCatalog.GadgetLevel] > 0;

        public static int HighestUnlocked => Data.highestUnlocked;

        public static void Load()
        {
            _data = null;
            string json = PlayerPrefs.GetString(Key, string.Empty);
            if (!string.IsNullOrEmpty(json))
            {
                try
                {
                    _data = JsonUtility.FromJson<SaveData>(json);
                }
                catch (Exception)
                {
                    _data = null;
                }
            }

            if (_data == null)
            {
                _data = new SaveData();
            }

            Normalize();
        }

        public static void Save()
        {
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(Data));
            PlayerPrefs.Save();
        }

        public static int GetStars(int level)
        {
            return Data.stars[level];
        }

        public static float GetBestTime(int level)
        {
            return Data.bestTimes[level];
        }

        public static bool HasShard(int level)
        {
            return Data.shards[level];
        }

        /// <summary>How many shards the player has found in total.</summary>
        public static int ShardCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < LevelCatalog.Count; i++)
                {
                    if (Data.shards[i])
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        public static void RecordShard(int level)
        {
            Data.shards[level] = true;
            Save();
        }

        // ---------------------------------------------------------------- shop

        /// <summary>Coins are earned with stars (10 each) and memory shards (25 each).</summary>
        public static int CoinsEarned
        {
            get
            {
                int total = 0;
                for (int i = 0; i < LevelCatalog.Count; i++)
                {
                    total += Data.stars[i] * 10 + (Data.shards[i] ? 25 : 0);
                }

                return total;
            }
        }

        public static int Coins => Mathf.Max(0, CoinsEarned - Data.spent);

        public static bool Owns(string id)
        {
            ShopItem item = ShopCatalog.Find(id);
            if (item != null && item.Price == 0)
            {
                return true;
            }

            return ("," + Data.owned + ",").Contains("," + id + ",");
        }

        public static bool Buy(string id)
        {
            ShopItem item = ShopCatalog.Find(id);
            if (item == null || Owns(id) || Coins < item.Price)
            {
                return false;
            }

            Data.spent += item.Price;
            Data.owned = string.IsNullOrEmpty(Data.owned) ? id : Data.owned + "," + id;
            Equip(id);
            return true;
        }

        public static void Equip(string id)
        {
            ShopItem item = ShopCatalog.Find(id);
            if (item == null || !Owns(id))
            {
                return;
            }

            if (item.Kind == ShopKind.Skin)
            {
                Data.skin = id;
            }
            else if (item.Kind == ShopKind.Trail)
            {
                Data.trail = id;
            }

            Save();
        }

        public static Color SkinColor => ShopCatalog.ColorOf(Data.skin, Color.white);

        public static Color TrailColor => ShopCatalog.ColorOf(Data.trail, new Color(0.7f, 0.5f, 1f));

        public static bool IsUnlocked(int level)
        {
            return level < Data.highestUnlocked;
        }

        /// <summary>Stores the result of a finished level and unlocks the next one.</summary>
        public static void RecordResult(int level, int stars, float time)
        {
            SaveData data = Data;
            data.stars[level] = Mathf.Max(data.stars[level], stars);

            if (data.bestTimes[level] <= 0f || time < data.bestTimes[level])
            {
                data.bestTimes[level] = time;
            }

            data.highestUnlocked = Mathf.Clamp(Mathf.Max(data.highestUnlocked, level + 2), 1, LevelCatalog.Count);
            Save();
        }

        /// <summary>Testing helper (F9 in the main menu): unlocks every level and the gadget.</summary>
        public static void UnlockAll()
        {
            Data.highestUnlocked = LevelCatalog.Count;
            for (int i = 0; i < LevelCatalog.Count; i++)
            {
                Data.stars[i] = Mathf.Max(Data.stars[i], 1);
            }

            Save();
        }

        public static void ResetProgress()
        {
            _data = new SaveData();
            Save();
        }

        private static void Normalize()
        {
            if (_data.stars == null || _data.stars.Length != LevelCatalog.Count)
            {
                Array.Resize(ref _data.stars, LevelCatalog.Count);
            }

            if (_data.bestTimes == null || _data.bestTimes.Length != LevelCatalog.Count)
            {
                Array.Resize(ref _data.bestTimes, LevelCatalog.Count);
            }

            if (_data.shards == null || _data.shards.Length != LevelCatalog.Count)
            {
                Array.Resize(ref _data.shards, LevelCatalog.Count);
            }

            _data.highestUnlocked = Mathf.Clamp(_data.highestUnlocked, 1, LevelCatalog.Count);
            _data.owned ??= string.Empty;
            if (string.IsNullOrEmpty(_data.skin))
            {
                _data.skin = ShopCatalog.DefaultSkin;
            }

            if (string.IsNullOrEmpty(_data.trail))
            {
                _data.trail = ShopCatalog.DefaultTrail;
            }
        }
    }
}
