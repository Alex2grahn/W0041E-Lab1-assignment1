using Godot;

public partial class Options : Control, ILevelInjectable
{
    // Referens till LevelManager så att vi kan byta scen
    private LevelManager levelManager;

    // Knappar i options-menyn
    private Button clearButton;
    private Button backButton;

    public override void _Ready()
    {
        // Hämta knapparna från scenen
        clearButton = GetNode<Button>("%ClearButton");
        backButton = GetNode<Button>("%BackButton");

        // Koppla knapparnas signaler till metoder
        clearButton.Pressed += OnClearPressed;
        backButton.Pressed += OnBackPressed;

        // Vänta en frame innan fokus sätts
        CallDeferred("SetInitialFocus");
    }

    private void SetInitialFocus()
    {
        // Gör så att back-knappen får fokus direkt
        backButton.FocusMode = FocusModeEnum.All;
        backButton.GrabFocus();
    }

    private void OnClearPressed()
    {
        // Rensa highscore
        GameManager.I.ClearHighScore();
        GD.Print("Highscore cleared!");
    }

    private void OnBackPressed()
    {
        // Gå tillbaka till menyn
        int menuLevel = (int)LevelIndex.Menu;
        levelManager.LoadLevel(menuLevel);
    }

    public override void _UnhandledInput(InputEvent inputEvent)
    {
        // Om spelaren trycker cancel går vi tillbaka till menyn
        if (Input.IsActionJustPressed("ui_cancel"))
        {
            int menuLevel = (int)LevelIndex.Menu;
            levelManager.LoadLevel(menuLevel);
        }
    }

    public void InjectLevelManager(LevelManager newLevelManager)
    {
        // Ta emot LevelManager från den som laddar scenen
        levelManager = newLevelManager;
    }
}