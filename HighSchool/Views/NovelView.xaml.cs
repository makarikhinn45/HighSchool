using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace HighSchool.Views;

public partial class NovelView : UserControl
{
    private List<NovelScene> _scenes = new List<NovelScene>();
    private int _sceneIndex;
    private int _level;
    private Action? _onBackToMenu;
    private Action? _onPlayGame;

    public NovelView()
    {
        InitializeComponent();
    }

    public void Setup(int level, Action onBackToMenu, Action onPlayGame)
    {
        _level = level;
        _onBackToMenu = onBackToMenu;
        _onPlayGame = onPlayGame;
        _sceneIndex = 0;
        LoadScenesForLevel(level);
        LoadScene(0);
    }

    private void LoadScenesForLevel(int level)
    {
        string basePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "Materials");
        
        if (level == 1)
        {
            string ch1Path = System.IO.Path.Combine(basePath, "ch1_scene");
            _scenes = new List<NovelScene>
            {
                new NovelScene { Text = "Сегодня первый день в новой школе...", Thought = "Почему именно я должна всё начинать сначала? Это так унизительно...", CharacterName = "Эмили", BackgroundImage = ch1Path + "1.jpeg" },
                new NovelScene { Text = "Вот и школа. Красивое здание, но от одного вида уже сердце сжимается.", Thought = "Может быть, всё будет не так плохо?", CharacterName = "Эмили", BackgroundImage = ch1Path + "2.jpeg" },
                new NovelScene { Text = "*шлеп* - Вещи разлетаются по классу. Кто-то подставил подножку.", Thought = "Нет, только не это...", CharacterName = "", BackgroundImage = ch1Path + "3.jpeg" },
                new NovelScene { Text = "\"Эй, ты в порядке? Давай помогу.\" - парень с золотистыми волосами наклоняется.", Thought = "Он... почему моё сердце так бьётся?", CharacterName = "Алекс", BackgroundImage = ch1Path + "4.jpeg" },
                new NovelScene { Text = "\"Спасибо...\" - шепчу я. И тут... искра. Я вижу это в его глазах тоже.", Thought = "Буря... безумие...", CharacterName = "Эмили и Алекс", ShowPlayButton = true, BackgroundImage = ch1Path + "5.png" }
            };
        }
        else if (level == 2)
        {
            string ch2Path = System.IO.Path.Combine(basePath, "ch2_scene");
            _scenes = new List<NovelScene>
            {
                new NovelScene { Text = "Вечер. Я сижу в своей комнате, смотрю на закат.", Thought = "Иногда мне кажется, что я совсем одна в этом мире...", CharacterName = "Эмили", BackgroundImage = ch2Path + "1.jpeg" },
                new NovelScene { Text = "Я достаю старую фотографию. Мама и папа... они были такими счастливыми.", Thought = "Почему всё изменилось? Почему они теперь так далеко?", CharacterName = "Эмили", BackgroundImage = ch2Path + "2.png" },
                new NovelScene { Text = "Слёзы текут сами по себе. Я не могу остановиться.", Thought = "Иногда хочется просто исчезнуть...", CharacterName = "Эмили", BackgroundImage = ch2Path + "3.png", ShowPlayButton = true }
            };
        }
        else if (level == 3)
        {
            string ch3Path = System.IO.Path.Combine(basePath, "ch3_scene");
            _scenes = new List<NovelScene>
            {
                new NovelScene { Text = "Утро. Школьный двор. Я сижу на скамейке, пытаюсь собраться с мыслями.", Thought = "Новый день... может быть, сегодня что-то изменится?", CharacterName = "Эмили", BackgroundImage = ch3Path + "1.png" },
                new NovelScene { Text = "\"Привет! Можно присесть?\" - слышу я голос.", Thought = "Она выглядит доброй... может, это начало новой дружбы?", CharacterName = "Кейт", BackgroundImage = ch3Path + "2.png", ShowPlayButton = true }
            };
        }
        else
        {
            _scenes = new List<NovelScene>
            {
                new NovelScene { Text = "Уровень " + level, Thought = "", CharacterName = "" }
            };
        }
    }

    private void LoadScene(int index)
    {
        _sceneIndex = index;
        var scene = _scenes[index];

        SceneText.Text = scene.Text;
        CharacterNameText.Text = scene.CharacterName;

        if (!string.IsNullOrEmpty(scene.Thought))
        {
            ThoughtText.Text = scene.Thought;
            ThoughtBubble.Visibility = Visibility.Visible;
        }
        else
        {
            ThoughtBubble.Visibility = Visibility.Collapsed;
        }

        PlayBtn.Visibility = scene.ShowPlayButton ? Visibility.Visible : Visibility.Collapsed;

        if (!string.IsNullOrEmpty(scene.BackgroundImage))
        {
            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(scene.BackgroundImage, UriKind.Relative);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                SceneBackground.Source = bitmap;
            }
            catch
            {
                SceneBackground.Source = null;
            }
        }
    }

    private void BackToMenu_Click(object sender, RoutedEventArgs e)
    {
        _onBackToMenu?.Invoke();
    }

    private void ContinueBtn_Click(object sender, RoutedEventArgs e)
    {
        if (_sceneIndex < _scenes.Count - 1)
        {
            LoadScene(_sceneIndex + 1);
        }
    }

    private void PlayBtn_Click(object sender, RoutedEventArgs e)
    {
        _onPlayGame?.Invoke();
    }
}

public class NovelScene
{
    public string Text { get; set; } = "";
    public string Thought { get; set; } = "";
    public string CharacterName { get; set; } = "";
    public bool ShowPlayButton { get; set; }
    public string BackgroundImage { get; set; } = "";
}