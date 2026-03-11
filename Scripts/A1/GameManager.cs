using Godot;

public partial class GameManager : Node
{
    public static GameManager I;

    private const string SavePath = "user://highscore.save";

    public float BestScore = float.PositiveInfinity;

    public override void _EnterTree()
    {
        if (I != null)
        {
            if (I != this)
            {
                QueueFree();
                return;
            }
        }

        I = this;
    }

    public override void _Ready()
    {
        LoadHighScore();
    }

    public void QuitGame()
    {
        GetTree().Quit();
    }

    public void TrySetScore(float score)
    {
        if (score < BestScore)
        {
            BestScore = score;
            SaveHighScore();
        }
    }

    public void ClearHighScore()
    {
        BestScore = float.PositiveInfinity;

        if (FileAccess.FileExists(SavePath))
        {
            DirAccess.RemoveAbsolute(SavePath);
        }
    }

    public string GetHighScoreText()
    {
        if (float.IsPositiveInfinity(BestScore))
        {
            return "Highscore: -";
        }
        else
        {
            return "Highscore: " + BestScore.ToString("0.000") + "s";
        }
    }

    private void SaveHighScore()
    {
        FileAccess file = FileAccess.Open(SavePath, FileAccess.ModeFlags.Write);

        if (file != null)
        {
            file.StoreFloat(BestScore);
            file.Close();
        }
    }

    private void LoadHighScore()
    {
        if (FileAccess.FileExists(SavePath) == false)
        {
            return;
        }

        FileAccess file = FileAccess.Open(SavePath, FileAccess.ModeFlags.Read);

        if (file != null)
        {
            BestScore = file.GetFloat();
            file.Close();
        }
    }
}