using UnityEngine;

public class DeathCounter : MonoBehaviour
{
    public static DeathCounter Instance { get; private set; }
    private const string BestKey = "DEATH_COUNT_BEST";
    public int Deaths { get; private set; }   
    public int Best { get; private set; } 
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        Best = PlayerPrefs.GetInt(BestKey, 0);
        Deaths = 0;
    }
    
    public void StartNewRun()
    {
        Deaths = 0;
    }

    public void AddDeath()
    {
        Deaths++;

        if (Deaths > Best)
        {
            Best = Deaths;
            PlayerPrefs.SetInt(BestKey, Best);
            PlayerPrefs.Save();
        }
    }

    public void ResetBest()
    {
        Best = 0;
        PlayerPrefs.SetInt(BestKey, 0);
        PlayerPrefs.Save();
        Deaths = 0;
    }
}