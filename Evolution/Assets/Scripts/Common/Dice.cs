using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dice : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float dotThreshold = 0.9f;

    public Rigidbody RB => rb;

    private Dictionary<Vector3, int> faceValues = new Dictionary<Vector3, int>
    {
        { Vector3.up, 3 },
        { Vector3.down, 5 },
        { Vector3.forward, 2 },
        { Vector3.back, 6 },
        { Vector3.right, 1 },
        { Vector3.left, 4 }
    };

    public int GetValue()
    {
        float maxDot = -1f;
        int result = 0;

        foreach (var face in faceValues)
        {
            Vector3 worldDirection = transform.TransformDirection(face.Key);

            float dot = Vector3.Dot(worldDirection, Vector3.up);

            if (dot > maxDot)
            {
                maxDot = dot;
                result = face.Value;
            }
        }

        return result;
    }
}
