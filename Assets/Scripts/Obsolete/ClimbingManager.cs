using System.Collections.Generic;
using UnityEngine;
public enum HandType
{
    Left,
    Right
}


public class ClimbingManager : MonoBehaviour
{
    public static ClimbingManager instance;

    public Transform playerRoot;
    public ClimbingHand[] hands;

    private HandType currentHand;
    private Transform activeHandTransform;
    private bool climbing;
    private Vector3 lastHandPosition;

    private void Awake()
    {
        if (instance == null) instance = this;
    }

    private void Start()
    {
        if (playerRoot == null) playerRoot = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (!climbing) return;
        Vector3 handDelta =
            activeHandTransform.position - lastHandPosition;

        playerRoot.position -= handDelta;

        lastHandPosition = activeHandTransform.position;

    }

    public void StartClimb(int id)
    {
        foreach (ClimbingHand hand in hands)
        {
            if (hand.id == id)
            {
                climbing = true;
                currentHand = hand.handType;
                activeHandTransform = hand.transform;
                lastHandPosition = hand.transform.position;
            }
        }
        }

    public void StopClimb()
    {
        climbing = false;
    }

}
