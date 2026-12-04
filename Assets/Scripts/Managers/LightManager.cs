using UnityEngine;

public enum eLightMask { Purple, ReadRail, White, Magenta, PennRail, Orange, Red, BORail, Yellow, Green, ShortRail, Blue, Terminator }

/// <summary>
/// Manager: Handles Environmental Lighting
/// </summary>
public class LightManager : MonoBehaviour
{
    public LightManager Instance { get; private set; }

    [SerializeField] private Light manageLight;
    [SerializeField] private Light shadeLight;
    [SerializeField] private Light brightLight;
    [SerializeField] private Texture[] lightMasks;

    public eLightMask CurrentLightMask;

    void Awake()
    {
        Instance = this;
    }

    public void ActivateManageLighting(bool _active, eLightMask _lightMask = eLightMask.Terminator)
    {
        brightLight.gameObject.SetActive(!_active);
        shadeLight.gameObject.SetActive(_active);
        manageLight.gameObject.SetActive(_active);
        if (_active)
        {
            manageLight.cookie = lightMasks[(int)_lightMask];
        }
    }
}
