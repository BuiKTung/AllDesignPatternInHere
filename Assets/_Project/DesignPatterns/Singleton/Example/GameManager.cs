using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    protected override void Awake()
    {
        base.Awake();
        InitializeGameManager();
    }

    private static void InitializeGameManager()
    {
        Debug.Log("Game Manager Awake");
    }
}
