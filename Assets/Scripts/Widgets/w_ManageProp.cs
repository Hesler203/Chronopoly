using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class w_ManageProp : MonoBehaviour
{
    public TMP_Text ActionMessage;
    public TMP_Text ActionMessageShadow;
    public Image PropImage;
    public TMP_Text PropStats;
    public Image OwnerPlayerColorImage;
    public Image OwnerPlayerPieceImage;
    public Button MortgageButton;
    public Button UnMortgageButton;

    private soSpotProp so_SpotProp;
    private Player player;

    public void InitWidget(soSpotProp _soSpotProp)
    {
        so_SpotProp = _soSpotProp;
        player = PlayerManager.GetCurrentPlayer();
        ActionMessage.text = "MANAGE PROPERTY";
        ActionMessageShadow.text = "MANAGE PROPERTY";
        PropImage.sprite = so_SpotProp.SpotArt;
        UnMortgageButton.gameObject.SetActive(so_SpotProp.isMortgaged);
        MortgageButton.gameObject.SetActive(!so_SpotProp.isMortgaged);
        MortgageButton.interactable = player.mgPropManager.IsPropOwned(so_SpotProp);
        UnMortgageButton.interactable = player.mgPropManager.IsPropOwned(so_SpotProp);
        PopulatePropStats();
    }

    private void PopulatePropStats()
    {
        OwnerPlayerColorImage.color = so_SpotProp.PropOwner.PlayerColor;
        OwnerPlayerPieceImage.sprite = so_SpotProp.PropOwner.soPlayerPiece.PlayerPieceArt;

        PropStats.text = "Owned by: \n\n\n\n" + "Landed on " + so_SpotProp.TimesLandedOn + " time(s)" +
                            "\nCurrent rent: $" + so_SpotProp.GetRent(so_SpotProp.HouseCount) + "\nIncome: $" + so_SpotProp.IncomeGenerated +
                            "\nInvestment: $" + so_SpotProp.TotalInvestment + "\nGroup income: $" + so_SpotProp.GroupIncomeGenerated +
                            "\nGroup investment: $" + so_SpotProp.GroupTotalInvestment;
    }

    public void OnBackClicked()
    {
        Debug.Log("<color=green>On Back Clicked</color>");
        AudioManager.PlayClick();
        CanvasManager.Instance.HUD.ManageChoices.SetActive(true);
        Destroy(this.gameObject);
    }

    public void OnMortgageClicked()
    {
        Debug.Log("<color=green>On Mortgage Clicked</color>");
        player.mgPropManager.MortgageProperty(so_SpotProp);
        CanvasManager.Instance.HUD.ManageChoices.SetActive(true);
        Destroy(this.gameObject);
    }

    public void OnUnMortgageClicked()
    {
        Debug.Log("<color=green>On Unmortgage Clicked</color>");
        player.mgPropManager.UnmortgageProperty(so_SpotProp);
        CanvasManager.Instance.HUD.ManageChoices.SetActive(true);
        Destroy(this.gameObject);
    }
}
