using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Planet : MonoBehaviour
{
    //[Range(0.25f, 1f)]
    [Tooltip("Lower is harder")]
    public float DifficultyMultiplier;
}
