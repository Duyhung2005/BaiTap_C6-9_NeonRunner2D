using UnityEngine;
using TMPro;

public class TimerUI : MonoBehaviour
{
    [SerializeField] private TMP_Text timeText;
    private float elapsed;

    private void Update()
    {
        elapsed += Time.deltaTime;
        if (timeText != null)
            timeText.text = $"Time: {elapsed:0.0}s";
    }
}