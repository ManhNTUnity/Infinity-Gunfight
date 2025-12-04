using UnityEngine;

public class GameManager : MonoBehaviour
{
    static public GameManager Instance { get; private set; }

    public int killEnemyScore;
    public int killPlayerScore;

    private void Awake()
    {
        Instance = this;
        killEnemyScore = 0;
        killPlayerScore = 0;
    }

    public void ResetScores()
    {
        killEnemyScore = 0;
        killPlayerScore = 0;
    }


}
