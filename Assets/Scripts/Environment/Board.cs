using UnityEngine;

/// <summary>
/// Data (read): Holds the board spots that players can land on
/// </summary
public class Board : MonoBehaviour
{
    public static Board Instance;

    [NamedArray(typeof(ePos))] public Spot[] Spots;
    [SerializeField][NamedArray(typeof(eLightMask))] private GameObject[] highlightGroups;

    public const int SALARY = 200;

    void Awake()
    {
        Instance = this;
    }

    public static soSpot GetSpot(ePos _pos)
    {
        return Instance.Spots[(int)_pos].so_Spot;
    }

    public void SetManageHighlight(bool _active, eLightMask _lightMask)
    {
        foreach (GameObject highlightGroup in highlightGroups)
        {
            highlightGroup.SetActive(false);
        }

        if (!_active)
        {
            CameraManager.SetCurrentCamera(eCameraPosition.main);
            return;
        }

        GameObject currentHighlightGroup = highlightGroups[(int)_lightMask];
        currentHighlightGroup.SetActive(_active);
        CameraManager.SetCurrentCamera(eCameraPosition.overhead, currentHighlightGroup.GetComponentInChildren<Highlight>().CameraPos);
    }

    public GameObject SpawnMortgagedIcon(Spot _spot)
    {
        SpriteRenderer iconSprite = Instantiate(Resources.Load<GameObject>("Prefabs/MortgagedIcon"), _spot.transform).GetComponent<SpriteRenderer>();
        Color color = PlayerManager.GetCurrentPlayer().PlayerColor;
        color.a = 0.85f;
        iconSprite.color = color;
        return iconSprite.gameObject;
    }
}