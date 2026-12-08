using UnityEngine;

public enum eLightMask { Purple, ReadRail, White, Magenta, PennRail, Orange, Red, BORail, Yellow, Green, ShortRail, Blue, Terminator }

/// <summary>
/// Manager: Handles Environmental Lighting
/// </summary>
public class LightManager : MonoBehaviour
{
    public static LightManager Instance { get; private set; }

    [SerializeField] private Light manageLight;
    [SerializeField] private Light shadeLight;
    [SerializeField] private Light brightLight;
    [SerializeField][NamedArray(typeof(eLightMask))] private Texture[] lightMasks;
    private eLightMask currentLightMask;

    void Awake()
    {
        Instance = this;
    }

    public void ActivateManageLighting(bool _active, eLightMask _lightMask)
    {
        brightLight.gameObject.SetActive(!_active);
        shadeLight.gameObject.SetActive(_active);
        manageLight.gameObject.SetActive(_active);

        if (!_active)
        {
            Board.Instance.SetManageHighlight(_active, eLightMask.Terminator);
            return;
        }
        manageLight.cookie = lightMasks[(int)_lightMask];
        currentLightMask = _lightMask;
        Board.Instance.SetManageHighlight(_active, currentLightMask);
    }

    public void SwitchToNextLightMask()
    {
        currentLightMask++;
        if (currentLightMask == eLightMask.Terminator)
        {
            currentLightMask = 0;
        }
        manageLight.cookie = lightMasks[(int)currentLightMask];
        Board.Instance.SetManageHighlight(true, currentLightMask);
    }
    public void SwitchToPreviousLightMask()
    {
        currentLightMask--;
        if ((int)currentLightMask == -1)
        {
            currentLightMask = eLightMask.Terminator - 1;
        }
        manageLight.cookie = lightMasks[(int)currentLightMask];
        Board.Instance.SetManageHighlight(true, currentLightMask);
    }
}
