using UnityEngine;
using TMPro;

public class TemperatureManager : MonoBehaviour
{
    [Header("Knobssss")]
    [SerializeField] private KnobScript cold;
    [SerializeField] private KnobScript hot;

    [Header("Temperature Settings")]
    [SerializeField] private float hotTemperature = 45f;
    [SerializeField] private float coldTemperature = -10f;
    [SerializeField] private float responseSpeed = 2f;

    private float currentTemperature;
    [SerializeField] private float targetTemperature;

    
    [SerializeField] private TMP_Text temperatureText;
    [SerializeField] private TMP_Text flowText;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentTemperature = GetTemperature();
    }

    // Update is called once per frame
    void Update()
    {
        targetTemperature = GetTemperature();

        currentTemperature = Mathf.Lerp(
            currentTemperature,
            targetTemperature,
            1f - Mathf.Exp(-responseSpeed * Time.deltaTime)
        );

        UpdateUI();

        //Debug.Log("Current Temperature: " + currentTemperature);
    }

    private float GetTemperature()
    {
        float totalFlow = hot.Opening + cold.Opening;

        return totalFlow == 0f ? 0f : (
            hot.Opening * hotTemperature +
            cold.Opening * coldTemperature
        ) / totalFlow;
    }

    void UpdateUI()
    {
        temperatureText.text = $"Temperature: {Mathf.RoundToInt(currentTemperature)}°";
        flowText.text = $"Preassure: {Mathf.RoundToInt(hot.Opening*10 + cold.Opening*10)} Pa";
    }
}
