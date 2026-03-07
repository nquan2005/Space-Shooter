using UnityEngine;
using UnityEngine.SceneManagement;


public class BattleFlow : MonoBehaviour


{
    public GameObject gameOverUI;
    public GameObject gameWinUI;
    public PlayerHealth playerHealth;
    public GameObject bgMusic;

   void Start()
{
    gameOverUI.SetActive(false);
    gameWinUI.SetActive(false);

    playerHealth.onDead += OnGameOver;
}

    void OnGameOver()
    {
        gameOverUI.SetActive(true);
        bgMusic.SetActive(false);
    }
    void OnGameWin()
{
    gameWinUI.SetActive(true);

    bgMusic.SetActive(false);

    playerHealth.gameObject.SetActive(false);
}
void Update()
{
    if (EnemyHealth.LivingEnemyCount <= 0)
    {
        OnGameWin();
    }
}
public void ReturnToMainMenu()
{
    SceneManager.LoadScene("MenuScene");
}

}