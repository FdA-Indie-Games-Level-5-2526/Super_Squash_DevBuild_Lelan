using UnityEngine;
using System.Collections;

public class Singleton : MonoBehaviour
{
    public static Singleton Instance //Create a static singleton variable.
    {
        get
        {
            return Instance; //Ensures the singleton isn't deleted?
        }
    }

    private static Singleton instance = null;

    //public int Highscore = 0;
    public bool IsPaused = false; //setting up pausing and unpausing functions to be referenced in other scripts.

    void Awake()
    {
        if (instance)
        {
            DestroyImmediate(gameObject); //If a clone of the singleton object is detected, destroy it.
            return;
        }

        instance = this; //?

        DontDestroyOnLoad(gameObject);
        Debug.Log("Singleton Created"); //Singleton currently isn't being created...
    } 
}
