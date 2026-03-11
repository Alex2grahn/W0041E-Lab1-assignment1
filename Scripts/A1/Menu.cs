using Godot;

public partial class Menu : Control, ILevelInjectable
{
    private LevelManager levelManager;
    private Label highScoreLabel;
    private Button playButton;
    private Button optionsButton;
    private Button exitButton;

    public override void _Ready()
    {
        highScoreLabel = GetNode<Label>("HighScoreLabel");

        playButton = GetNode<Button>("PlayButton");
        optionsButton = GetNode<Button>("OptionsButton");
        exitButton = GetNode<Button>("ExitButton");

        RefreshHighScore();

        playButton.Pressed += OnPlayPressed;
        optionsButton.Pressed += OnOptionsPressed;
        exitButton.Pressed += OnExitPressed;

        CallDeferred("SetInitialFocus");
    }

    private void SetInitialFocus()
    {
        playButton.FocusMode = FocusModeEnum.All;
        playButton.GrabFocus();
    }

    private void OnPlayPressed()
    {
        int gameLevel = (int)LevelIndex.Game;
        levelManager.LoadLevel(gameLevel);
    }

    private void OnOptionsPressed()
    {
        int optionsLevel = (int)LevelIndex.Options;
        levelManager.LoadLevel(optionsLevel);
    }

    private void OnExitPressed()
    {
        GameManager.I.QuitGame();
    }

    private void RefreshHighScore()
    {
        highScoreLabel.Text = GameManager.I.GetHighScoreText();
    }

    public override void _UnhandledInput(InputEvent inputEvent)
    {
        if (Input.IsActionJustPressed("ui_cancel"))
        {
            GameManager.I.QuitGame();
        }
    }

    public void InjectLevelManager(LevelManager newLevelManager)
    {
        levelManager = newLevelManager;
    }
}