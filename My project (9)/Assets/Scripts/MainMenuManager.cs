using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private float actionDelay = 0.2f;

    public void PlayGame()
    {
        DOVirtual.DelayedCall(actionDelay, () =>
        {
            SceneManager.LoadScene("SampleScene");
        });
    }

    public void OpenSettings()
    {
        DOVirtual.DelayedCall(actionDelay, () =>
        {
            settingsPanel.SetActive(true);
        });
    }

    public void CloseSettings()
    {
        DOVirtual.DelayedCall(actionDelay, () =>
        {
            settingsPanel.SetActive(false);
        });
    }

    public void QuitGame()
    {
        DOVirtual.DelayedCall(actionDelay, () =>
        {
            Debug.Log("Oyundan çıkıldı!");
            Application.Quit();
        });
    }
}