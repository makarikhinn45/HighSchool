using System.Windows;
using System.Windows.Controls;
using HighSchool.Match3;
using HighSchool.Data;

namespace HighSchool.Views;

public partial class GameView : UserControl
{
    private int _level;
    private Action? _onGameWon;
    private Action? _onGameLost;

    public GameView()
    {
        InitializeComponent();
    }

    public void Setup(int level, Action onGameWon, Action onGameLost)
    {
        _level = level;
        _onGameWon = onGameWon;
        _onGameLost = onGameLost;

        int targetScore = _level * 150 + 100;
        int moves = 15 + _level;
        
        Match3Game.StartLevel(targetScore, moves);
        
        Match3Game.GameWon += (s, e) =>
        {
            if (_level >= GameData.GetUnlockedLevels() && _level < 9)
            {
                GameData.UnlockLevel(_level + 1);
            }
            _onGameWon?.Invoke();
        };
        
        Match3Game.GameLost += (s, e) =>
        {
            _onGameLost?.Invoke();
        };
    }

    public void Restart()
    {
        int targetScore = _level * 150 + 100;
        int moves = 15 + _level;
        Match3Game.StartLevel(targetScore, moves);
    }
}