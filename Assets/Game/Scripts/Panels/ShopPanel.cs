using System;
using TankVsMonsters.Economy;
using UnityEngine;
using UnityEngine.UI;
using static TankVsMonsters.Economy.ShopText;

namespace TankVsMonsters.UI.Panels
{
    public class ShopPanel : UIPanel
    {
        [SerializeField] private Button _backButton;
        [SerializeField] private Button _tanksButton;
        [SerializeField] private Button _monstersButton;
        [SerializeField] private Button _upgradesButton;
        [SerializeField] private Button _coinsButton;
        [SerializeField] private Text _balance;
        [SerializeField] private Text _message;
        [SerializeField] private ShopItemView[] _items;
        [SerializeField] private Sprite[] _icons;

        private Category _category;

        public event Action BackRequested;

        private enum Category
        {
            Tanks,
            Monsters,
            Upgrades,
            Coins
        }

        private void OnEnable()
        {
            _backButton.onClick.AddListener(OnBackClicked);
            _tanksButton.onClick.AddListener(ShowTanks);
            _monstersButton.onClick.AddListener(ShowMonsters);
            _upgradesButton.onClick.AddListener(ShowUpgrades);
            _coinsButton.onClick.AddListener(ShowCoins);

            foreach (ShopItemView item in _items)
            {
                item.Clicked += OnItemClicked;
            }

            GameWallet.Changed += Refresh;
            PlatformStore.Changed += Refresh;

            Refresh();
        }

        private void OnDisable()
        {
            _backButton.onClick.RemoveListener(OnBackClicked);
            _tanksButton.onClick.RemoveListener(ShowTanks);
            _monstersButton.onClick.RemoveListener(ShowMonsters);
            _upgradesButton.onClick.RemoveListener(ShowUpgrades);
            _coinsButton.onClick.RemoveListener(ShowCoins);

            foreach (ShopItemView item in _items)
            {
                item.Clicked -= OnItemClicked;
            }

            GameWallet.Changed -= Refresh;
            PlatformStore.Changed -= Refresh;
        }

        private void ShowTanks()
        {
            _category = Category.Tanks;
            Refresh();
        }

        private void ShowMonsters()
        {
            _category = Category.Monsters;
            Refresh();
        }

        private void ShowUpgrades()
        {
            _category = Category.Upgrades;
            Refresh();
        }

        private void ShowCoins()
        {
            _category = Category.Coins;
            Refresh();
        }

        private void OnBackClicked()
        {
            BackRequested?.Invoke();
        }

        private void Refresh()
        {
            GameWallet wallet = GameWallet.Instance;

            _balance.text = wallet.Coins.ToString();
            _message.text = PlatformStore.Status;
            _tanksButton.interactable = _category != Category.Tanks;
            _monstersButton.interactable = _category != Category.Monsters;
            _upgradesButton.interactable = _category != Category.Upgrades;
            _coinsButton.interactable = _category != Category.Coins;
            _backButton.interactable = PlatformStore.IsBusy == false;

            for (int i = 0; i < _items.Length; i++)
            {
                _items[i].gameObject.SetActive(_category != Category.Upgrades || i < 2);

                if (_category == Category.Coins)
                {
                    SetPack(i);
                }
                else if (_category != Category.Upgrades)
                {
                    SetSkin(i, _category == Category.Monsters);
                }
            }

            if (_category == Category.Upgrades)
            {
                SetUpgrades(wallet);
            }
        }

        private void SetSkin(int index, bool monster)
        {
            GameWallet wallet = GameWallet.Instance;
            int icon = monster ? index + 3 : index;
            bool selected = wallet.SelectedSkin(monster) == index;
            bool owned = wallet.HasSkin(monster, index);
            string title = icon switch
            {
                1 => Localize("Solar", "Солнце", "Güneş"),
                2 => Localize("Glacier", "Ледник", "Buzul"),
                4 => Localize("Royal", "Корона", "Taç"),
                5 => Localize("Wizard", "Чародей", "Büyücü"),
                _ => Localize("Classic", "Классика", "Klasik")
            };

            string action = selected ? Localize("Equipped", "Выбрано", "Seçildi") : Localize("Equip", "Выбрать", "Seç");
            string label = owned ? action : GameWallet.SkinPrice(monster, index).ToString();
            string detail = owned ? Localize("Owned", "В коллекции", "Koleksiyonda") : Localize("Permanent", "Навсегда", "Kalıcı");

            _items[index].Set(_icons[icon], title, detail, label, owned == false, selected == false);
        }

        private void SetUpgrades(GameWallet wallet)
        {
            bool owned = wallet.HasFullRange;
            string title = Localize("Full range", "Вся карта", "Tüm harita");
            string price = owned ? Localize("Owned", "Куплено", "Alındı") : GameWallet.UpgradePrice.ToString();

            _items[0].Set(_icons[6], title, Localize("Permanent", "Навсегда", "Kalıcı"), price, owned == false, owned == false);

            if (owned)
            {
                _items[1].gameObject.SetActive(false);

                return;
            }

            string label = wallet.BoostReady ? Localize("Ready", "Готово", "Hazır") : GameWallet.BoostPrice.ToString();

            _items[1].Set(_icons[7], title,
                Localize("Next attempt", "На след. попытку", "Sonraki deneme"), label, wallet.BoostReady == false, wallet.BoostReady == false);
        }

        private void SetPack(int index)
        {
            string price = PlatformStore.Price(index);
            bool available = string.IsNullOrEmpty(price) == false && PlatformStore.IsBusy == false;
            string title = GameWallet.PackSize(index) + Localize(" coins", " монет", " altın");
            string detail = Localize("Yandex Games", "Яндекс Игры", "Yandex Games");

            _items[index].Set(_icons[8 + index], title, detail, price ?? Unavailable, false, available);
        }

        private void OnItemClicked(ShopItemView item)
        {
            if (PlatformStore.IsBusy || PlatformStore.IsReady == false)
            {
                return;
            }

            int index = Array.IndexOf(_items, item);

            if (_category == Category.Coins)
            {
                PlatformStore.Buy(index);

                return;
            }

            GameWallet wallet = GameWallet.Instance;
            bool success = _category switch
            {
                Category.Upgrades when index == 0 => wallet.TryUpgrade(),
                Category.Upgrades => wallet.TryBuyBoost(),
                _ => wallet.TryEquip(_category == Category.Monsters, index)
            };

            if (success == false)
            {
                _message.text = Localize("Not enough coins", "Не хватает монет", "Yeterli altın yok");
            }
        }
    }
}