using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static string currentEncounter = "";

    public static HashSet<string> completedEncounters = new HashSet<string>();
}