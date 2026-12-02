using UnityEngine;

public class Spot : MonoBehaviour
{
    public soSpot so_Spot;
    public GameObject CubeOwnerColor;

    public void ChangeCubeColorToOwnerColor(Player owner)
    {
        if (PlayerManager.GetPlayerType(owner.PlayerIndex) != ePlayerType.none)
        {
            CubeOwnerColor.SetActive(true);
            CubeOwnerColor.GetComponent<Renderer>().material.color = owner.PlayerColor;
        }
        else
        {
            CubeOwnerColor.SetActive(false);
        }
    }
}
