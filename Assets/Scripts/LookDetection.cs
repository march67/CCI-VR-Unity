using UnityEngine;
using TMPro;

public class LookDetection : MonoBehaviour
{
    [Header("Références")]
    public Camera playerCamera;
    public TextMeshProUGUI feedbackText;
    public AudioSource audioSuccess;

    [Header("Configuration")]
    public float rayDistance = 10f;

    private bool aRegardeGauche = false;
    private bool aRegardeDroite = false;
    private bool tacheAccomplie = false;

    void Update()
    {
        if (tacheAccomplie) return;

        // Lance un rayon depuis la caméra
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, rayDistance))
        {
            if (hit.collider.CompareTag("Gauche") && !aRegardeGauche)
            {
                aRegardeGauche = true;
                feedbackText.text = "Bien ! Tu as regardé à gauche";
            }

            if (hit.collider.CompareTag("Droite") && !aRegardeDroite)
            {
                aRegardeDroite = true;
                feedbackText.text = "Bien ! Tu as regardé à droite";
            }
        }

        // Vérifie si les deux conditions sont remplies
        if (aRegardeGauche && aRegardeDroite)
        {
            tacheAccomplie = true;
            feedbackText.text = "Bravo ! Tu peux traverser !";
            audioSuccess.Play();
        }
    }
}