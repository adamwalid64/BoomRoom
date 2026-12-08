// runs the game, including the timer, strikes, 
// checking puzzle answers, sounds, and winning or losing
// Adam Walid
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public float roundTime = 300f;
    public float timeLeft;
    public int strikes;
    public int solvedModules;
    public int dialValue;
    public int sequenceProgress;
    public bool started;
    public bool finished;
    public bool wiresSolved;
    public bool buttonsSolved;
    public bool dialSolved;

    public int correctWire = 1;
    public int correctDial = 5;
    public int[] sequence = { 1, 3, 0, 2 }; // B D A C
    public GameObject[] wireMiddles = new GameObject[4];

    public Text timerText;
    public Text strikeText;
    public Text messageText;
    public Text dialText;
    public Text sequenceText;
    public Text[] moduleLabels = new Text[3];
    public Transform dialPointer;
    public GameObject startButton;
    public GameObject restartButton;
    public Light clubLight;
    public AudioSource music;
    public AudioSource speaker;
    public AudioClip correctSound;
    public AudioClip wrongSound;
    public AudioClip winSound;
    public AudioClip loseSound;
    public AudioClip tickSound;

    private bool[] cutWires = new bool[4];
    private int lastSecond;
    private Color lightColor;
    private float lightBrightness;

    void Start()
    {
        timeLeft = roundTime;
        lastSecond = Mathf.CeilToInt(timeLeft);
        if (clubLight != null)
        {
            lightColor = clubLight.color;
            lightBrightness = clubLight.intensity;
        }
        startButton.SetActive(true);
        restartButton.SetActive(false);
        messageText.text = "Read the manual, then press START.";
        UpdateDisplay();
    }

    void Update()
    {
        // club light flashes and gets more red with each strike
        if (clubLight != null && !finished)
        {
            clubLight.intensity = lightBrightness + Mathf.Sin(Time.time * 3f) * (0.2f + strikes * 0.2f);
            clubLight.color = Color.Lerp(lightColor, Color.red, strikes / 3f);
        }
        if (!started || finished)
        {
            return;
        }

        // strikes make the timer go faster
        timeLeft -= Time.deltaTime * (1f + strikes * 0.25f);
        if (timeLeft < 0)
        {
            timeLeft = 0;
        }

        // tick sound every second
        int second = Mathf.CeilToInt(timeLeft);
        if (second != lastSecond)
        {
            PlaySound(tickSound);
            lastSecond = second;
        }
        if (timeLeft <= 0f)
        {
            EndGame(false);
        }
        UpdateDisplay();
    }

    public void StartGame()
    {
        if (started || finished)
        {
            return;
        }
        started = true;
        startButton.SetActive(false);
        messageText.text = "Solve all three puzzles.";
    }

    public void CutWire(int number)
    {
        if (!started || finished || wiresSolved || cutWires[number])
        {
            return;
        }
        cutWires[number] = true;
        wireMiddles[number].SetActive(false);
        if (number == correctWire)
        {
            wiresSolved = true;
            SolveModule(0);
        }
        else
        {
            AddStrike();
        }
    }

    public void PressButton(int number)
    {
        if (!started || finished || buttonsSolved)
        {
            return;
        }
        if (number != sequence[sequenceProgress])
        {
            sequenceProgress = 0;
            AddStrike();
            return;
        }
        sequenceProgress++;
        if (sequenceProgress == sequence.Length)
        {
            buttonsSolved = true;
            SolveModule(1);
        }
        else
        {
            PlaySound(correctSound);
        }
        UpdateDisplay();
    }

    public void TurnDial(int direction)
    {
        if (!started || finished || dialSolved)
        {
            return;
        }
        dialValue += direction;
        if (dialValue > 9) dialValue = 0;
        if (dialValue < 0) dialValue = 9;
        PlaySound(tickSound);
        UpdateDisplay();
    }

    public void CheckDial()
    {
        if (!started || finished || dialSolved)
        {
            return;
        }
        if (dialValue == correctDial)
        {
            dialSolved = true;
            SolveModule(2);
        }
        else
        {
            AddStrike();
        }
    }

    void SolveModule(int number)
    {
        solvedModules++;
        moduleLabels[number].text = "Solved";
        moduleLabels[number].color = Color.green;
        messageText.text = solvedModules + " of 3 puzzles solved.";
        PlaySound(correctSound);
        if (solvedModules == 3)
        {
            EndGame(true);
        }
    }

    void AddStrike()
    {
        strikes++;
        messageText.text = "Wrong answer! The timer is faster now.";
        PlaySound(wrongSound);
        if (music != null) music.pitch += 0.05f;
        if (strikes >= 3)
        {
            EndGame(false);
        }
        UpdateDisplay();
    }

    void EndGame(bool won)
    {
        finished = true;
        restartButton.SetActive(true);
        if (music != null) music.Stop();
        if (won)
        {
            messageText.text = "BOMB DEFUSED!";
            PlaySound(winSound);
        }
        else
        {
            messageText.text = "BOOM! Try again.";
            PlaySound(loseSound);
        }
    }

    public void RestartGame()
    {
        if (finished)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    void UpdateDisplay()
    {
        int seconds = Mathf.CeilToInt(timeLeft);
        timerText.text = (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00");
        strikeText.text = "Strikes: " + strikes + " / 3";
        dialText.text = dialValue.ToString();
        sequenceText.text = "Order: B D A C\nPressed: " + sequenceProgress + " / 4";
        dialPointer.localRotation = Quaternion.Euler(0f, 0f, -dialValue * 36f);
    }

    void PlaySound(AudioClip clip)
    {
        if (speaker != null && clip != null)
        {
            speaker.PlayOneShot(clip);
        }
    }
}
