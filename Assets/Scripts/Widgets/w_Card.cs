using UnityEngine;
using UnityEngine.UI;

public class w_Card : MonoBehaviour
{
    public soCard so_Card;
    public Image CardArtImage;

    public void InitWidget(soCard _soCard)
    {
        so_Card = _soCard;
        CardArtImage.sprite = so_Card.CardArt;
    }

    public void OnCardClicked()
    {
        Debug.Log("<color=green>OnCardClicked</color>");
        so_Card.ActivateCardEffect(PlayerManager.GetCurrentPlayer());
        Destroy(this.gameObject);
    }
}
