using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    [Header("—сылки (можно оставить пустыми)")]
    public Light lamp;
    public Renderer lampRenderer;

    [Header("—вечение плафона")]
    public Color emissionColor = new Color(1f, 0.95f, 0.85f);
    public float emissionStrength = 1.3f;

    [Header("ћ€гкое дрожание (почти незаметное)")]
    public Vector2 speedRange = new Vector2(2f, 4f);
    public Vector2 amountRange = new Vector2(0.02f, 0.06f);

    [Header("–едкие провалы (раз в 10-50 секунд)")]
    public Vector2 glitchIntervalRange = new Vector2(10f, 50f);
    public float glitchDuration = 0.15f;
    public float glitchBrightness = 0.4f;

    [Header("—ломанные лампы (редко)")]
    [Range(0f, 1f)] public float brokenChance = 0.08f;
    public float brokenGlitchInterval = 3f;
    public float brokenBrightness = 0.6f;

    Light lightSource;
    float baseIntensity;
    float flickerSpeed;
    float flickerAmount;
    float nextGlitchTime;
    bool broken;
    float noiseOffset;
    float glitchTimer;
    MaterialPropertyBlock block;

    static readonly int EmissionID = Shader.PropertyToID("_EmissionColor");

    void Start()
    {
        // »щем основной свет
        lightSource = lamp;
        if (lightSource == null)
        {
            foreach (Light l in GetComponentsInChildren<Light>())
            {
                if (l.type == LightType.Spot)
                {
                    lightSource = l;
                    break;
                }
            }
        }
        if (lightSource == null)
            lightSource = GetComponentInChildren<Light>();

        if (lightSource == null)
        {
            enabled = false;
            return;
        }

        baseIntensity = lightSource.intensity;

        // »щем свет€щийс€ плафон
        if (lampRenderer == null)
        {
            foreach (Renderer r in GetComponentsInChildren<Renderer>())
            {
                foreach (Material m in r.sharedMaterials)
                {
                    if (m != null && m.IsKeywordEnabled("_EMISSION"))
                    {
                        lampRenderer = r;
                        break;
                    }
                }
                if (lampRenderer != null) break;
            }
        }

        // –азыгрываем характер
        flickerSpeed = Random.Range(speedRange.x, speedRange.y);
        flickerAmount = Random.Range(amountRange.x, amountRange.y);
        noiseOffset = Random.value * 100f;

        broken = Random.value < brokenChance;
        if (broken)
        {
            nextGlitchTime = Random.Range(1f, brokenGlitchInterval);
        }
        else
        {
            nextGlitchTime = Random.Range(glitchIntervalRange.x, glitchIntervalRange.y);
        }
    }

    void Update()
    {
        // ѕлавное дрожание через Perlin noise
        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed + noiseOffset, 0f);
        float multiplier = 1f - flickerAmount + noise * flickerAmount * 2f;

        // –едкие провалы
        if (glitchTimer > 0f)
        {
            glitchTimer -= Time.deltaTime;
            multiplier *= glitchBrightness;
        }
        else
        {
            nextGlitchTime -= Time.deltaTime;
            if (nextGlitchTime <= 0f)
            {
                glitchTimer = glitchDuration * Random.Range(0.5f, 1.5f);
                if (broken)
                {
                    glitchTimer *= Random.Range(1f, 2f);
                    nextGlitchTime = Random.Range(1f, brokenGlitchInterval);
                }
                else
                {
                    nextGlitchTime = Random.Range(glitchIntervalRange.x, glitchIntervalRange.y);
                }
            }
        }

        if (broken)
            multiplier *= brokenBrightness;

        // ѕлавное изменение интенсивности (lerp дл€ м€гкости)
        float targetIntensity = baseIntensity * multiplier;
        lightSource.intensity = Mathf.Lerp(lightSource.intensity, targetIntensity, Time.deltaTime * 8f);

        // ѕлафон синхронно
        if (lampRenderer != null)
        {
            if (block == null)
                block = new MaterialPropertyBlock();

            block.SetColor(EmissionID, emissionColor * (emissionStrength * multiplier));
            lampRenderer.SetPropertyBlock(block);
        }
    }
}