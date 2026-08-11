using Oculus.Interaction;
using UnityEngine;

public class Climbable : MonoBehaviour
{
    [SerializeField]
    private Grabbable _grabbable;

    private bool _isGrabbed;

    private void OnEnable()
    {
        _grabbable.WhenPointerEventRaised += HandlePointerEvent;
    }

    private void OnDisable()
    {
        _grabbable.WhenPointerEventRaised -= HandlePointerEvent;
    }

    public void HandlePointerEvent(PointerEvent evt)
    {
        switch (evt.Type)
        {
            case PointerEventType.Select:
                _isGrabbed = true;
                //Debug.Log("Grabbed");
                break;

            case PointerEventType.Unselect:
                _isGrabbed = false;
                //Debug.Log("Released");
                break;
        }
    }
    public bool IsGrabbed => _isGrabbed;
}