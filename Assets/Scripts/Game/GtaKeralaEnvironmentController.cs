using UnityEngine;

public enum GtaKeralaWeather
{
    Clear = 0,
    Monsoon = 1,
    Mist = 2
}

[DisallowMultipleComponent]
public class GtaKeralaEnvironmentController : MonoBehaviour
{
    [SerializeField] Light sun;
    [SerializeField, Range(0f, 1f)] float timeOfDay = 0.35f;
    [SerializeField, Min(60f)] float fullDayLengthSeconds = 900f;
    [SerializeField] bool runDayNightCycle = true;
    [SerializeField] GtaKeralaWeather weather = GtaKeralaWeather.Clear;

    public float TimeOfDay => timeOfDay;
    public GtaKeralaWeather Weather => weather;
    public string WeatherName => weather.ToString().ToUpperInvariant();

    void Awake()
    {
        if (!sun) sun = RenderSettings.sun;
        if (!sun)
        {
            Light[] lights = FindObjectsOfType<Light>();
            foreach (Light candidate in lights)
            {
                if (candidate.type == LightType.Directional)
                {
                    sun = candidate;
                    break;
                }
            }
        }
        if (sun) RenderSettings.sun = sun;
        ApplyEnvironment();
    }

    void Update()
    {
        if (!runDayNightCycle || !Application.isPlaying) return;
        timeOfDay = Mathf.Repeat(timeOfDay + Time.deltaTime / fullDayLengthSeconds, 1f);
        ApplyEnvironment();
    }

    public void SetTimeOfDay(float value)
    {
        timeOfDay = Mathf.Repeat(value, 1f);
        ApplyEnvironment();
    }

    public void SetWeather(int value)
    {
        weather = (GtaKeralaWeather)Mathf.Clamp(value, 0, 2);
        ApplyEnvironment();
    }

    public void SetWeather(GtaKeralaWeather value)
    {
        weather = value;
        ApplyEnvironment();
    }

    void ApplyEnvironment()
    {
        float daylight = Mathf.Clamp01(Mathf.Sin(timeOfDay * Mathf.PI * 2f));
        if (sun)
        {
            sun.transform.rotation = Quaternion.Euler(timeOfDay * 360f - 90f, 165f, 0f);
            sun.intensity = Mathf.Lerp(0.08f, 1.15f, daylight);
            sun.color = Color.Lerp(new Color(0.42f, 0.50f, 0.72f), new Color(1f, 0.91f, 0.78f), daylight);
        }

        RenderSettings.ambientLight = Color.Lerp(new Color(0.10f, 0.13f, 0.20f), new Color(0.55f, 0.56f, 0.53f), daylight);
        RenderSettings.fog = weather != GtaKeralaWeather.Clear;
        RenderSettings.fogColor = weather == GtaKeralaWeather.Mist
            ? new Color(0.67f, 0.72f, 0.73f)
            : new Color(0.43f, 0.49f, 0.52f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = weather == GtaKeralaWeather.Mist ? 0.009f :
            weather == GtaKeralaWeather.Monsoon ? 0.0022f : 0f;
    }
}
