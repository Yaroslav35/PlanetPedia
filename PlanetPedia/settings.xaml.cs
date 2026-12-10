using System.Net.NetworkInformation;

namespace PlanetPedia;

public partial class settings : ContentPage
{
    bool video;
    bool obj;
    bool mus;
    bool vib;
    bool testsc;
    bool splashh;
    bool isrun = false;
    bool initialized = false;
    bool anim = false;
    bool splashO = true;
    bool allowRot = true;
    bool reverse = false;
    bool zonds = true;

    bool run = false;
    public settings()
	{
		InitializeComponent();
        List<VisualElement> elements = new List<VisualElement>() {block1, block2, block6, block7, block3, block4, block5};
        anim = true;
#if ANDROID
            vid_desc.Margin = new Thickness(5,13,0,0);
            obj_desc.Margin = new Thickness(5,13,0,0);
            music_desc.Margin = new Thickness(5,13,0,0);
            vibro_desc.Margin = new Thickness(5,13,0,0);
            testscheck_desc.Margin = new Thickness(5,13,0,0);
            splash_desc.Margin = new Thickness(5,13,0,0);
#endif

        foreach (VisualElement element in elements) element.Opacity = 0;

        border1.BackgroundColor = Color.FromRgba(85, 85, 85, 0.2);
        border2.BackgroundColor = Color.FromRgba(85, 85, 85, 0.2);
        border3.BackgroundColor = Color.FromRgba(85, 85, 85, 0.2);
        border4.BackgroundColor = Color.FromRgba(85, 85, 85, 0.2);
        border5.BackgroundColor = Color.FromRgba(85, 85, 85, 0.2);
        border6.BackgroundColor = Color.FromRgba(85, 85, 85, 0.2);
        border7.BackgroundColor = Color.FromRgba(85, 85, 85, 0.2);

        daily.IsChecked = Preferences.Get("daily_notification", true);

        sett2.IsVisible = false;
        border3.IsVisible = false;


#if WINDOWS || MACCATALYST
        block7.IsVisible = false;
#endif
    }
    private async void rot()
    {
        run = true;
        while(run)
        {
            double speed = Preferences.Get("rotate_speed", 1.0);
            await Task.Delay((int)(100 / speed));
            int mult = 1;

            bool allowRot = Preferences.Get("allow_rot", true);
            bool reverse = Preferences.Get("reverse", false);

            if (reverse) mult = -1;
            else mult = 1;

            if(allowRot) orbit.Rotation += 0.1f * mult;
        }
    }
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        run = false;
    }
    protected async override void OnAppearing()
    {
        base.OnAppearing();
        rot();
        List<VisualElement> elements = new List<VisualElement>() { block1, block2, block6, block7, block3, block4, block5 };
        video = Preferences.Get("video", true);
        videos.IsToggled = video;
        obj = Preferences.Get("obj", true);
        objs.IsToggled = video;
        mus = Preferences.Get("music", true);
        music.IsToggled = mus;
        vib = Preferences.Get("vibro", true);
        vibro.IsToggled = vib;
        testsc = Preferences.Get("testscheck", true);
        testscheck.IsToggled = testsc;
        splashh = Preferences.Get("allow_splash", true);
        splash.IsToggled = splashh;
        speeds.Value = Preferences.Get("rotate_speed", 1.0);
        splashO = Preferences.Get("mainSplash", true);
        showsplash.IsChecked = splashO;
        allowRot = Preferences.Get("allow_rot", true);
        rotCheck.IsChecked = allowRot;
        reverse = Preferences.Get("reverse", false);
        reverseCheck.IsChecked = reverse;
        zonds = Preferences.Get("zonds", true);
        allowZonds.IsChecked = zonds;

        if (allowRot) rotcontainer.IsVisible = true;
        else rotcontainer.IsVisible = false;

        string tests = Preferences.Get("tests","");
        List<string> unique = new List<string>();
        foreach(string test in tests.Split(';'))
        {
            if(!unique.Contains(test)) unique.Add(test);
        }
        unique.RemoveAt(0);
        count.Text = $"Пройдено тестов: {unique.Count}";
        foreach (string test in unique)
        {
            HorizontalStackLayout hor = new HorizontalStackLayout();
            testsview.Add(hor);

            Image image = new Image();
            image.Source = "testico.png";
            image.HeightRequest = 50;
            image.Margin = new Thickness(20);
            hor.Add(image);

            Label name = new Label();
            name.Text = test;
            name.TextColor = Colors.White;
            name.FontSize = 24;
            name.FontAttributes = FontAttributes.Bold;
            name.VerticalOptions = LayoutOptions.Center;
            hor.Add(name);
        }
        initialized = true;

        await Task.Delay(300);
        foreach (VisualElement element in elements)
        {
            float tr = anim ? 0f : 1f;
            while (tr < 1)
            {
                tr += 0.1f;
                element.Opacity = tr;
                await Task.Delay(10);
            }
            await Task.Delay(10);
        }
        anim = false;
    }
    private void back_Clicked(object sender, EventArgs e)
    {
		Navigation.PushAsync(new MainPage());
    }

    private void wikib_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new web("https://ru.wikipedia.org"));
    }


    private void video_Toggled(object sender, ToggledEventArgs e)
    {
        video = videos.IsToggled;
        Preferences.Set("video", video);
    }

    private void objs_Toggled(object sender, ToggledEventArgs e)
    {
        obj = objs.IsToggled;
        Preferences.Set("obj", obj);
    }

    private void objb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new web("https://sketchfab.com/"));
    }

    private void music_Toggled(object sender, ToggledEventArgs e)
    {
        mus = music.IsToggled;
        Preferences.Set("music", mus);
    }

    private void vibro_Toggled(object sender, ToggledEventArgs e)
    {
        vib = vibro.IsToggled;
        Preferences.Set("vibro", vib);

#if ANDROID || IOS
        if (vibro.IsToggled && initialized) Vibration.Default.Vibrate();
#endif

    }

    private async void offlineb_Clicked(object sender, EventArgs e)
    {
        var readExternalPermission = await CheckAndRequestPermission<Permissions.StorageRead>();
        var writeExternalPermission = await CheckAndRequestPermission<Permissions.StorageWrite>();
        var mediaPermission = await CheckAndRequestPermission<Permissions.Media>();
        if(readExternalPermission == PermissionStatus.Granted && writeExternalPermission == PermissionStatus.Granted && mediaPermission == PermissionStatus.Granted) await Navigation.PushAsync(new offline());

    }

    public async Task<PermissionStatus> CheckAndRequestPermission<T>() where T : Permissions.BasePermission, new()
    {
        var status = await Permissions.CheckStatusAsync<T>();

        if (status == PermissionStatus.Granted)
            return status;

        status = await Permissions.RequestAsync<T>();
        return status;
    }

    private void testscheck_Toggled(object sender, ToggledEventArgs e)
    {
        testsc = testscheck.IsToggled;
        Preferences.Set("testscheck", testsc);
    }

    private void speeds_DragCompleted(object sender, EventArgs e)
    {
        speedl.Text = $"Текущая скорость: {Math.Round(speeds.Value,1)}x";
        Preferences.Set("rotate_speed", Math.Round(speeds.Value, 1));
    }

    private async void daily_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (initialized)
        {
            if (daily.IsChecked)
            {
                try { NotificationDateTime.CancelNotification(1); } catch { }
                await NotificationDateTime.ScheduleNotification(
                    new TimeSpan(12, 0, 0), // 12:00
                    "Ежедневный бонус",
                    "Не забудь про ежедневный бонус!",
                    notificationId: 1
                );
                Preferences.Set("daily_notification", true);
            }
            else
            {
                NotificationDateTime.CancelNotification(1);
                Preferences.Set("daily_notification", false);
            }
        }
    }

    private void splash_Toggled(object sender, ToggledEventArgs e)
    {
        splashh = splash.IsToggled;
        Preferences.Set("allow_splash", splashh);
    }

    private void showsplash_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        splashO = showsplash.IsChecked;
        Preferences.Set("mainSplash", splashO);
    }

    private void rotCheck_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        allowRot = rotCheck.IsChecked;
        Preferences.Set("allow_rot", allowRot);

        if (allowRot) rotcontainer.IsVisible = true;
        else rotcontainer.IsVisible = false;
    }

    private void reverseCheck_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        reverse = reverseCheck.IsChecked;
        Preferences.Set("reverse", reverse);
    }

    private void allowZonds_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        zonds = allowZonds.IsChecked;
        Preferences.Set("zonds", zonds);
    }
}