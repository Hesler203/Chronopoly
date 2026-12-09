using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PropertyOwnership
{
    public string PropName;
    public soSpotProp so_SpotProp;
    public bool isMortgaged;
    public int HouseCount;
    public int HotelCount;

    public PropertyOwnership(soSpotProp _spotProp, bool _isMortgaged, int _houseCount, int _hotelCount)
    {
        so_SpotProp = _spotProp;
        PropName = so_SpotProp.GetSpotProp().SpotName;
        isMortgaged = _isMortgaged;
        HouseCount = _houseCount;
        HotelCount = _hotelCount;
    }
}

public class PropManager : MonoBehaviour
{
    private Player player;
    public List<PropertyOwnership> ListPropertiesOwned;
    public bool ownsProperty;
    public const int MAXHOUSES = 3;
    public int TotalHousesOwned;
    public int TotalHotelsOwned;

    void Awake()
    {
        player = GetComponentInParent<Player>();
        ListPropertiesOwned = new List<PropertyOwnership>();
    }

    public bool BuyProperty(soSpotProp _soSpotProp)
    {
        if (player.PlayerMoney >= _soSpotProp.GetPrice())
        {
            Debug.Log(player.PlayerName + " bought " + _soSpotProp.SpotName + " for $" + _soSpotProp.GetPrice());
            ListPropertiesOwned.Add(new PropertyOwnership(_soSpotProp, false, 0, 0));
            player.AdjustPlayerMoney(-_soSpotProp.GetPrice());
            AudioManager.PlayMoney();
            _soSpotProp.PropOwner = player;
            Board.Instance.Spots[(int)_soSpotProp.SpotPosition].ChangeCubeColorToOwnerColor(player);
            CanvasManager.Instance.HUD.ButtonManage.interactable = ownsProperty = true;
            return true;
        }
        else
        {
            Debug.Log("Cannot buy property. Player does not have enough money.");
            AudioManager.PlayError();
            return false;
        }
    }

    public bool IsPropOwned(soSpotProp _soSpotProp)
    {
        foreach (PropertyOwnership property in ListPropertiesOwned)
        {
            if (property.so_SpotProp == _soSpotProp) return true;
        }
        return false;
    }

    public void MortgageProperty(soSpotProp _soSpotProp)
    {
        string message = player.PlayerName + " mortgaged " + _soSpotProp.SpotName + "\nfor $" + _soSpotProp.MortgageValue;
        Debug.Log(message);
        AudioManager.PlayMoney();
        player.AdjustPlayerMoney(_soSpotProp.MortgageValue);
        CanvasManager.Instance.HUD.ShowHUDMessage(message, 2f, true);
        _soSpotProp.isMortgaged = true;
        _soSpotProp.MortgagedIcon = Board.Instance.SpawnMortgagedIcon(Board.Instance.Spots[(int)(_soSpotProp.SpotPosition)]);
    }

    public void UnmortgageProperty(soSpotProp _soSpotProp)
    {
        float interest = 1.1f;
        int unmortgagePrice = (int)(_soSpotProp.MortgageValue * interest);
        string message = player.PlayerName + " unmortgaged " + _soSpotProp.SpotName + "\nfor $" + unmortgagePrice;
        Debug.Log(message);
        AudioManager.PlayMoney();
        player.AdjustPlayerMoney(-unmortgagePrice);
        CanvasManager.Instance.HUD.ShowHUDMessage(message, 2f, true);
        _soSpotProp.isMortgaged = false;
        Destroy(_soSpotProp.MortgagedIcon);
    }

    public int GetHouseCount(soSpotProp _soSpotProp)
    {
        foreach (PropertyOwnership property in ListPropertiesOwned)
        {
            if (property.so_SpotProp == _soSpotProp) return _soSpotProp.HouseCount;
        }
        return 0;
    }

    public int GetRailCountOwned()
    {
        int rrOwned = 0;
        foreach (PropertyOwnership property in ListPropertiesOwned)
        {
            if (property.so_SpotProp.SpotType == eSpotType.Railroad) return rrOwned++;
        }
        return rrOwned;
    }

    public int GetUtilCountOwned()
    {
        int utilOwned = 0;
        foreach (PropertyOwnership property in ListPropertiesOwned)
        {
            if (property.so_SpotProp.SpotType == eSpotType.Utilities) return utilOwned++;
        }
        return utilOwned;
    }

    public eLightMask GetFirstOwnedPropLightMask()
    {
        if (ListPropertiesOwned.Count != 0)
        {
            return ListPropertiesOwned[0].so_SpotProp.LightMaskGroup;
        }
        else
        {
            return eLightMask.Terminator;
        }
    }
}