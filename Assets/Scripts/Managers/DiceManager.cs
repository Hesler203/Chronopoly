using System.Collections;
using UnityEngine;

/// <summary>
/// Manager: controls dice rolling
/// </summary>
public class DiceManager : MonoBehaviour
{
    public static DiceManager Instance;

    [Header("Dice")]
    public Die Die1;
    public Die Die2;
    public Transform RestLocation;
    public float LaunchPointOffset;
    public float LaunchForce;
    public float LaunchTorque;
    public bool isRolling { get; private set; }

    [Header("Cheats")]
    [SerializeField] private bool isRiggedDice;
    [SerializeField] private int riggedDice1;
    [SerializeField] private int riggedDice2;

    [Header("Stats")]
    public bool DoublesRolled;
    public int DoublesCount;

    void Awake()
    {
        Instance = this;
        RestLocation.position = transform.position;
    }

    public void ResetDice(bool isTurnEnd = true, Die _die = null)
    {
        if (isTurnEnd)
        {
            DoublesCount = 0;
            DoublesRolled = false;
        }
        if (_die != null)
        {
            _die.transform.position = RestLocation.position;
            _die.Rb.constraints.HasFlag(RigidbodyConstraints.FreezeAll);
        }
    }

    public IEnumerator RollDice()
    {
        CameraManager.SetCurrentCamera(eCameraPosition.main, transform);
        if (isRolling)
        {
            Die1.gameObject.SetActive(false);
            Die2.gameObject.SetActive(false);
        }
        isRolling = true;

        Die1.gameObject.SetActive(true);
        Die1.Rb.constraints.HasFlag(RigidbodyConstraints.None);
        Die2.gameObject.SetActive(true);
        Die2.Rb.constraints.HasFlag(RigidbodyConstraints.None);

        LaunchDie(Die1);
        LaunchDie(Die2);

        StartCoroutine(WaitForRollingStop());
        yield return new WaitUntil(() => !isRolling);
        yield return new WaitForSeconds(1.0f);
        int totalRoll = DetermineRollResults();
        PlayerManager.GetCurrentPlayer().MvCore.MovePlayer(totalRoll);
    }

    private IEnumerator WaitForRollingStop()
    {
        StartCoroutine(Die1.WaitForRollStop());
        StartCoroutine(Die2.WaitForRollStop());
        while (!(Die1.isRolling == false && Die2.isRolling == false))
        {
            yield return new WaitForFixedUpdate();
        }
        isRolling = false;
        Debug.Log("finished roll");
    }

    private void LaunchDie(Die _die)
    {
        _die.transform.position = RestLocation.position + (Vector3.up * LaunchPointOffset);
        _die.transform.rotation = Random.rotation;
        _die.Rb.linearVelocity = Vector3.zero;
        _die.Rb.angularVelocity = Vector3.zero;
        _die.Rb.AddForce(Vector3.forward * LaunchForce, ForceMode.Impulse);
        _die.Rb.AddTorque(Random.insideUnitSphere * LaunchTorque, ForceMode.Impulse);
    }

    public int DetermineRollResults()
    {
        //int minRoll = 1;
        //int maxRoll = 6;
        //int dice1 = Random.Range(minRoll, ++maxRoll);
        //int dice2 = Random.Range(minRoll, ++maxRoll);

        int dice1 = Die1.GetTopFaceValue();
        int dice2 = Die2.GetTopFaceValue();

        if (isRiggedDice)
        {
            dice1 = riggedDice1;
            dice2 = riggedDice2;
        }

        string message = "Dices rolled: " + dice1 + " & " + dice2;
        CanvasManager.Instance.HUD.ShowHUDMessage(message, 1.5f, true);
        Debug.Log(message);

        int totalRoll = dice1 + dice2;

        if (dice1 == dice2)
        {
            DoublesRolled = true;
            DoublesCount++;
        }
        else
        {
            DoublesRolled = false;
        }

        if (DoublesCount > 2)
        {
            Debug.Log("Go To Jail");
            message = "You rolled doubles 3 times. Go to Jail.";
            CanvasManager.Instance.HUD.ShowHUDMessage(message, 1.5f);
            return -99;
        }

        return totalRoll;
    }
}
