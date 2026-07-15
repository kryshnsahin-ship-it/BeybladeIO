using UnityEngine;
using System.Linq;
using TMPro;

public class LeaderboardUI : MonoBehaviour
{
    public TMP_Text[] rows;
    public float refreshInterval = 1f;

    void Start()
    {
        InvokeRepeating(nameof(Refresh), 0f, refreshInterval);
    }

    void Refresh()
    {
        var players = FindObjectsByType<PlayerProgression>(FindObjectsSortMode.None)
            .OrderByDescending(p => p.currentSides)
            .ToList();

        for (int i = 0; i < rows.Length; i++)
        {
            if (i < players.Count)
            {
                rows[i].gameObject.SetActive(true);
                rows[i].text = $"{i + 1}. {players[i].gameObject.name} — {players[i].currentSides} köþe";
            }
            else
            {
                rows[i].gameObject.SetActive(false);
            }
        }
    }
}