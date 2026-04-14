using System.Windows;
using HighSchool.Data;
using HighSchool.Views;

namespace HighSchool;

public partial class MainWindow : Window
{
    private NovelView? _novelView;
    private LevelSelectView? _levelSelectView;
    private GameView? _gameView;
    private int _currentLevel = 1;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void PlayMenuBtn_Click(object sender, RoutedEventArgs e)
    {
        if (GameData.IsFirstLaunch())
        {
            GameData.CompleteFirstLaunch();
        }
        ShowLevelSelect();
    }

    private void ExitBtn_Click(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }

    private void ShowNovel(int level)
    {
        _currentLevel = level;
        MenuScreen.Visibility = Visibility.Collapsed;
        LevelSelectContainer.Visibility = Visibility.Collapsed;
        
        _novelView = new NovelView();
        _novelView.Setup(level, () =>
        {
            MenuScreen.Visibility = Visibility.Visible;
            NovelContainer.Visibility = Visibility.Collapsed;
            NovelContainer.Content = null;
        }, () =>
        {
            ShowGame();
        });
        
        NovelContainer.Content = _novelView;
        NovelContainer.Visibility = Visibility.Visible;
    }

    private void ShowLevelSelect()
    {
        MenuScreen.Visibility = Visibility.Collapsed;
        
        _levelSelectView = new LevelSelectView();
        _levelSelectView.Setup(level =>
        {
            ShowNovel(level);
        }, () =>
        {
            MenuScreen.Visibility = Visibility.Visible;
            LevelSelectContainer.Visibility = Visibility.Collapsed;
            LevelSelectContainer.Content = null;
        });
        
        _levelSelectView.UpdateLevels();
        
        LevelSelectContainer.Content = _levelSelectView;
        LevelSelectContainer.Visibility = Visibility.Visible;
    }

    private void ShowGame()
    {
        var gameWindow = new Window
        {
            Title = $"Match-3 - Уровень {_currentLevel}",
            Width = 600,
            Height = 650,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Owner = this,
            Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x1A, 0x1A, 0x2E)),
            ResizeMode = ResizeMode.NoResize
        };

        _gameView = new GameView();
        _gameView.Setup(_currentLevel,
            () =>
            {
                MessageBox.Show($"Уровень {_currentLevel} пройден!", "ПОБЕДА!");
                gameWindow.Close();
                ShowLevelSelect();
                _levelSelectView?.UpdateLevels();
            },
            () =>
            {
                var result = MessageBox.Show("Не получилось. Попробовать ещё раз?", "Игра окончена", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    _gameView?.Restart();
                }
                else
                {
                    gameWindow.Close();
                    ShowNovel(_currentLevel);
                }
            });

        gameWindow.Content = _gameView;
        gameWindow.ShowDialog();
    }
}