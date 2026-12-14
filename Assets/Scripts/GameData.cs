using UnityEngine;

public static class GameData
{
    public static int Seed;

    public static void NouvelleSeed()
    {
        Seed = Random.Range(1, 10);
        Debug.Log("nouvelle seed : "+ Seed);
    }
}
