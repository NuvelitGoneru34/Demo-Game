using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum MusicContext
{
    None,
    Menu,
    IntroTest,
    Explore,
    Location1,
    Location2,
    Location3,
    Shooting,
    Logic,
    DialogGood,
    DialogBad
}

[System.Serializable]
public class MusicTrack
{
    public AudioClip intro;
    public AudioClip loop;
    [Range(0f, 1f)] public float volume = 0.7f;
}

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Треки")]
    public MusicTrack menuMusic;
    public MusicTrack introTestMusic;
    public MusicTrack exploreMusic;
    public MusicTrack location1Music;
    public MusicTrack location2Music;
    public MusicTrack location3Music;
    public MusicTrack shootingMusic;
    public MusicTrack logicMusic;
    public MusicTrack dialogGoodMusic;
    public MusicTrack dialogBadMusic;

    [Header("Приглушение")]
    [Range(0f, 1f)] public float pauseDuck = 0.15f;
    [Range(0f, 1f)] public float statusDuck = 0.4f;

    AudioSource source;
    MusicContext currentContext;
    float targetVolume;
    float baseVolume;
    bool isPlaying;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
    }

    void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;

        var firstScene = SceneManager.GetActiveScene();
        if (firstScene.name == "Scene_MainMenu")
            Play(MusicContext.Menu);
        else if (firstScene.name == "Scene_01")
            Play(MusicContext.Explore);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Scene_MainMenu")
            Play(MusicContext.Menu);
        else if (scene.name == "Scene_01")
            Play(MusicContext.Explore);
    }

    public void Play(MusicContext context)
    {
        if (context == currentContext && isPlaying) return;
        currentContext = context;

        MusicTrack track = GetTrack(context);
        if (track == null) return;

        baseVolume = track.volume;
        UpdateDuck();

        if (track.intro != null)
        {
            source.clip = track.intro;
            source.volume = targetVolume;
            source.Play();
            isPlaying = true;
            StartCoroutine(PlayIntroThenLoop(track));
        }
        else if (track.loop != null)
        {
            source.clip = track.loop;
            source.volume = targetVolume;
            source.loop = true;
            source.Play();
            isPlaying = true;
        }
    }

    IEnumerator PlayIntroThenLoop(MusicTrack track)
    {
        if (track == null || track.intro == null || track.loop == null) yield break;

        yield return new WaitForSecondsRealtime(track.intro.length);

        if (source.clip == track.intro)
        {
            source.clip = track.loop;
            source.loop = true;
            source.Play();
        }
    }

    MusicTrack GetTrack(MusicContext context)
    {
        return context switch
        {
            MusicContext.Menu => menuMusic,
            MusicContext.IntroTest => introTestMusic,
            MusicContext.Explore => exploreMusic,
            MusicContext.Location1 => location1Music,
            MusicContext.Location2 => location2Music,
            MusicContext.Location3 => location3Music,
            MusicContext.Shooting => shootingMusic,
            MusicContext.Logic => logicMusic,
            MusicContext.DialogGood => dialogGoodMusic,
            MusicContext.DialogBad => dialogBadMusic,
            _ => null
        };
    }

    public void UpdateDuck()
    {
        if (UIState.Paused)
            targetVolume = baseVolume * pauseDuck;
        else if (UIState.StatusOpen)
            targetVolume = baseVolume * statusDuck;
        else
            targetVolume = baseVolume;
    }

    void Update()
    {
        if (source != null && Mathf.Abs(source.volume - targetVolume) > 0.01f)
            source.volume = Mathf.Lerp(source.volume, targetVolume, Time.unscaledDeltaTime * 4f);
    }

    public void Stop()
    {
        source.Stop();
        isPlaying = false;
        currentContext = MusicContext.None;
    }
}