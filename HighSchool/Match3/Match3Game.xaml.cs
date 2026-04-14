using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace HighSchool.Match3;

public partial class Match3Game : UserControl
{
    private static readonly SolidColorBrush[] CubeColors = new[]
    {
        new SolidColorBrush(Color.FromRgb(0xFF, 0x47, 0x6B)),
        new SolidColorBrush(Color.FromRgb(0x4E, 0xC9, 0xB0)),
        new SolidColorBrush(Color.FromRgb(0xFF, 0xD7, 0x00)),
        new SolidColorBrush(Color.FromRgb(0x2E, 0xB8, 0x3E)),
        new SolidColorBrush(Color.FromRgb(0xFF, 0x8C, 0x00)),
        new SolidColorBrush(Color.FromRgb(0xA2, 0x35, 0xDA)),
    };

    private static readonly SolidColorBrush NormalBg = new(Color.FromRgb(0x3D, 0x3D, 0x5C));
    private static readonly SolidColorBrush EmptyBg = new(Color.FromRgb(0x2A, 0x2A, 0x3A));

    private static readonly Dictionary<int, string> ComboTexts = new()
    {
        { 3, "COOL!" },
        { 4, "GREAT!" },
        { 5, "AMAZING!" },
        { 6, "INCREDIBLE!" },
        { 7, "SUPER!" },
        { 8, "MEGA!" },
        { 9, "ULTIMATE!" }
    };

    private static readonly Dictionary<int, SolidColorBrush> ComboColors = new()
    {
        { 3, new SolidColorBrush(Color.FromRgb(0x4E, 0xC9, 0xB0)) },
        { 4, new SolidColorBrush(Color.FromRgb(0x2E, 0xB8, 0x3E)) },
        { 5, new SolidColorBrush(Color.FromRgb(0xFF, 0xD7, 0x00)) },
        { 6, new SolidColorBrush(Color.FromRgb(0xFF, 0x8C, 0x00)) },
        { 7, new SolidColorBrush(Color.FromRgb(0xFF, 0x47, 0x6B)) },
        { 8, new SolidColorBrush(Color.FromRgb(0xA2, 0x35, 0xDA)) },
        { 9, new SolidColorBrush(Color.FromRgb(0xFF, 0x00, 0x00)) }
    };

    private int _score;
    private int _targetScore = 100;
    private int _movesLeft = 25;
    private int _selectedIdx = -1;
    private readonly Button[] _gridButtons = new Button[64];
    private Button? _selectedButton;
    private readonly Random _random = new();
    private Canvas? _effectCanvas;

    public event EventHandler? GameWon;
    public event EventHandler? GameLost;

    public Match3Game()
    {
        InitializeComponent();
        _effectCanvas = this.FindName("EffectCanvas") as Canvas;
        InitGrid();
    }

    public void StartLevel(int targetScore, int moves)
    {
        _targetScore = targetScore;
        _movesLeft = moves;
        _score = 0;
        _selectedIdx = -1;
        _selectedButton = null;

        TargetText.Text = targetScore.ToString();
        InitGrid();
    }

    public void StartRandomLevel()
    {
        _targetScore = (_random.Next(8) + 2) * 50;
        _movesLeft = _random.Next(11) + 15;
        _score = 0;
        _selectedIdx = -1;
        _selectedButton = null;

        TargetText.Text = _targetScore.ToString();
        MovesText.Text = _movesLeft.ToString();
        ScoreText.Text = "0";
        InitGrid();
    }

    private void InitGrid()
    {
        GameGrid.Children.Clear();
        _selectedIdx = -1;
        _selectedButton = null;

        for (int i = 0; i < 64; i++)
        {
            var colorIdx = _random.Next(CubeColors.Length);
            var btn = new Button
            {
                Margin = new Thickness(2),
                Width = 50,
                Height = 50,
                Tag = colorIdx,
                Background = CubeColors[colorIdx],
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0)
            };
            btn.Click += Cell_Click;
            GameGrid.Children.Add(btn);
            _gridButtons[i] = btn;
        }

