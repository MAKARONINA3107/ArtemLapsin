using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LockGameManager : MonoBehaviour
{
    [Header("UI Ссылки (TMP)")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI pin1Text;
    public TextMeshProUGUI pin2Text;
    public TextMeshProUGUI pin3Text;
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("Настройки игры")]
    public float startTime = 60f;
    public int[] initialPins = { 3, 3, 7 };
    public int[] targetPins = { 5, 5, 5 };

    [Header("Настройки инструментов (Изменения пинов)")]
    public int[] tool1Changes = { 2, 2, -2 };
    public int[] tool2Changes = { -1, 2, -1 };
    public int[] tool3Changes = { -1, 1, 1 };

    private int[] currentPins;
    private float currentTime;
    private bool isGameActive = false;

    void Start()
    {
        ResetGame();
    }

    void Update()
    {
        if (!isGameActive) return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0)
        {
            currentTime = 0;
            LoseGame();
        }

        UpdateTimerUI();
    }

    public void UseTool1() { ApplyTool(tool1Changes); }
    public void UseTool2() { ApplyTool(tool2Changes); }
    public void UseTool3() { ApplyTool(tool3Changes); }

    private void ApplyTool(int[] changes)
    {
        if (!isGameActive) return;

        for (int i = 0; i < 3; i++)
        {
            currentPins[i] = Mathf.Clamp(currentPins[i] + changes[i], 0, 10);
        }

        UpdatePinsUI();
        CheckWinCondition();
    }

    private void CheckWinCondition()
    {
        if (currentPins[0] == targetPins[0] &&
            currentPins[1] == targetPins[1] &&
            currentPins[2] == targetPins[2])
        {
            WinGame();
        }
    }

    private void WinGame()
    {
        isGameActive = false;
        winPanel.SetActive(true);
    }

    private void LoseGame()
    {
        isGameActive = false;
        losePanel.SetActive(true);
    }

    private void UpdateTimerUI()
    {
        // Используем TMP для вывода текста
        timerText.text = Mathf.CeilToInt(currentTime).ToString();
    }

    private void UpdatePinsUI()
    {
        pin1Text.text = currentPins[0].ToString();
        pin2Text.text = currentPins[1].ToString();
        pin3Text.text = currentPins[2].ToString();
    }

    public void ResetGame()
    {
        currentTime = startTime;

        currentPins = new int[3];
        for (int i = 0; i < 3; i++)
        {
            currentPins[i] = initialPins[i];
        }

        winPanel.SetActive(false);
        losePanel.SetActive(false);

        UpdateTimerUI();
        UpdatePinsUI();

        isGameActive = true;
    }
}