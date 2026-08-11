using UnityEngine;

public class LockTransform : MonoBehaviour
{
    private Vector3 startPos;
    private Quaternion startRot;

    private void Awake()
    {
        startPos = transform.position;
        startRot = transform.rotation;
    }

    private void LateUpdate()
    {
        transform.position = startPos;
        transform.rotation = startRot;
    }
}