using CommunityToolkit.Maui.Core;
using Plugin.Maui.Audio;

namespace PlanetPedia;

public partial class AchieveAnim : ContentPage
{
    string key = "";
    bool tap = false;
    string imgdir = "";
    List<VisualElement> elements = new List<VisualElement>();
    private IAudioPlayer? _startPlayer;
    private IAudioPlayer? _endPlayer;
    private readonly SemaphoreSlim _audioLock = new SemaphoreSlim(1, 1);
    private bool _isClosing = false;

    public AchieveAnim(string key_get)
    {
        try
        {
            key = key_get;
            InitializeComponent();

            elements = new List<VisualElement>()
            {
                title, subtitle2, cont2
            };

            // Скрываем дополнительные элементы
            foreach (var el in elements)
            {
                el.Opacity = 0;
            }

            // Загружаем данные достижения
            LoadAchievementData();

            cont2.BackgroundColor = Color.FromRgba(85, 85, 85, 0.2);

            // Запускаем анимацию
            Task.Run(async () => await InitializeAndPlayAsync());
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка в конструкторе: {ex}");
        }
    }

    private void LoadAchievementData()
    {
        try
        {
            using var stream = FileSystem.OpenAppPackageFileAsync("achievements.txt").GetAwaiter().GetResult();
            using var reader = new StreamReader(stream);

            string line;
            while ((line = reader.ReadLine()) != null)
            {
                var parts = line.Split(';');
                if (parts.Length > 0 && parts[0] == key)
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        title.Text = parts.Length > 1 ? parts[1] : "";
                        imgdir = parts.Length > 2 ? parts[2] : "";
                        condition.Text = parts.Length > 4 ? parts[4] : "";
                    });
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки данных: {ex}");
        }
    }

    private async Task InitializeAndPlayAsync()
    {
        try
        {
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await anim();
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка инициализации: {ex}");
        }
    }

    private async void main_Tapped(object sender, TappedEventArgs e)
    {
        if (_isClosing) return;

        try
        {
            System.Diagnostics.Debug.WriteLine($"Клик: tap={tap}");

            if (!tap)
            {
                System.Diagnostics.Debug.WriteLine("Анимация еще не завершена");
                return;
            }

            // Закрываем страницу по клику
            _isClosing = true;
            await ClosePage();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка: {ex}");
            _isClosing = false;
        }
    }

    private async Task ClosePage()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("Закрываем страницу");

            Preferences.Set("allow_achievement", true);

            // Останавливаем звуки
            await _audioLock.WaitAsync();
            try
            {
                _startPlayer?.Stop();
                _startPlayer?.Dispose();
                _startPlayer = null;

                _endPlayer?.Stop();
                _endPlayer?.Dispose();
                _endPlayer = null;
            }
            finally
            {
                _audioLock.Release();
            }

            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                try
                {
                    if (Navigation != null)
                    {
                        await Navigation.PopModalAsync();
                        System.Diagnostics.Debug.WriteLine("Страница закрыта");
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Ошибка при закрытии: {ex}");
                }
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка ClosePage: {ex}");
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        // Очищаем ресурсы
        Task.Run(async () =>
        {
            await _audioLock.WaitAsync();
            try
            {
                _startPlayer?.Stop();
                _startPlayer?.Dispose();
                _startPlayer = null;

                _endPlayer?.Stop();
                _endPlayer?.Dispose();
                _endPlayer = null;
            }
            finally
            {
                _audioLock.Release();
            }
        });

        Preferences.Set("allow_achievement", true);
    }

    private async Task anim()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("Анимация начата");

            // Проигрываем стартовый звук
            await PlayStartSound();

            await Task.Delay(200);

            // Анимация вращения
            for (float i = 181; i <= 361; i += 5)
            {
                float index = i;
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    img.RotationY = index;
                    if (Math.Abs(index - 271) < 0.1)
                    {
                        img.Source = imgdir;
                        System.Diagnostics.Debug.WriteLine("Изображение изменено");
                    }
                });
                await Task.Delay(10);
            }

            // Ждем немного и показываем детали
            await Task.Delay(500);
            await ShowDetails();

            tap = true;
            System.Diagnostics.Debug.WriteLine("Анимация завершена, можно закрывать");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка в анимации: {ex}");
            tap = true;
        }
    }

    private async Task ShowDetails()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("Показываем детали");

            // Проигрываем звук
            await PlayEndSound();

            // Плавное появление элементов
            for (float i = 0f; i <= 1.0f; i += 0.1f)
            {
                float opacity = i;
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    foreach (var el in elements)
                    {
                        el.Opacity = opacity;
                    }
                });
                await Task.Delay(15);
            }

            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                foreach (var el in elements)
                {
                    el.Opacity = 1;
                }
            });

            System.Diagnostics.Debug.WriteLine("Детали показаны");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка ShowDetails: {ex}");
        }
    }

    private async Task PlayStartSound()
    {
        await _audioLock.WaitAsync();
        try
        {
            _startPlayer?.Dispose();

            var audioManager = new AudioManager();
            using var track = await FileSystem.OpenAppPackageFileAsync("start.wav");
            var memoryStream = new MemoryStream();
            await track.CopyToAsync(memoryStream);
            memoryStream.Position = 0;

            _startPlayer = audioManager.CreatePlayer(memoryStream);
            _startPlayer.Play();

            System.Diagnostics.Debug.WriteLine("start.wav запущен");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка start.wav: {ex}");
        }
        finally
        {
            _audioLock.Release();
        }
    }

    private async Task PlayEndSound()
    {
        await _audioLock.WaitAsync();
        try
        {
            _endPlayer?.Dispose();

            var audioManager = new AudioManager();
            using var track = await FileSystem.OpenAppPackageFileAsync("end.wav");
            var memoryStream = new MemoryStream();
            await track.CopyToAsync(memoryStream);
            memoryStream.Position = 0;

            _endPlayer = audioManager.CreatePlayer(memoryStream);
            _endPlayer.Play();

            System.Diagnostics.Debug.WriteLine("end.wav запущен");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка end.wav: {ex}");
        }
        finally
        {
            _audioLock.Release();
        }
    }
}