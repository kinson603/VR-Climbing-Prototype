using UnityEngine;

public class ClimbingHand : MonoBehaviour
{
    public int id;
    public Transform playerRoot;
    public HandType handType;

    bool climbing;

    Vector3 lastPosition;

    void Update()
    {
        if (!climbing) return;

        Vector3 delta = transform.position - lastPosition;

        playerRoot.position -= delta;

        lastPosition = transform.position;
    }

    public void StartClimbing()
    {
        Debug.Log("Start Climbing");
        climbing = true;
        lastPosition = transform.position;
    }

    public void StopClimbing()
    {
        Debug.Log("Stop Climbing");
        climbing = false;
    }
}