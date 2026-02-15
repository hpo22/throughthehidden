using UnityEngine;

public class EndingManager : MonoBehaviour
{
    [Header("Ending Canvases")]
    public GameObject goodEndingCanvas;
    public GameObject badEndingCanvas;

    private int currentClueTotal = 0;

    private void OnEnable()
    {
        if (ClueTrackerRealtimeDB.Instance != null)
        {
            ClueTrackerRealtimeDB.Instance.OnTotalChanged += UpdateClueTotal;
        }
    }

    private void OnDisable()
    {
        if (ClueTrackerRealtimeDB.Instance != null)
        {
            ClueTrackerRealtimeDB.Instance.OnTotalChanged -= UpdateClueTotal;
        }
    }

    private void UpdateClueTotal(int total)
    {
        currentClueTotal = total;
        Debug.Log("Current clue total updated: " + currentClueTotal);
    }

    public void CheckEnding()
    {
        goodEndingCanvas.SetActive(false);
        badEndingCanvas.SetActive(false);

        if (currentClueTotal >= 2)
        {
            goodEndingCanvas.SetActive(true);
        }
        else
        {
            badEndingCanvas.SetActive(true);
        }
    }
}
