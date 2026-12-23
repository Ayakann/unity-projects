using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [Header("Score Settings")]
    public int score = 0;
    public TMP_Text scoreText;

    [Header("Doors Settings")]
    public GameObject door1;
    public GameObject door2;

    [Header("Audio")]
    public AudioClip winSound;
    private AudioSource audioSource;

    private bool door1Opened = false;
    private bool door2Opened = false;
    private bool winTriggered = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        UpdateScoreUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
        CheckDoors();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null && !winTriggered)
        {
            scoreText.text = "Score: " + score;
        }
    }

    void CheckDoors()
    {
        if (score >= 3 && door1 != null && !door1Opened)
        {
            door1.SetActive(false);
            door1Opened = true;
        }

        if (score >= 6 && door2 != null && !door2Opened)
        {
            door2.SetActive(false);
            door2Opened = true;
        }

        if (score >= 9 && scoreText != null && !winTriggered)
        {
            scoreText.text = "YOU WIN!!!";
            winTriggered = true;

            if (winSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(winSound);
            }
        }
    }
}