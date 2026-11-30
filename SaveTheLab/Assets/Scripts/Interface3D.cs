using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Interface3D : MonoBehaviour
{
    [SerializeField] private GameObject introPanel;
    [SerializeField] private GameObject outroPanel;
    [SerializeField] private TextMeshProUGUI CrystalText;
    [SerializeField] private TextMeshProUGUI objectiveText;
    [SerializeField] private Button playButton;
    [SerializeField] private Button tryAgainButton;

    private void Awake()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (playButton != null)
            playButton.onClick.AddListener(DemarrerPartie);

        if (tryAgainButton != null && tryAgainButton != playButton)
            tryAgainButton.onClick.AddListener(Reessayer);

        if (introPanel != null)
            introPanel.SetActive(true);

        if (outroPanel != null)
            outroPanel.SetActive(false);
    }

    public void Initialiser(int objectif)
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        ActualiserCrystals(0, objectif);
    }

    public void ActualiserCrystals(int collectees, int objectif)
    {
        int total = Mathf.Max(0, objectif);
        int nombre = Mathf.Clamp(collectees, 0, total);

        if (CrystalText != null)
            CrystalText.text = $"POWER CELLS  {nombre:00} / {total:00}";

        if (objectiveText == null)
            return;

        bool objectifAtteint = nombre >= total;
        objectiveText.text = objectifAtteint
            ? "ALL POWER CELLS SECURED — REACH THE EXIT"
            : "COLLECT ALL POWER CELLS";
        objectiveText.color = objectifAtteint
            ? new Color(0.45f, 1f, 0.76f, 1f)
            : new Color(0.72f, 0.84f, 0.9f, 1f);
    }

    public void AfficherOutro()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (outroPanel != null)
            outroPanel.SetActive(true);
    }

    private void DemarrerPartie()
    {
        if (introPanel != null)
            introPanel.SetActive(false);

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Reessayer()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
