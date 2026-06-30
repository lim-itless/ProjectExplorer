using TMPro;
using UnityEngine;

public class ShopUI : MonoBehaviour
{
    [SerializeField] private Shop Shop;
    [SerializeField] private PlayerWallet PlayerWallet;
    [SerializeField] private GameObject Panel_Shop;
    [SerializeField] private TMP_Text Text_Gold;
    [SerializeField] private TMP_Text Text_ShopItemList;
    [SerializeField] private TMP_Text Text_ShopMessage;

    private bool _canOpen;
    private bool _isOpen;

    private void OnEnable()
    {
        PlayerWallet.OnGoldChanged += RefreshGold;
        Shop.OnShopMessageChanged += RefreshMessage;
    }

    private void OnDisable()
    {
        PlayerWallet.OnGoldChanged -= RefreshGold;
        Shop.OnShopMessageChanged -= RefreshMessage;
    }

    private void Start()
    {
        RefreshGold(PlayerWallet.Gold);
        RefreshShopItemList();
        RefreshMessage(string.Empty);
    }

    private void Update()
    {
        ToggleShop();
        BuyItem();
    }

    private void ToggleShop()
    {
        if (_canOpen == false)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.O) == false)
        {
            return;
        }

        _isOpen = !_isOpen;
        Panel_Shop.SetActive(_isOpen);

        if (_isOpen)
        {
            RefreshGold(PlayerWallet.Gold);
            RefreshShopItemList();
            RefreshMessage("Press 1 or 2 to Buy an Item");
        }
    }

    private void BuyItem()
    {
        if (_isOpen == false)
        {
            return;
        }

        int index = -1;

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            index = 0;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            index = 1;
        }

        if (index < 0)
        {
            return;
        }

        Shop.BuyItem(index);
        RefreshShopItemList();
    }

    private void RefreshGold(int gold)
    {
        Text_Gold.text = $"{gold} G";
    }

    private void RefreshShopItemList()
    {
        Text_ShopItemList.text = string.Empty;

        for (int i = 0; i < Shop.ShopItems.Count; i++)
        {
            ItemData itemData = Shop.ShopItems[i];
            Text_ShopItemList.text += $"{i + 1}. {itemData.ItemName} / Price : {itemData.Price} / HP : +{itemData.HealAmount}\n";
        }
    }

    private void RefreshMessage(string message)
    {
        Text_ShopMessage.text = message;
    }

    public void SetCanOpen(bool canOpen)
    {
        _canOpen = canOpen;
    }

    public void CloseShop()
    {
        _isOpen = false;
        Panel_Shop.SetActive(false);
    }
}