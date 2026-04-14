using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using HighSchool.Data;

namespace HighSchool.Views;

public partial class LevelSelectView : UserControl
{
    private int _unlockedLevels;
    private Action<int>? _onLevelSelected;
    private Action? _onBack;

    public LevelSelectView()
    {
        InitializeComponent();
    }

    public void Setup(Action<int> onLevelSelected, Action onBack)
    {
        _onLevelSelected = onLevelSelected;
        _onBack = onBack;
        UpdateLevels();
    }

    public void UpdateLevels()
    {
        _unlockedLevels = GameData.GetUnlockedLevels();
        
        var mainPanel = Content as Grid;
        var stackPanel = mainPanel?.FindName("LevelStackPanel") as StackPanel;
        if (stackPanel == null) return;
        
        var uniformGrid = stackPanel.Children[0] as UniformGrid;
        if (uniformGrid == null) return;
        
        for (int i = 0; i < uniformGrid.Children.Count; i++)
        {
            if (uniformGrid.Children[i] is Button btn)
            {
                btn.IsEnabled = i < _unlockedLevels;
                btn.Opacity = i < _unlockedLevels ? 1.0 : 0.5;
            }
        }
    }

    private void LevelBtn_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && int.TryParse(btn.Tag?.ToString(), out int level))
        {
            _onLevelSelected?.Invoke(level);
        }
    }

    private void BackBtn_Click(object sender, RoutedEventArgs e)
    {
        _onBack?.Invoke();
    }
}