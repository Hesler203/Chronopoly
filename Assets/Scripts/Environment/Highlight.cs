using UnityEngine;

public class Highlight : MonoBehaviour
{
    public Spot HighlightedSpot;
    public Transform CameraPos;

    public void OnPropHighlightClicked()
    {
        Debug.Log("<color=green>Property Highlight Clicked</color>");
        soSpotProp highlightedProp = HighlightedSpot.so_Spot.GetSpotProp();
        if (PlayerManager.GetCurrentPlayer().mgPropManager.IsPropOwned(highlightedProp))
        {
            Debug.Log("You are owner. Spawn PropManagement Widget");
            AudioManager.PlayClick();
            //TODO pass in the highlighted prop to the SpawnPropManageWidget()
            //instantiate as a child of CenterUI in HUD
        }
        else
        {
            Debug.Log("You do not own this property.");
            AudioManager.PlayError();
        }
    }
}
