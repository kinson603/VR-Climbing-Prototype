using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public enum PathType
{
    StraightRoad,
    CurvedRoad,
    Ladders,
    Jumpings,
}

[System.Serializable]
public struct GameOptions
{
    public TMP_Dropdown pathType;
    public TMP_Dropdown height;
    public TMP_Dropdown pathWidth;
    public TMP_Dropdown ambience;
    public TMP_Dropdown wind;
    public TMP_Dropdown guardrail;
}

[System.Serializable]
public struct PlayerSpawn
{
    public int height;
    public Transform spawnPoint;
}

public class GameManager : MonoBehaviour
{
    public PlayerSpawn[] playerSpawns;

    public Transform player;
    public Transform startPosition;
    public GameObject roadParent;

    public AudioSource ambienceAudioSource;
    public AudioSource windAudioSource;

    public GameOptions[] settingPanels;

    public UnityEvent OnRestart;

    private bool testMode = false;

    private PathType currentRoad = PathType.StraightRoad;
    private float currentHeight = 75;
    private int currentPathWidth = 0;
    private bool enableGuardrail = true;

    private float restartDelay = 3f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (GameOptions options in settingPanels)
        {
            options.pathType.onValueChanged.AddListener(OnPathTypeChanged);
            options.height.onValueChanged.AddListener(OnHeightChanged);
            options.pathWidth.onValueChanged.AddListener(OnPathWidthChanged);
            options.ambience.onValueChanged.AddListener(OnAmbienceToggled);
            options.wind.onValueChanged.AddListener(OnWindToggled);
            options.guardrail.onValueChanged.AddListener(OnGuardrailToggled);
        }
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void OnPathTypeChanged(int value)
    {
        switch (value)
        {
            case 0:
                currentRoad = PathType.StraightRoad;
                break;
            case 1:
                currentRoad = PathType.CurvedRoad;
                break;
            case 2:
                currentRoad = PathType.Ladders;
                break;
            case 3:
                currentRoad = PathType.Jumpings;
                break;
        }
        foreach (GameOptions options in settingPanels)
        {
            options.pathType.value = value;
        }
    }

    private void OnHeightChanged(int value)
    {
        switch (value)
        {
            case 0:
                currentHeight = 75;
                break;
            case 1:
                currentHeight = 150;
                break;
            case 2:
                currentHeight = 200;
                break;
            case 3:
                currentHeight = 300;
                break;
            case 4:
                currentHeight = 500;
                break;
        }
        foreach (GameOptions options in settingPanels)
        {
            options.height.value = value;
        }
    }

    private void OnPathWidthChanged(int value)
    {
        currentPathWidth = value;
        foreach (GameOptions options in settingPanels)
        {
            options.pathWidth.value = value;
        }
    }

    private void OnAmbienceToggled(int value)
    {
        ambienceAudioSource.enabled = value == 0;
        foreach (GameOptions options in settingPanels)
        {
            options.ambience.value = value;
        }
    }
    private void OnWindToggled(int value)
    {
        windAudioSource.enabled = value == 0;
        foreach (GameOptions options in settingPanels)
        {
            options.wind.value = value;
        }
    }
    private void OnGuardrailToggled(int value)
    {
        enableGuardrail = value == 0;
        foreach (GameOptions options in settingPanels)
        {
            options.guardrail.value = value;
        }
    }


    public void ApplyRoadChanges()
    {
        Debug.Log($"ApplyRoadChanges: {currentRoad.ToString() + currentPathWidth + ((currentRoad == PathType.StraightRoad || currentRoad == PathType.CurvedRoad) && enableGuardrail ? "guardrail" : "")}");
        foreach (var item in FindInactiveChildrenWithTag(roadParent, "Road"))
        {
            item.SetActive(item.name == (currentRoad.ToString() + currentPathWidth + 
                ((currentRoad == PathType.StraightRoad || currentRoad == PathType.CurvedRoad) && enableGuardrail ? "guardrail" : "")));
        }
        foreach (PlayerSpawn playerSpawn in playerSpawns)
        {
            if (playerSpawn.height == currentHeight)
            {
                startPosition = playerSpawn.spawnPoint;
                player.SetPositionAndRotation(startPosition.position, startPosition.rotation);
                break;
            }
        }

    }

    public List<GameObject> FindInactiveChildrenWithTag(GameObject parent, string tag)
    {
        List<GameObject> matchingObjects = new List<GameObject>();

        // The 'true' parameter tells Unity to include inactive objects
        Transform[] children = parent.GetComponentsInChildren<Transform>(true);

        foreach (Transform child in children)
        {
            if (child.CompareTag(tag) && child.gameObject != parent)
            {
                matchingObjects.Add(child.gameObject);
            }
        }
        return matchingObjects;
    }

    public void Restart()
    {
        StartCoroutine(DelayRestart(restartDelay));
    }

    IEnumerator DelayRestart(float duration)
    {
        Debug.Log("Player loses");
        yield return new WaitForSeconds(duration);
        player.SetPositionAndRotation(startPosition.position, startPosition.rotation);
        OnRestart?.Invoke();
    }
}