        RemoveInitialMatches();
        MovesText.Text = _movesLeft.ToString();
        ScoreText.Text = _score.ToString();
        GameOverOverlay.Visibility = Visibility.Collapsed;
    }

    private void RemoveInitialMatches()
    {
        bool hasMatches;
        do
        {
            hasMatches = false;

            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 6; c++)
                {
                    var idx = r * 8 + c;
                    if ((int)_gridButtons[idx].Tag == (int)_gridButtons[idx + 1].Tag &&
                        (int)_gridButtons[idx].Tag == (int)_gridButtons[idx + 2].Tag)
                    {
                        _gridButtons[idx].Tag = _random.Next(CubeColors.Length);
                        _gridButtons[idx].Background = CubeColors[(int)_gridButtons[idx].Tag];
                        hasMatches = true;
                    }
                }
            }

            for (int c = 0; c < 8; c++)
            {
                for (int r = 0; r < 6; r++)
                {
                    var idx = r * 8 + c;
                    if ((int)_gridButtons[idx].Tag == (int)_gridButtons[idx + 8].Tag &&
                        (int)_gridButtons[idx].Tag == (int)_gridButtons[idx + 16].Tag)
                    {
                        _gridButtons[idx].Tag = _random.Next(CubeColors.Length);
                        _gridButtons[idx].Background = CubeColors[(int)_gridButtons[idx].Tag];
                        hasMatches = true;
                    }
                }
            }
        } while (hasMatches);
    }

    private bool _isAnimating;

    private void Cell_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || _isAnimating) return;
        var idx = GameGrid.Children.IndexOf(btn);

        if (_selectedIdx < 0)
        {
            _selectedIdx = idx;
            _selectedButton = btn;
            btn.Opacity = 0.5;
        }
        else if (_selectedIdx == idx)
        {
            if (_selectedButton != null) _selectedButton.Opacity = 1.0;
            _selectedIdx = -1;
            _selectedButton = null;
        }
        else
        {
            var row1 = _selectedIdx / 8;
            var col1 = _selectedIdx % 8;
            var row2 = idx / 8;
            var col2 = idx % 8;
            var diff = System.Math.Abs(row1 - row2) + System.Math.Abs(col1 - col2);

            if (diff == 1)
            {
                _isAnimating = true;
                AnimateSwap(_selectedIdx, idx, () =>
                {
                    if (!CheckForMatches())
                    {
                        if (_movesLeft <= 0)
                        {
                            ShowGameOver(_score >= _targetScore);
                            _isAnimating = false;
                            return;
                        }
                        AnimateSwap(_selectedIdx, idx, () =>
                        {
                            _isAnimating = false;
                        });
                    }
                    else
                    {
                        _isAnimating = false;
                    }
                });
                _movesLeft--;
                MovesText.Text = _movesLeft.ToString();
            }

            if (_selectedButton != null)
            {
                _selectedButton.Opacity = 1.0;
            }
            _selectedIdx = -1;
            _selectedButton = null;
        }
    }

    private void AnimateSwap(int idx1, int idx2, Action onComplete)
    {
        var btn1 = _gridButtons[idx1];
        var btn2 = _gridButtons[idx2];

        var cellSize = 54.0;
        var r1 = idx1 / 8;
        var c1 = idx1 % 8;
        var r2 = idx2 / 8;
        var c2 = idx2 % 8;

        var dx = (c2 - c1) * cellSize;
        var dy = (r2 - r1) * cellSize;

        var transform1 = new TranslateTransform(0, 0);
        var transform2 = new TranslateTransform(0, 0);
        btn1.RenderTransform = transform1;
        btn2.RenderTransform = transform2;

        var anim1X = new DoubleAnimation(0, dx, TimeSpan.FromMilliseconds(200));
        var anim1Y = new DoubleAnimation(0, dy, TimeSpan.FromMilliseconds(200));
        var anim2X = new DoubleAnimation(0, -dx, TimeSpan.FromMilliseconds(200));
        var anim2Y = new DoubleAnimation(0, -dy, TimeSpan.FromMilliseconds(200));

        anim1X.Completed += (s, e) =>
        {
            var tempTag = _gridButtons[idx1].Tag;
            var tempBg = _gridButtons[idx1].Background;

            _gridButtons[idx1].Tag = _gridButtons[idx2].Tag;
            _gridButtons[idx1].Background = _gridButtons[idx2].Background;

            _gridButtons[idx2].Tag = tempTag;
            _gridButtons[idx2].Background = tempBg;

            btn1.RenderTransform = null;
            btn2.RenderTransform = null;

            var backTransform1 = new TranslateTransform(dx, dy);
            var backTransform2 = new TranslateTransform(-dx, -dy);
            btn1.RenderTransform = backTransform1;
            btn2.RenderTransform = backTransform2;

            var backAnim1X = new DoubleAnimation(dx, 0, TimeSpan.FromMilliseconds(200));
            var backAnim1Y = new DoubleAnimation(dy, 0, TimeSpan.FromMilliseconds(200));
            var backAnim2X = new DoubleAnimation(-dx, 0, TimeSpan.FromMilliseconds(200));
            var backAnim2Y = new DoubleAnimation(-dy, 0, TimeSpan.FromMilliseconds(200));

            var completed = 0;
            void CheckComplete()
            {
                completed++;
                if (completed == 2)
                {
                    btn1.RenderTransform = null;
                    btn2.RenderTransform = null;
                    onComplete?.Invoke();
                }
            }

            backAnim1X.Completed += (s2, e2) => CheckComplete();
            backAnim2X.Completed += (s2, e2) => CheckComplete();

            backTransform1.BeginAnimation(TranslateTransform.XProperty, backAnim1X);
            backTransform1.BeginAnimation(TranslateTransform.YProperty, backAnim1Y);
            backTransform2.BeginAnimation(TranslateTransform.XProperty, backAnim2X);
            backTransform2.BeginAnimation(TranslateTransform.YProperty, backAnim2Y);
        };

        transform1.BeginAnimation(TranslateTransform.XProperty, anim1X);
        transform1.BeginAnimation(TranslateTransform.YProperty, anim1Y);
        transform2.BeginAnimation(TranslateTransform.XProperty, anim2X);
        transform2.BeginAnimation(TranslateTransform.YProperty, anim2Y);
    }

    private bool CheckForMatches()
    {
        var matched = new System.Collections.Generic.HashSet<int>();
        var items = new int[64];
        for (int i = 0; i < 64; i++)
        {
            items[i] = (int)_gridButtons[i].Tag;
        }

        for (int r = 0; r < 8; r++)
        {
            for (int c = 0; c < 6; c++)
            {
                var start = r * 8 + c;
                var color = items[start];
                if (color < 0) continue;

                int len = 1;
                for (int k = 1; c + k < 8; k++)
                {
                    if (items[start + k] == color)
                        len++;
                    else
                        break;
                }

                if (len >= 3)
                {
                    for (int k = 0; k < len; k++)
                    {
                        matched.Add(start + k);
                    }
                }
            }
        }

        for (int c = 0; c < 8; c++)
        {
            for (int r = 0; r < 6; r++)
            {
                var start = r * 8 + c;
                var color = items[start];
                if (color < 0) continue;

                int len = 1;
                for (int k = 1; r + k < 8; k++)
                {
                    if (items[start + k * 8] == color)
                        len++;
                    else
                        break;
                }

                if (len >= 3)
                {
                    for (int k = 0; k < len; k++)
                    {
                        matched.Add(start + k * 8);
                    }
                }
            }
        }

        if (matched.Count > 0)
        {
            int points = 0;
            int maxCombo = 0;

            foreach (var m in matched)
            {
                var r = m / 8;
                var c = m % 8;
                var color = items[m];

                int hLen = 1;
                for (int k = 1; c + k < 8 && items[r * 8 + c + k] == color; k++) hLen++;

                int vLen = 1;
                for (int k = 1; r + k < 8 && items[(r + k) * 8 + c] == color; k++) vLen++;

                var len = System.Math.Max(hLen, vLen);
                if (len > maxCombo) maxCombo = len;

                points += len switch
                {
                    3 => 5,
                    4 => 15,
                    5 => 30,
                    _ => len * 8
                };
            }

            _score += points;
            ScoreText.Text = _score.ToString();

            ShowExplosionEffect(matched);
            ShowComboText(maxCombo);

            foreach (var m in matched)
            {
                _gridButtons[m].Tag = -1;
                _gridButtons[m].Background = EmptyBg;
            }

            ApplyGravity();
            CheckForMatches();

            return true;
        }

        if (_score >= _targetScore)
        {
            ShowGameOver(true);
            return true;
        }

        return false;
    }

    private void ShowExplosionEffect(System.Collections.Generic.HashSet<int> matched)
    {
        if (_effectCanvas == null) return;

        foreach (var m in matched)
        {
            var r = m / 8;
            var c = m % 8;
            var colorIdx = (int)_gridButtons[m].Tag;
            if (colorIdx < 0) continue;

            var x = c * 54 + 27;
            var y = r * 54 + 27;
            var baseColor = CubeColors[colorIdx];

            for (int p = 0; p < 8; p++)
            {
                var angle = _random.NextDouble() * 2 * Math.PI;
                var speed = _random.NextDouble() * 40 + 20;
                var particleSize = _random.NextDouble() * 15 + 8;

                var particle = new Ellipse
                {
                    Width = particleSize,
                    Height = particleSize,
                    Fill = new RadialGradientBrush
                    {
                        GradientStops = new GradientStopCollection
                        {
                            new GradientStop(Colors.White, 0),
                            new GradientStop(baseColor.Color, 0.4),
                            new GradientStop(Colors.Transparent, 1)
                        }
                    },
                    Opacity = 1
                };

                Canvas.SetLeft(particle, x - particleSize / 2);
                Canvas.SetTop(particle, y - particleSize / 2);
                _effectCanvas.Children.Add(particle);

                var targetX = x - particleSize / 2 + Math.Cos(angle) * speed;
                var targetY = y - particleSize / 2 + Math.Sin(angle) * speed;

                var moveX = new DoubleAnimation(Canvas.GetLeft(particle), targetX, TimeSpan.FromMilliseconds(350));
                var moveY = new DoubleAnimation(Canvas.GetTop(particle), targetY, TimeSpan.FromMilliseconds(350));
                var fadeAnim = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(350));

                particle.BeginAnimation(Canvas.LeftProperty, moveX);
                particle.BeginAnimation(Canvas.TopProperty, moveY);
                particle.BeginAnimation(OpacityProperty, fadeAnim);

                var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
                timer.Tick += (s, e) =>
                {
                    _effectCanvas.Children.Remove(particle);
                    timer.Stop();
                };
                timer.Start();
            }

            var flash = new Ellipse
            {
                Width = 50,
                Height = 50,
                Fill = new RadialGradientBrush
                {
                    GradientStops = new GradientStopCollection
                    {
                        new GradientStop(Colors.White, 0),
                        new GradientStop(baseColor.Color, 0.6),
                        new GradientStop(Colors.Transparent, 1)
                    }
                },
                Opacity = 0.8
            };
            Canvas.SetLeft(flash, x - 25);
            Canvas.SetTop(flash, y - 25);
            _effectCanvas.Children.Add(flash);

            var flashScaleX = new DoubleAnimation(0.3, 1.2, TimeSpan.FromMilliseconds(200));
            var flashScaleY = new DoubleAnimation(0.3, 1.2, TimeSpan.FromMilliseconds(200));
            var flashFade = new DoubleAnimation(0.8, 0, TimeSpan.FromMilliseconds(250));

            flash.RenderTransform = new ScaleTransform(0.3, 0.3);
            flash.RenderTransformOrigin = new Point(0.5, 0.5);

            var ft = flash.RenderTransform as ScaleTransform;
            ft?.BeginAnimation(ScaleTransform.ScaleXProperty, flashScaleX);
            ft?.BeginAnimation(ScaleTransform.ScaleYProperty, flashScaleY);
            flash.BeginAnimation(OpacityProperty, flashFade);

            var flashTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) };
            flashTimer.Tick += (s, e) =>
            {
                _effectCanvas.Children.Remove(flash);
                flashTimer.Stop();
            };
            flashTimer.Start();
        }
    }

    private void ShowComboText(int comboSize)
    {
        if (_effectCanvas == null) return;

        var text = ComboTexts.GetValueOrDefault(comboSize, "AMAZING!");
        var color = ComboColors.GetValueOrDefault(comboSize, ComboColors[5]);

        var comboText = new TextBlock
        {
            Text = text,
            FontSize = 36,
            FontWeight = FontWeights.Bold,
            Foreground = color,
            Effect = new System.Windows.Media.Effects.DropShadowEffect
            {
                BlurRadius = 10,
                Color = Colors.White,
                Opacity = 0.8
            },
            Opacity = 1
        };

        Canvas.SetLeft(comboText, 180);
        Canvas.SetTop(comboText, 200);
        _effectCanvas.Children.Add(comboText);

        var fadeAnim = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(800));
        var slideAnim = new DoubleAnimation(0, -50, TimeSpan.FromMilliseconds(800));

        var transform = new TranslateTransform(0, 0);
        comboText.RenderTransform = transform;

        transform.BeginAnimation(TranslateTransform.YProperty, slideAnim);
        comboText.BeginAnimation(OpacityProperty, fadeAnim);

        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(850) };
        timer.Tick += (s, e) =>
        {
            _effectCanvas.Children.Remove(comboText);
            timer.Stop();
        };
        timer.Start();
    }

    private void ApplyGravity()
    {
        for (int c = 0; c < 8; c++)
        {
            for (int r = 7; r >= 0; r--)
            {
                var idx = r * 8 + c;
                if ((int)_gridButtons[idx].Tag < 0)
                {
                    for (int rAbove = r - 1; rAbove >= 0; rAbove--)
                    {
                        var aboveIdx = rAbove * 8 + c;
                        if ((int)_gridButtons[aboveIdx].Tag >= 0)
                        {
                            _gridButtons[idx].Tag = _gridButtons[aboveIdx].Tag;
                            _gridButtons[idx].Background = _gridButtons[aboveIdx].Background;
                            _gridButtons[aboveIdx].Tag = -1;
                            _gridButtons[aboveIdx].Background = EmptyBg;
                            break;
                        }
                    }
                }
            }

            for (int r = 0; r < 8; r++)
            {
                var idx = r * 8 + c;
                if ((int)_gridButtons[idx].Tag < 0)
                {
                    var colorIdx = _random.Next(CubeColors.Length);
                    _gridButtons[idx].Tag = colorIdx;
                    _gridButtons[idx].Background = CubeColors[colorIdx];
                }
            }
        }
    }

    private void ShowGameOver(bool win)
    {
        GameOverOverlay.Visibility = Visibility.Visible;
        if (win)
        {
            ResultText.Text = "ПОБЕДА!";
            ResultText.Foreground = new SolidColorBrush(Color.FromRgb(0x50, 0xC8, 0x78));
            GameWon?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            ResultText.Text = "Игра окончена";
            ResultText.Foreground = new SolidColorBrush(Color.FromRgb(0xE9, 0x45, 0x60));
            GameLost?.Invoke(this, EventArgs.Empty);
        }
    }

    private void ContinueBtn_Click(object sender, RoutedEventArgs e)
    {
        GameWon?.Invoke(this, EventArgs.Empty);
    }

    private void RestartBtn_Click(object sender, RoutedEventArgs e)
    {
        InitGrid();
    }
}