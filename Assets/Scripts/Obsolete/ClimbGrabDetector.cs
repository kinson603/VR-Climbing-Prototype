using Oculus.Interaction;
using Oculus.Interaction.HandGrab;
using UnityEngine;

public class ClimbGrabDetector : MonoBehaviour
{
    public ClimbingHand climbingHand;

    public HandGrabInteractor handGrabInteractor;

    private bool isGrabbing = false;

    private void Update()
    {
        if (handGrabInteractor.IsGrabbing)
        {
            isGrabbing = true;
            HandleHandGrab();
        } else
        {
            if (isGrabbing) HandleRelease();
        }
    }

    public void HandleHandGrab()
    {
        if (handGrabInteractor.Interactable != null &&
           handGrabInteractor.Interactable.GetComponent<Climbable>())
        {
            climbingHand.StartClimbing();
        }
    }

    public void HandleRelease()
    {
        climbingHand.StopClimbing();
    }
}