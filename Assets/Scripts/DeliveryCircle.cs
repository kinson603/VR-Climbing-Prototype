using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[System.Serializable]
public struct DeliveryItem
{
    public string name;
    public Transform startLocation;
}

public class DeliveryCircle : MonoBehaviour
{
    public Toolbox[] targetItems;

    public GameObject RestartButton;

    private List<GameObject> currentItems = new List<GameObject>();

    private void OnTriggerEnter(Collider other)
    {
        foreach (var target in targetItems)
        {
            if (other.name == target.name)
            {
                if (!currentItems.Exists((GameObject item) => item.name.Equals(other.name)))
                {
                    currentItems.Add(other.gameObject);
                    if (currentItems.Count == targetItems.Length)
                    {
                        Timer.instance.StopTimer();
                        RestartButton.SetActive(true);
                    }
                    break;
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (currentItems.Exists((GameObject item) => item.name.Equals(other.name)))
        {
            currentItems.Remove(other.gameObject);
        }
    }
    
    public void ResetAll()
    {
        foreach (Toolbox target in targetItems)
        {
           target.ResetLocation();
        }
        RestartButton.SetActive(false);
        currentItems.Clear();
    }
}
