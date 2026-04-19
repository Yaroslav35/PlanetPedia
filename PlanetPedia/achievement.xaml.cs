namespace PlanetPedia;

public partial class achievement : ContentPage
{
    string key = "";
    bool opened = false;
    bool looped = false;
    bool run = false;
    bool _isDisposed = false;

    string text = "", cond = "", imgdir = "";

    private CancellationTokenSource _rotateCts;
    private CancellationTokenSource _rotateAnimCts;

    public achievement(string key_get, bool opened_get)
    {
        key = key_get;
        opened = opened_get;
        InitializeComponent();

        //List<string> lines = File.ReadAllLines(Path.Combine(FileSystem.Current.AppDataDirectory, "achievements.txt")).ToList();
        using var stream = FileSystem.OpenAppPackageFileAsync("achievements.txt").Result;
        using var reader = new StreamReader(stream);

        var lines = new System.Collections.Generic.List<string>();
        string line;

        while ((line = reader.ReadLine()) != null)
        {
            lines.Add(line);
        }
        List<string> liners = lines.ToList();
        foreach (string liner in liners)
        {
            if (liner.Split(";")[0] == key)
            {
                title.Text = liner.Split(";")[1];
                imgdir = liner.Split(";")[2];
                text = liner.Split(";")[3];
                cond = liner.Split(";")[4];
            }
        }
        if (!opened) imgdir = "questionanime.jpeg";
        if (!opened) title.Text = "???";
        if (!opened) anim.IsVisible = false;
        img.Source = imgdir;
        desc.Text = opened ? text : "Откроется после получения карточки";
        condition.Text = cond;

        cont1.BackgroundColor = Color.FromRgba(85,85,85,0.2);
        cont2.BackgroundColor = Color.FromRgba(85, 85, 85, 0.2);
        anim.BackgroundColor = Color.FromRgba(85, 85, 85, 0.2);

        Loaded += OnPageLoaded;
    }

    private async void OnPageLoaded(object sender, EventArgs e)
    {
        await Task.Delay(100);
        RotateAnim();
        rotate();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _isDisposed = true;

        _rotateCts?.Cancel();
        _rotateAnimCts?.Cancel();

        _rotateCts?.Dispose();
        _rotateAnimCts?.Dispose();

        _rotateCts = null;
        _rotateAnimCts = null;
    }

    private void back_Clicked(object sender, EventArgs e)
    {
        Navigation.PopModalAsync();
    }

    private void img_Tapped(object sender, EventArgs e)
    {
        if (_isDisposed) return;

        _rotateCts?.Cancel();
        _rotateCts = null;

        RotateAnim();
    }

    private void VerticalStackLayout_SizeChanged(object sender, EventArgs e)
    {
        if (wid.Width > 400) img.WidthRequest = 200;
        else img.WidthRequest = 130;
    }

    private void anim_Clicked(object sender, EventArgs e)
    {
        Preferences.Set("allow_achievement", false);
        Navigation.PushModalAsync(new AchieveAnim(key));
    }

    private async void rotate()
    {
        if (_isDisposed) return;

        _rotateCts?.Cancel();
        _rotateCts?.Dispose();

        _rotateCts = new CancellationTokenSource();
        var token = _rotateCts.Token;

        int angle = 20;
        int dir = 1;
        run = true;

        try
        {
            while (run && !token.IsCancellationRequested && !_isDisposed)
            {
                if (looped)
                {
                    await Task.Delay(50, token).ConfigureAwait(false);

                    if (token.IsCancellationRequested || _isDisposed || img == null)
                        break;

                    angle += dir;

                    if (angle >= 30) dir = -1;
                    if (angle <= 1) dir = 1;

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        if (!_isDisposed && img != null)
                            img.RotationY = angle;
                    });
                }
                else
                {
                    await Task.Delay(100, token).ConfigureAwait(false);
                }
            }
        }
        catch (OperationCanceledException)
        {
            //
        }
        catch (ObjectDisposedException)
        {
            //
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in rotate: {ex.Message}");
        }
        finally
        {
            if (!_isDisposed)
            {
                _rotateCts?.Dispose();
                _rotateCts = null;
            }
        }
    }

    private async void RotateAnim()
    {
        // Если страница уже выгружена, выходим
        if (_isDisposed || img == null) return;

        // Отменяем предыдущую анимацию
        _rotateAnimCts?.Cancel();
        _rotateAnimCts?.Dispose();

        // Создаем новый токен отмены
        _rotateAnimCts = new CancellationTokenSource();
        var token = _rotateAnimCts.Token;

        looped = false;

        try
        {
            // Устанавливаем начальное положение
            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (!_isDisposed && img != null)
                    img.RotationY = 20;
            });

            for (int i = 1; i <= 380 && !token.IsCancellationRequested && !_isDisposed; i += 5)
            {
                await Task.Delay(10, token).ConfigureAwait(false);

                if (token.IsCancellationRequested || _isDisposed || img == null)
                    break;

                int currentAngle = i;

                // Обновляем UI в главном потоке
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (!_isDisposed && img != null)
                    {
                        img.RotationY = currentAngle;
                        if (currentAngle == 91) img.Source = "animecard.png";
                        if (currentAngle == 271) img.Source = imgdir;
                    }
                });
            }

            if (!token.IsCancellationRequested && !_isDisposed && img != null)
            {
                // Возвращаем в исходное положение
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (!_isDisposed && img != null)
                    {
                        img.RotationY = 20;
                        looped = true;
                    }
                });

                // Запускаем rotate заново после завершения RotateAnim
                if (!_isDisposed)
                {
                    _rotateCts?.Cancel();
                    _rotateCts?.Dispose();
                    _rotateCts = null;
                    rotate();
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Анимация была отменена - это нормально
        }
        catch (ObjectDisposedException)
        {
            // Объекты уже уничтожены
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in RotateAnim: {ex.Message}");
        }
        finally
        {
            if (!_isDisposed)
            {
                _rotateAnimCts?.Dispose();
                _rotateAnimCts = null;
            }
        }
    }
}