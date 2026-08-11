using UnityEngine;

public class Toolbox : MonoBehaviour
{
    public Transform startLocation;

    public void ResetLocation()
    {
        transform.SetPositionAndRotation(startLocation.position, startLocation.rotation);
    }
}
