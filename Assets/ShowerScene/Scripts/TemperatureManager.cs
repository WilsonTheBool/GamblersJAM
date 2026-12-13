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

    private float totalFlow;

    [SerializeField] private ParticleSystem waterParticles;
    [SerializeField] private float maxEmission = 250f;

    [SerializeField] private AudioSource waterAudio;
    [SerializeField] private float maxVolume = 1f;

    [SerializeField] private float winnngTime = 3f;
    private float winningTimer = 0f;
    private bool won = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentTemperature = GetTemperature();
    }

    // Update is called once per frame
    void Update()
    {
        if (won) return;
        targetTemperature = GetTemperature();

        currentTemperature = Mathf.Lerp(
            currentTemperature,
            targetTemperature,
            1f - Mathf.Exp(-responseSpeed * Time.deltaTime)
        );

        UpdateUI();
        UpdateWater();

        if (Mathf.RoundToInt(currentTemperature) == 11 &&
        Mathf.RoundToInt(hot.Opening * 10 + cold.Opening * 10) == 11)
        {
            winningTimer += Time.deltaTime;
            Debug.Log(winningTimer);
            if (winningTimer >= winnngTime)
            {
                won = true;
                Debug.Log("Won");
                // Winning logic
            }
        }
        else
        {
            winningTimer = 0f;
        }

        //Debug.Log("Current Temperature: " + currentTemperature);
    }

    private float GetTemperature()
    {
        totalFlow = hot.Opening + cold.Opening;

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

    void UpdateWater()
    {
        ParticleSystem.EmissionModule emission = waterParticles.emission;
        emission.rateOverTime = Mathf.Clamp01(totalFlow / 2f) * maxEmission;
        waterAudio.volume = Mathf.Clamp01(totalFlow / 2f) * maxVolume;
    }
}
