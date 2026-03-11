using Godot;

public partial class LevelManager : Node
{
    [Export]
    public NodePath LevelRootPath;

    private Node levelRoot;
    private Node currentLevel;

    // 0 = Menu
    // 1 = Game
    // 2 = Options
    private PackedScene[] levels;

    public override void _Ready()
    {
        levelRoot = GetNode(LevelRootPath);

        levels = new PackedScene[3];
        levels[0] = GD.Load<PackedScene>("res://Scenes/A1_SceneManagement/Menu.tscn");
        levels[1] = GD.Load<PackedScene>("res://Scenes/A1_SceneManagement/GameTimer.tscn");
        levels[2] = GD.Load<PackedScene>("res://Scenes/A1_SceneManagement/Options.tscn");

        LoadLevel(0);
    }

    public void LoadLevel(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= levels.Length)
        {
            GD.PushError("Invalid level index: " + levelIndex);
            return;
        }

        if (currentLevel != null)
        {
            currentLevel.QueueFree();
        }

        currentLevel = levels[levelIndex].Instantiate();
        levelRoot.AddChild(currentLevel);

        ILevelInjectable injectableLevel = currentLevel as ILevelInjectable;

        if (injectableLevel != null)
        {
            injectableLevel.InjectLevelManager(this);
        }
        else
        {
            GD.PushWarning("Loaded scene root does not implement ILevelInjectable");
        }
    }
}