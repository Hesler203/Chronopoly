using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Canvas: Input: manages HUD buttons' inputs & stats display
/// </summary>
public class HUD : MonoBehaviour
{
    [Header("TopUI Widget SpawnArea")]
    public RectTransform GroupPlayerTabs;

    public TMP_Text HUDMessage;
    public Image ImageMessageBG;

    [Header("CenterUI Widget SpawnArea")]
    public RectTransform CenterWidgetSpawnPoint;
    public GameObject ManageArrows;

    [Header("BottomUI ButtonGroups")]
    [Header("TurnChoices")]
    public GameObject TurnChoices;
    public GameObject ButtonRoll;
    public GameObject ButtonEndTurn;
    public Button ButtonManage;
    [Header("ManageChoices")]
    public GameObject ManageChoices;

    public void InitCanvas()
    {
        //PlayerManager.Instance.DetermineTurnOrder();
        ButtonManage.interactable = PlayerManager.GetCurrentPlayer().mgPropManager.ownsProperty;
        SetRollDiceButton(true);
        HUDMessage.gameObject.SetActive(false);
        ImageMessageBG.gameObject.SetActive(false);

        for (int i = 0; i < PlayerManager.Instance.Players.Length; i++)
        {
            if (PlayerManager.Instance.Players[i].soPlayerType.PlayerType != ePlayerType.none)
            {
                w_HUD wHUD = Instantiate(Resources.Load<GameObject>("Widgets/w_PlayerTab"), GroupPlayerTabs).GetComponent<w_HUD>();
                wHUD.InitWidget(PlayerManager.Instance.Players[i]);
            }
        }
    }

    public void SetRollDiceButton(bool _active, bool _isTurnEnd = false)
    {
        ButtonRoll.SetActive(_active);
        ButtonEndTurn.SetActive(!_active);
        if (_isTurnEnd)
        {
            DiceManager.Instance.ResetDice(_isTurnEnd, DiceManager.Instance.Die1);
            DiceManager.Instance.ResetDice(_isTurnEnd, DiceManager.Instance.Die2);
        }
    }

    public void ShowHUDMessage(string _message, float _duration, bool _isMoving = false)
    {
        HUDMessage.text = _message;
        HUDMessage.gameObject.SetActive(true);
        ImageMessageBG.gameObject.SetActive(true);
        StartCoroutine(HideHUDMessage(_duration, _isMoving));
    }

    public IEnumerator HideHUDMessage(float _duration, bool _isMoving = false)
    {
        yield return new WaitForSeconds(_duration);

        HUDMessage.gameObject.SetActive(false);
        ImageMessageBG.gameObject.SetActive(false);
        EvaluateEndTurn(_isMoving);
    }

    public void EvaluateEndTurn(bool _isMoving = false)
    {
        if (!_isMoving)
        {
            TurnChoices.SetActive(true);
            CameraManager.SetCurrentCamera(eCameraPosition.main);
        }
        SetRollDiceButton(DiceManager.Instance.DoublesRolled);
    }

    public void OnEndTurnClicked()
    {
        Debug.Log("<color=green>OnEndTurnClicked</color>");
        AudioManager.PlayClick();
        CameraManager.SetCurrentCamera(eCameraPosition.main);
        PlayerManager.Instance.AdvanceToNextPlayer();
    }

    public void OnRollClicked()
    {
        Debug.Log("<color=green>OnRollClicked</color>");
        AudioManager.PlayClick();
        StartCoroutine(DiceManager.Instance.RollDice());
        TurnChoices.SetActive(false);
    }

    public void OnTradeClicked()
    {
        Debug.Log("<color=green>OnTradeClicked</color>");
        AudioManager.PlayClick();
        //TODO
    }

    public void OnManageClicked()
    {
        Debug.Log("<color=green>OnManageClicked</color>");
        AudioManager.PlayClick();
        //TODO

        eLightMask ownedPropLightMask = PlayerManager.GetCurrentPlayer().mgPropManager.GetFirstOwnedPropLightMask();
        if (ownedPropLightMask != eLightMask.Terminator)
        {
            TurnChoices.SetActive(false);
            ManageChoices.SetActive(true);
            ManageArrows.SetActive(true);
            LightManager.Instance.ActivateManageLighting(true, ownedPropLightMask);
        }
        else
        {
            Debug.Log("No properties owned.");
            AudioManager.PlayError();
        }
    }

    public void OnLeftManageArrowClicked()
    {
        Debug.Log("Next Light Group ");
        LightManager.Instance.SwitchToNextLightMask();
    }

    public void OnRightManageArrowClicked()
    {
        Debug.Log("Previous Light Group ");
        LightManager.Instance.SwitchToPreviousLightMask();
    }

    public void OnBackClicked()
    {
        Debug.Log("<color=green>Back Clicked</color>");
        AudioManager.PlayClick();
        TurnChoices.SetActive(true);
        ManageChoices.SetActive(false);
        ManageArrows.SetActive(false);
        LightManager.Instance.ActivateManageLighting(false, eLightMask.Terminator);
    }

    public void OnLogClicked()
    {
        Debug.Log("<color=green>OnLogClicked</color>");
        AudioManager.PlayClick();
        //TODO
    }

    public void OnPauseClicked()
    {
        Debug.Log("<color=green>OnPauseClicked</color>");
        AudioManager.PlayClick();
        CanvasManager.Instance.HideCanvasHUD();
        //TODO replace with animation trigger
        CanvasManager.Instance.ShowCanvasPause(); // canvasPause growAnim triggered
    }

    public void OnExitClicked()
    {
        Debug.Log("<color=green>OnExitClicked</color>");
        AudioManager.PlayClick();
        Destroy(PlayerManager.Instance.gameObject);
        SceneMgr.Instance.LoadScene(eScene.FrontEnd);
    }
}