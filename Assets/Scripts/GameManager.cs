using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Runs the course inside one scene (Game.unity). Only the current level is active;
/// Next hole turns on the next level and moves the ball to its start spot.
/// </summary>
public class GameManager : MonoBehaviour
{
    [Tooltip("Levels in play order (children of Levels in Game.unity)")]
    [SerializeField] Level[] levels;
    [SerializeField] BallController ball;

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
    [Tooltip("Played when the last level is finished")]
    [SerializeField] AudioClip winClip;

    AudioSource sfx;
    ShotInput shotInput;
    Vector3 ballScale;  // the hole shrinks the ball, so keep its normal size

    int levelIndex;
    int shots;          // shots on the current level
    int finishedShots;  // shots on levels already finished

    Level Current => levels[levelIndex];
    bool IsLastLevel => levelIndex == levels.Length - 1;
    int TotalShots => finishedShots + shots;

    void Awake()
    {
        restartButton.onClick.AddListener(RestartHole);
        nextButton.onClick.AddListener(NextHole);
        playAgainButton.onClick.AddListener(PlayAgain);
        playButton.onClick.AddListener(StartGame);

        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;

        shotInput = ball.GetComponent<ShotInput>();
        shotInput.OnShot += OnShot;
        ballScale = ball.transform.localScale;
        foreach (var level in levels) level.hole.OnHoleComplete += CompleteHole;

        titlePanel.SetActive(true);
        StartLevel(0);
    }

    void OnDestroy()
    {
        if (shotInput != null) shotInput.OnShot -= OnShot;
        foreach (var level in levels)
            if (level != null && level.hole != null) level.hole.OnHoleComplete -= CompleteHole;
    }

    void StartLevel(int index)
    {
        levelIndex = index;
        for (int i = 0; i < levels.Length; i++) levels[i].gameObject.SetActive(i == index);
        Current.hole.ResetHole();

        // Undo the sink: physics back on, normal size, at this level's start
        ball.Body.simulated = true;
        ball.transform.localScale = ballScale;
        ball.ResetTo(Current.ballStart.position);

        shots = 0;
        winPanel.SetActive(false);
        shotInput.enabled = !titlePanel.activeSelf;
        RefreshHud();
    }

    void OnShot()
    {
        shots++;
        RefreshHud();
    }

    /// <summary>Show the win panel for the current level. Called when the ball sinks.</summary>
    [ContextMenu("Complete hole")]
    public void CompleteHole()
    {
        // A level needs at least one shot; also stops the Complete hole menu item from scoring 0 shots
        if (winPanel.activeSelf || shots == 0) return;
        shotInput.enabled = false;
        // One clip only, so the two sounds never play over each other
        sfx.PlayOneShot(IsLastLevel ? winClip : sinkClip);

        string result = ScoreName(shots, Current.data.par);
        if (IsLastLevel) result += $"\n\nCourse: {TotalShots} shots, par {CoursePar()}";
        resultText.text = result;

        nextButton.gameObject.SetActive(!IsLastLevel);
        playAgainButton.gameObject.SetActive(IsLastLevel);
        winPanel.SetActive(true);
    }

    void StartGame()
    {
        titlePanel.SetActive(false);
        shotInput.enabled = true;
    }

    void NextHole()
    {
        if (IsLastLevel) return;
        finishedShots += shots;
        StartLevel(levelIndex + 1);
    }

    // Shots on this level are dropped; finished levels keep their score
    void RestartHole() => StartLevel(levelIndex);

    void PlayAgain()
    {
        finishedShots = 0;
        StartLevel(0);
    }

    void RefreshHud()
    {
        holeText.text = $"{Current.data.displayName} ({levelIndex + 1}/{levels.Length})";
        parText.text = $"Par {Current.data.par}";
        shotsText.text = $"Shots {shots}";
        totalText.text = $"Total {TotalShots}";
    }

    /// <summary>Par of the levels played so far.</summary>
    int CoursePar()
    {
        int sum = 0;
        for (int i = 0; i <= levelIndex; i++) sum += levels[i].data.par;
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
