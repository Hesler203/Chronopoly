using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Die : MonoBehaviour
{
    [System.Serializable]
    public struct DieFace
    {
        public int Value;
        public Transform Center;
    }

    [Header("Dice Configuration")]
    public DieFace[] Faces;
    public Rigidbody Rb { get; private set; }
    public bool isRolling { get; private set; } = true;

    void Awake()
    {
        Rb = GetComponent<Rigidbody>();
    }

    public IEnumerator WaitForRollStop()
    {
        isRolling = true;
        yield return new WaitForSeconds(1.0f);

        while (Rb.linearVelocity.sqrMagnitude > 0.1f && Rb.angularVelocity.sqrMagnitude > 0.1f)
        {
            CameraManager.SetCurrentCamera(eCameraPosition.main, transform);
            yield return new WaitForFixedUpdate();
        }
        isRolling = false;
        Debug.Log("die stop roll");
    }

    public int GetTopFaceValue()
    {
        int topValue = -1;
        float highestDot = -1f;

        foreach (DieFace face in Faces)
        {
            Vector3 faceNormal = (face.Center.position - transform.position);

            float dot = Vector3.Dot(faceNormal, Vector3.up);
            if (dot > highestDot)
            {
                highestDot = dot;
                topValue = face.Value;
            }
        }
        return topValue;
    }
}
