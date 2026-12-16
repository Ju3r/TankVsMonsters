using System;
using System.Collections.Generic;
using TankVsMonsters.Progress;
using UnityEngine;

namespace TankVsMonsters.Economy
{
    [Serializable]
    public sealed class GameWallet
    {
        public const int LevelCount = 25;
        public const int UpgradePrice = 350;
        public const int BoostPrice = 60;

        private const string SaveKey = "TankVsMonsters.Wallet";
        private const int PreviousLevelCount = 15;
        private const int BaseRange = 15;

        [SerializeField] private int _coins;
        [SerializeField] private int _tankSkins = 1;
        [SerializeField] private int _monsterSkins = 1;
        [SerializeField] private int _tankSkin;
        [SerializeField] private int _monsterSkin;
        [SerializeField] private int _rangeRank;
        [SerializeField] private bool _boostReady;
        [SerializeField] private int[] _stars = new int[LevelCount];
        [SerializeField] private List<string> _receipts = new();

        public static GameWallet Instance { get; private set; } = new();

        public static event Action Changed;

        public int Coins => _coins;
        public bool HasFullRange => _rangeRank > 0;
        public bool BoostReady => _boostReady;

        public static int Reward(int index, int stars)
        {
            if (index < 0 || stars < 1)
            {
                return 0;
            }

            return 3 * index + (stars == 1 ? 30 : stars == 2 ? 50 : 75);
        }

        public static int SkinPrice(bool monster, int index)
        {
            return index switch
            {
                1 => monster ? 180 : 240,
                2 => monster ? 330 : 450,
                _ => 0
            };
        }

        public static int PackSize(int index)
        {
            return index switch
            {
                0 => 300,
                1 => 900,
                2 => 2100,
                _ => 0
            };
        }

        public static string ProductId(int index)
        {
            return $"coins_{PackSize(index)}";
        }

        public static void Initialize()
        {
            Changed = null;
            Instance = new GameWallet();

#if !UNITY_WEBGL || UNITY_EDITOR
            Restore(PlayerPrefs.GetString(SaveKey, string.Empty));
#endif
        }

        public static void Restore(string json)
        {
            if (string.IsNullOrEmpty(json) == false)
            {
                GameWallet wallet = JsonUtility.FromJson<GameWallet>(json);

                if (wallet == null || wallet._stars == null || wallet._receipts == null)
                {
                    throw new FormatException();
                }

                if (wallet._stars.Length == PreviousLevelCount)
                {
                    Array.Resize(ref wallet._stars, LevelCount);
                }
                else if (wallet._stars.Length != LevelCount)
                {
                    throw new FormatException();
                }

                Instance = wallet;

                for (int i = 0; i < LevelCount; i++)
                {
                    if (wallet._stars[i] > PlayerProgress.GetStars(i))
                    {
                        PlayerProgress.RecordLevelResult(i, wallet._stars[i]);
                    }
                }
            }

            Changed?.Invoke();
        }

        public int SelectedSkin(bool monster)
        {
            return monster ? _monsterSkin : _tankSkin;
        }

        public bool HasSkin(bool monster, int index)
        {
            int mask = monster ? _monsterSkins : _tankSkins;

            return (mask & (1 << index)) != 0;
        }

        public bool TryEquip(bool monster, int index)
        {
            if (index < 0 || index > 2 || index == SelectedSkin(monster))
            {
                return false;
            }

            int price = HasSkin(monster, index) ? 0 : SkinPrice(monster, index);

            if (_coins < price)
            {
                return false;
            }

            _coins -= price;

            if (monster)
            {
                _monsterSkins |= 1 << index;
                _monsterSkin = index;
            }
            else
            {
                _tankSkins |= 1 << index;
                _tankSkin = index;
            }

            Save();

            return true;
        }

        public bool TryUpgrade()
        {
            if (HasFullRange || _coins < UpgradePrice)
            {
                return false;
            }

            _coins -= UpgradePrice;
            _rangeRank = 1;
            Save();

            return true;
        }

        public bool TryBuyBoost()
        {
            if (HasFullRange || _boostReady || _coins < BoostPrice)
            {
                return false;
            }

            _coins -= BoostPrice;
            _boostReady = true;
            Save();

            return true;
        }

        public float BeginLevel()
        {
            if (_boostReady == false)
            {
                return HasFullRange ? float.PositiveInfinity : BaseRange;
            }

            _boostReady = false;
            Save();

            return float.PositiveInfinity;
        }

        public void AddReward(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            _coins += amount;
            Save();
        }

        public bool ReceivePurchase(string product, string token)
        {
            if (string.IsNullOrEmpty(token) || _receipts.Contains(token))
            {
                return false;
            }

            for (int i = 0; i < 3; i++)
            {
                if (ProductId(i) != product)
                {
                    continue;
                }

                _receipts.Add(token);
                AddReward(PackSize(i));

                return true;
            }

            return false;
        }

        public void Save()
        {
            for (int i = 0; i < LevelCount; i++)
            {
                _stars[i] = PlayerProgress.GetStars(i);
            }

            string json = JsonUtility.ToJson(this);

#if UNITY_WEBGL && !UNITY_EDITOR
            PlatformStore.SaveCloud(json);
#else
            PlayerPrefs.SetString(SaveKey, json);
            PlayerPrefs.Save();
#endif
            Changed?.Invoke();
        }
    }
}