using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int killCount = 0;

    void Awake()
    {
        instance = this;
    }

    public void AddKill()
    {
        killCount++;
        Debug.Log("Kills: " + killCount);
    }
}
