using UnityEngine;

public class Highlight : MonoBehaviour
{
    public Spot HighlightedSpot;
    public Transform CameraPos;

    public void OnPropHighlightClicked()
    {
        Debug.Log("<color=green>Property Highlight Clicked</color>");
        soSpotProp highlightedProp = HighlightedSpot.so_Spot.GetSpotProp();
        if (highlightedProp.PropOwner != null)
        {
            Debug.Log("This property is owned. Spawn PropManagement Widget");
            AudioManager.PlayClick();
            //TODO pass in the highlighted prop to the SpawnPropManageWidget()
            //instantiate as a child of CenterUI in HUD
            CanvasManager.Instance.ShowManagePropWidget(highlightedProp);
        }
        else
        {
            Debug.Log("No one owns this property.");
            AudioManager.PlayError();
        }
    }
}
