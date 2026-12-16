using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Scripting;
using YG;

namespace TankVsMonsters.Economy
{
    public sealed class PlatformStore : MonoBehaviour
    {
        private const float RequestTimeout = 15f;
        private const float InterstitialInterval = 90f;

        private static PlatformStore s_instance;

        private readonly string[] _prices = new string[3];

        private Action<bool> _onAdCompleted;
        private Action _onInterstitialClosed;
        private float _nextInterstitialTime;
        private bool _rewardOpened;
        private string _rewardId;
        private int _requestNumber;
        private float _deadline;
        private bool _earned;
        private bool _purchasing;
        private bool _connected;

        public static event Action Changed;

        public static bool IsReady { get; private set; }
        public static bool IsBusy => s_instance != null && (s_instance._purchasing ||
            s_instance._onAdCompleted != null || s_instance._onInterstitialClosed != null);
        public static string Status { get; private set; }

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void TvmConnect();

        [DllImport("__Internal")]
        private static extern void TvmInterstitial();

        [DllImport("__Internal")]
        private static extern void TvmSave(string json);

        [DllImport("__Internal")]
        private static extern void TvmBuy(string id);
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            Changed = null;
            Status = string.Empty;
            IsReady = false;
            GameWallet.Initialize();

            GameObject root = new GameObject { name = "TankVsMonstersStore" };

            DontDestroyOnLoad(root);
            s_instance = root.AddComponent<PlatformStore>();

#if UNITY_EDITOR || !UNITY_WEBGL
            IsReady = true;
#endif
        }

        private void Start()
        {
            YG2.onOpenRewardedAdv += OnRewardOpened;
            YG2.onRewardAdv += OnReward;
            YG2.onCloseRewardedAdv += OnClosed;
            YG2.onErrorRewardedAdv += OnError;

#if UNITY_WEBGL && !UNITY_EDITOR
            _deadline = Time.realtimeSinceStartup + RequestTimeout;

            if (YG2.isSDKEnabled)
            {
                Connect();
            }
            else
            {
                YG2.onGetSDKData += Connect;
            }
#elif UNITY_EDITOR
            _prices[0] = "9 YAN";
            _prices[1] = "23 YAN";
            _prices[2] = "45 YAN";
            Changed?.Invoke();
#endif
        }

        private void OnDestroy()
        {
            YG2.onOpenRewardedAdv -= OnRewardOpened;
            YG2.onRewardAdv -= OnReward;
            YG2.onCloseRewardedAdv -= OnClosed;
            YG2.onErrorRewardedAdv -= OnError;
            YG2.onGetSDKData -= Connect;
        }

        private void Update()
        {
            if (Time.realtimeSinceStartup < _deadline)
            {
                return;
            }

            if (IsReady == false)
            {
                OnOffline(string.Empty);
            }
            else if (_onAdCompleted != null && YG2.nowAdsShow == false)
            {
                OnClosed();
            }
        }

        public static string Price(int index)
        {
            return s_instance != null ? s_instance._prices[index] : null;
        }

