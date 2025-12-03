using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // [필수] 씬 재시작을 위해 필요

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Resource Settings")]
    public float currentMoney = 0;
    public float maxMoney = 1000;
    public float moneyIncreaseRate = 50f;

    [Header("UI References")]
    public Text moneyText;
    public GameObject gameOverPanel; // [추가] 게임 오버 패널
    public Text resultText;          // [추가] 승리/패배 글자

    private bool isGameOver = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Update()
    {
        if (isGameOver) return; // 게임 끝나면 돈 안 오름

        if (currentMoney < maxMoney)
        {
            currentMoney += moneyIncreaseRate * Time.deltaTime;
        }
        if (moneyText != null)
        {
            moneyText.text = (int)currentMoney + " / " + (int)maxMoney + " G";
        }
    }

    public bool TrySpendMoney(int cost)
    {
        if (currentMoney >= cost)
        {
            currentMoney -= cost;
            return true;
        }
        return false;
    }

    // [핵심] 게임 오버 처리 함수
    public void GameOver(bool isPlayerWin)
    {
        if (isGameOver) return; // 이미 끝났으면 무시
        isGameOver = true;

        // 1. 시간을 멈춤 (유닛들 정지)
        Time.timeScale = 0;

        // 2. 패널 켜기
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);

            if (isPlayerWin)
            {
                resultText.text = "VICTORY!";
                resultText.color = Color.cyan; // 승리는 파란색
            }
            else
            {
                resultText.text = "DEFEAT...";
                resultText.color = Color.red; // 패배는 빨간색
            }
        }
    }

    // [추가] 재시작 버튼이 누를 함수
    public void RetryGame()
    {
        // 멈춘 시간을 다시 흐르게 함 (중요!)
        Time.timeScale = 1;
        // 현재 씬을 다시 로드 (초기화)
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}