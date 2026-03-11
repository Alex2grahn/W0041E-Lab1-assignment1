using Godot;

public partial class GamePlayTimer : Control, ILevelInjectable
{
    private LevelManager levelManager;
    private Label timerLabel;

    [Export]
    public float StartTime = 3.0f;

    private float timeLeft = 0.0f;
    private bool finished = false;

    public override void _Ready()
    {
        timerLabel = GetNode<Label>("TimerLabel");
        timeLeft = StartTime;
        finished = false;
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;

        if (finished == true)
        {
            return;
        }

        timeLeft = timeLeft - dt;

        float shownTime = timeLeft;
        if (shownTime < 0.0f)
        {
            shownTime = 0.0f;
        }

        timerLabel.Text = "Time: " + shownTime.ToString("0.000") + "\nPress ACTION close to 0!";

        if (timeLeft <= 0.0f)
        {
            finished = true;
            levelManager.LoadLevel(0);
            return;
        }

        if (Input.IsActionJustPressed("action"))
        {
            float score = timeLeft;

            if (score < 0.0f)
            {
                score = score * -1.0f;
            }

            GameManager.I.TrySetScore(score);

            finished = true;
            levelManager.LoadLevel((int)LevelIndex.Menu);
        }
    }

    public void InjectLevelManager(LevelManager newLevelManager)
    {
        levelManager = newLevelManager;
    }
}