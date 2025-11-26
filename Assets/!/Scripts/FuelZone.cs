using UnityEngine;
using TMPro;

using UnityEngine.SceneManagement;

public class FuelZone : MonoBehaviour
{
    [Header("References")]
    public TextMeshPro promptText;

    [Header("Fuel Settings")]
    public int totalFuelNeeded = 100;
    private int currentFuel = 0;

    void Start()
    {
        if (promptText != null)
        {
            promptText.gameObject.SetActive(true);
            promptText.text = "Fuel:" + currentFuel + " / " + totalFuelNeeded;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("FuelCan"))
        {
            AddFuel(other.gameObject);
        }
    }

    void AddFuel(GameObject fuelCan)
    {
        currentFuel += 10;

        Destroy(fuelCan);

        UpdatePrompt();

        if (currentFuel >= totalFuelNeeded)
        {
            OnFuelComplete();
        }
    }

    void UpdatePrompt()
    {
        if (promptText != null)
        {
            promptText.text = $"Fuel: {currentFuel} / {totalFuelNeeded}";
        }
    }

    void OnFuelComplete()
    {
        if (promptText != null)
        {
            promptText.text = "Ship fully fueled";
        }
        Debug.Log("All fuel cans delivered!");

        SceneManager.LoadScene("Space");
    }
}
