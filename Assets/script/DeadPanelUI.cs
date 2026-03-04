using TMPro;
using UnityEngine;

public class DeathUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI currentText; // Current: X
    [SerializeField] private TextMeshProUGUI bestText;    // Best: Y

    void Update()
    {
        if (DeathCounter.Instance == null) return;

        if (currentText != null)
            currentText.text = $"Deaths: {DeathCounter.Instance.Deaths}";

        if (bestText != null)
            bestText.text = $"Best: {DeathCounter.Instance.Best}";
    }
}