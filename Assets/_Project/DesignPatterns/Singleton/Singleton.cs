using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Generic Singleton base class for MonoBehaviour managers.
/// Usage: public class T : Singleton<T> { }
/// </summary>
public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
   public static T Instance {get; private set;}

   protected virtual void Awake()
   {
      if (Instance != null && Instance != this)
      {
         Destroy(gameObject);
         return;
      }
      Instance = this as T;
      DontDestroyOnLoad(gameObject);
      
   }

   protected virtual void OnDestroy()
   {
      if(Instance == this)
         Instance = null;
   }

   protected virtual void OnApplicationQuit()
   {
      Instance = null;
   }
}