        public static void SaveCloud(string json)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (s_instance != null && s_instance._connected)
            {
                TvmSave(json);
            }
#endif
        }

        public static void ShowInterstitial(Action completed)
        {
            if (IsBusy)
            {
                return;
            }

            if (s_instance == null || IsReady == false || YG2.isSDKEnabled == false || YG2.nowAdsShow ||
                YG2.isPauseGame || Time.realtimeSinceStartup < s_instance._nextInterstitialTime)
            {
                completed();

                return;
            }

#if UNITY_WEBGL && !UNITY_EDITOR
            s_instance._onInterstitialClosed = completed;
            YG2.nowInterAdv = true;
            YG2.PauseGame(true);

            try
            {
                TvmInterstitial();
            }
            catch (Exception)
            {
                s_instance.OnInterstitialEnd("error");
            }
#else
#if UNITY_EDITOR
            Debug.Log("Interstitial ad simulated");
            s_instance.ResetInterstitialTimer();
#endif
            completed();
#endif
        }

        [Preserve]
        public void OnInterstitialEnd(string result)
        {
            if (_onInterstitialClosed == null)
            {
                return;
            }

            if (result == "shown")
            {
                ResetInterstitialTimer();
            }

            Action completed = _onInterstitialClosed;

            _onInterstitialClosed = null;
            YG2.nowInterAdv = false;
            YG2.PauseGame(false);
            completed();
        }

        private void ResetInterstitialTimer()
        {
            _nextInterstitialTime = Time.realtimeSinceStartup + InterstitialInterval;
        }

        public static void Watch(string placement, Action<bool> completed)
        {
            if (IsReady == false || IsBusy || YG2.isSDKEnabled == false || YG2.nowAdsShow || YG2.isPauseGame)
            {
                completed(false);

                return;
            }

            s_instance.ShowAd(placement, completed);
        }

        public static void Buy(int index)
        {
            if (IsBusy || IsReady == false || string.IsNullOrEmpty(Price(index)))
            {
                return;
            }

            string product = GameWallet.ProductId(index);

#if UNITY_EDITOR
            if (UnityEditor.EditorUtility.DisplayDialog("PluginYG · Test", product + " · " + Price(index), "OK", "Cancel"))
            {
                GameWallet.Instance.ReceivePurchase(product, Guid.NewGuid().ToString());
            }
#elif UNITY_WEBGL
            s_instance._purchasing = true;
            Status = string.Empty;
            YG2.PauseGame(true);
            Changed?.Invoke();
            TvmBuy(product);
#endif
        }

        private void ShowAd(string placement, Action<bool> completed)
        {
            _requestNumber++;
            _rewardId = $"{placement}_{_requestNumber}";
            _onAdCompleted = completed;
            _earned = false;
            _rewardOpened = false;
            _deadline = Time.realtimeSinceStartup + RequestTimeout;

            Changed?.Invoke();

            YG2.RewardedAdvShow(_rewardId);
        }

        private void OnRewardOpened()
        {
            _rewardOpened = true;
        }

        private void OnReward(string id)
        {
            if (_onAdCompleted != null && _rewardId == id)
            {
                _earned = true;
            }
        }

        private void OnError()
        {
            OnClosed();
        }

        private void OnClosed()
        {
            if (_onAdCompleted == null)
            {
                return;
            }

            if (_rewardOpened || _earned)
            {
                ResetInterstitialTimer();
            }

            Action<bool> completed = _onAdCompleted;

            _onAdCompleted = null;
            completed(_earned);
            Changed?.Invoke();
        }

        private void Connect()
        {
            YG2.onGetSDKData -= Connect;

#if UNITY_WEBGL && !UNITY_EDITOR
            if (IsReady == false)
            {
                TvmConnect();
            }
#endif
        }

        [Preserve]
        public void OnLoaded(string json)
        {
            if (IsReady)
            {
                return;
            }

            try
            {
                GameWallet.Restore(json);
            }
            catch (Exception)
            {
                OnOffline(string.Empty);

                return;
            }

            IsReady = true;
            _connected = true;
            GameWallet.Instance.Save();
            Changed?.Invoke();
        }

        [Preserve]
        public void OnOffline(string message)
        {
            if (_connected)
            {
                return;
            }

            IsReady = true;
            Status = ShopText.Localize("Offline · session only", "Нет связи · до выхода", "Çevrimdışı · bu oturum");
            Changed?.Invoke();
        }

        [Preserve]
        public void OnProduct(string data)
        {
            if (_connected == false)
            {
                return;
            }

            string[] parts = data.Split('|');

            for (int i = 0; i < _prices.Length; i++)
            {
                if (parts.Length == 2 && parts[0] == GameWallet.ProductId(i))
                {
                    _prices[i] = parts[1];
                }
            }

            Changed?.Invoke();
        }

        [Preserve]
        public void OnTransaction(string data)
        {
            int separator = data.IndexOf('|');

            if (_connected && separator > 0)
            {
                GameWallet.Instance.ReceivePurchase(data.Substring(0, separator), data.Substring(separator + 1));
            }
        }

        [Preserve]
        public void OnPaymentEnd(string result)
        {
            if (_purchasing)
            {
                _purchasing = false;
                YG2.PauseGame(false);
            }

            if (result == "cancel")
            {
                Status = ShopText.Localize("Purchase canceled", "Покупка отменена", "Satın alma iptal edildi");
            }

            Changed?.Invoke();
        }

        [Preserve]
        public void OnSync(string state)
        {
            Status = state switch
            {
                "retry" => ShopText.Localize("Retrying save...", "Повторяем сохранение...", "Tekrar kaydediliyor..."),
                "pending" => ShopText.Localize("Sync pending", "Ожидаем подтверждения", "Onay bekleniyor"),
                _ => string.Empty
            };

            Changed?.Invoke();
        }
    }
}