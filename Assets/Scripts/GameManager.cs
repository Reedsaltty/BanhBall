using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Keeps the score over the whole course and drives the HUD and win panel.
/// Put the GameManager prefab in every hole scene: the first copy survives scene loads, later copies destroy themselves,
/// so any hole can be opened and played directly in the editor.
/// </summary>
public class GameManager : MonoBehaviour
{
    [Tooltip("Holes in play order")]
    [SerializeField] HoleData[] holes;

    [Header("HUD")]
    [SerializeField] Text holeText;
    [SerializeField] Text parText;
    [SerializeField] Text shotsText;
    [SerializeField] Text totalText;
    [SerializeField] Button restartButton;

    [Header("Win panel")]
    [SerializeField] GameObject winPanel;
    [SerializeField] Text resultText;
    [SerializeField] Button nextButton;
    [SerializeField] Button playAgainButton;

    [Header("Title screen")]
    [Tooltip("Shown once when the game starts")]
    [SerializeField] GameObject titlePanel;
    [SerializeField] Button playButton;

    [Header("Sound")]
    [SerializeField] AudioClip sinkClip;
    [Tooltip("Played when the last hole is finished")]
    [SerializeField] AudioClip winClip;

    static GameManager instance;

    AudioSource sfx;

    int holeIndex;
    int shots;          // shots on the current hole
    int finishedShots;  // shots on the holes already left with Next hole
    int firstHole = -1; // hole the run started on, so the course par only counts holes actually played
    bool loading;       // a scene load is pending; ignore more button clicks until it finishes
    ShotInput shotInput;

    HoleData Hole => holes[holeIndex];
    bool IsLastHole => holeIndex == holes.Length - 1;
    int TotalShots => finishedShots + shots;

    void Awake()
    {
        if (instance != null)
        {
            // Deactivate first: Destroy waits until the end of the frame, and until then this copy's
            // EventSystem and HUD would run next to the real ones
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        restartButton.onClick.AddListener(RestartHole);
        nextButton.onClick.AddListener(NextHole);
        playAgainButton.onClick.AddListener(PlayAgain);
        playButton.onClick.AddListener(StartGame);
        SceneManager.sceneLoaded += OnSceneLoaded;

        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;
        // Only the first copy gets here, so the title shows once per launch
        titlePanel.SetActive(true);
    }

    void Start()
    {
        if (instance != this) return;
        // Covers the first scene, in case sceneLoaded fired before Awake subscribed. Running twice is harmless.
        SetUpScene(SceneManager.GetActiveScene());
    }

    void OnDestroy()
    {
        if (instance != this) return;
        instance = null;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode) => SetUpScene(scene);

    void SetUpScene(Scene scene)
    {
        // Opened a hole directly in the editor: start the course from that hole
        int index = Array.FindIndex(holes, h => h.sceneName == scene.name);
        if (index >= 0) holeIndex = index;
        if (firstHole < 0) firstHole = holeIndex;

        loading = false;
        shots = 0;
        winPanel.SetActive(false);

        if (shotInput != null) shotInput.OnShot -= OnShot;
        shotInput = FindAnyObjectByType<ShotInput>();
        if (shotInput != null)
        {
            shotInput.OnShot += OnShot;
            shotInput.enabled = !titlePanel.activeSelf;
        }

        // shortcut: needs P3's Hole.cs (#5). Once it is merged, add here:
        // FindAnyObjectByType<Hole>().OnHoleComplete += CompleteHole;
        // Until then, test with right-click GameManager > Complete hole in Play mode.

        RefreshHud();
    }

    void OnShot()
    {
        shots++;
        RefreshHud();
    }

    /// <summary>Show the win panel for the current hole. Called when the ball sinks.</summary>
    [ContextMenu("Complete hole")]
    public void CompleteHole()
    {
        // A hole needs at least one shot; also stops the Complete hole menu item from scoring 0 shots
        if (winPanel.activeSelf || shots == 0) return;
        if (shotInput != null) shotInput.enabled = false;
        // One clip only, so the two sounds never play over each other
        sfx.PlayOneShot(IsLastHole ? winClip : sinkClip);

        string result = ScoreName(shots, Hole.par);
        if (IsLastHole) result += $"\n\nCourse: {TotalShots} shots, par {CoursePar()}";
        resultText.text = result;

        nextButton.gameObject.SetActive(!IsLastHole);
        playAgainButton.gameObject.SetActive(IsLastHole);
        winPanel.SetActive(true);
    }

    void StartGame()
    {
        titlePanel.SetActive(false);
        if (shotInput != null) shotInput.enabled = true;
    }

    void NextHole()
    {
        if (loading || IsLastHole) return;
        finishedShots += shots;
        holeIndex++;
        LoadHole();
    }

    void RestartHole()
    {
        if (loading) return;
        // Shots on this hole are dropped; finished holes keep their score
        LoadHole();
    }

    void PlayAgain()
    {
        if (loading) return;
        finishedShots = 0;
        holeIndex = 0;
        firstHole = 0;
        LoadHole();
    }

    void LoadHole()
    {
        loading = true;
        SceneManager.LoadScene(Hole.sceneName);
    }

    void RefreshHud()
    {
        holeText.text = $"{Hole.displayName} ({holeIndex + 1}/{holes.Length})";
        parText.text = $"Par {Hole.par}";
        shotsText.text = $"Shots {shots}";
        totalText.text = $"Total {TotalShots}";
    }

    /// <summary>Par of the holes played this run, from the starting hole to the current one.</summary>
    int CoursePar()
    {
        int sum = 0;
        for (int i = firstHole; i <= holeIndex; i++) sum += holes[i].par;
        return sum;
    }

    static string ScoreName(int shots, int par)
    {
        if (shots == 1) return "Hole in one!";
        int diff = shots - par;
        return diff switch
        {
            <= -2 => "Eagle!",
            -1 => "Birdie!",
            0 => "Par",
            1 => "Bogey",
            2 => "Double bogey",
            _ => $"+{diff} over par",
        };
    }
}
