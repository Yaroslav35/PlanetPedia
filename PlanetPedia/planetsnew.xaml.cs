using System.Diagnostics;

namespace PlanetPedia;

public partial class planetsnew : ContentPage
{
    bool run1 = false;
    bool run2 = false;
    bool run3 = false;
    List<string> unique = new List<string>();
    string empty = "sunmoons.txt";
    List<Image> asteroids = new List<Image>();
    List<Image> zonds = new List<Image>();

    List<string> asters = new List<string>() {"asteroid1.png", "asteroid2.png" , "asteroid3.png" , "asteroid4.png" , "asteroid5.png" };
    List<VisualElement> comps = new List<VisualElement>();
    bool mainSplash = true;
    public planetsnew()
	{
		InitializeComponent();
        Preferences.Set("allow_achievement", false);
        Preferences.Set("allow_splash", false);
        mainSplash = Preferences.Get("mainSplash", true);
        zonds = new List<Image>() {venus13, orion, iss, junona, cassini, newhorizontes};

        splash.IsVisible = false;
        foreach(VisualElement el in main) if (el != splash) comps.Add(el);

#if ANDROID || IOS
            Notificate();
#endif

#if DEBUG
        debugmode.IsVisible = true;
#endif

        if (!Preferences.Get("quick", true))
        {
            arrow.Rotation += 180;
            quickroad.Margin = new Thickness(10, 92, -43, 10);
            quicksett.Margin = new Thickness(10, 40, -43, 10);
        }

        //рандомная генерация поясов астероидов
        Random rand = new Random();
        bool haspsicea = false;
        bool haspluto = false;
        int maxast = 10;
        if (mainpois.Width < 500) maxast = 7;
        for(int i = 0; i <= rand.Next(7,maxast + 1); i++)
        {
            Image ast = new Image();
            ast.HeightRequest = 30;
            ast.Margin = new Thickness(5,rand.Next(-20,21),5,5);
            ast.BindingContext = "asteroid";
            ast.Source = asters[rand.Next(asters.Count)];
            mainpois.Children.Add(ast);
            asteroids.Add(ast);

            if (rand.Next(1, 101) == 1 && !haspsicea)
            {
                ast.Source = "psicea.png";
                ast.BindingContext = "psicea";
                haspsicea = true;
                
                TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
                ast.GestureRecognizers.Add(tapGestureRecognizer);
                tapGestureRecognizer.Tapped += TapGestureRecognizer_Tapped;
            }
        }
        for (int i = 0; i <= rand.Next(7, maxast + 1); i++)
        {
            Image ast = new Image();
            ast.HeightRequest = 30;
            ast.Margin = new Thickness(5, rand.Next(-20, 21), 5, 5);
            ast.BindingContext = "asteroid";
            ast.Source = asters[rand.Next(asters.Count)];
            koiper.Children.Add(ast);
            asteroids.Add(ast);

            if (rand.Next(1, 101) == 1 && !haspluto)
            {
                ast.Source = "plutoreal.png";
                ast.HeightRequest = 70;
                ast.BindingContext = "pluto";
                haspluto = true;

                TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
                ast.GestureRecognizers.Add(tapGestureRecognizer);
                tapGestureRecognizer.Tapped += TapGestureRecognizer_Tapped;
            }
        }

        astro.Rotation = 0;
        spacei.Rotation = 0;
        settingsb.Rotation = 0;
        camerab.Rotation = 0;
        permission();
        Update();
        LateUpdate();
        Rot();

        //Hover hover = new Hover();
        //hover.ImageHover(sun);

        if (mainSplash) ShowSplash();
        else
        {
            Preferences.Set("allow_achievement", true);
            Preferences.Set("allow_splash", true);
        }
	}
    private async void hide(object sender, EventArgs e)
    {
        if(Preferences.Get("quick", true))
        {
            Preferences.Set("quick", false);
            for(int i = 13; i >= -43; i-=10)
            {
                await Task.Delay(10);
                arrow.Rotation += 30;
                quickroad.Margin = new Thickness(10, 92, i, 10);
                quicksett.Margin = new Thickness(10, 40, i, 10);
            }
            await Task.Delay(10);
            quickroad.Margin = new Thickness(10, 92, -53, 10);
            quicksett.Margin = new Thickness(10, 40, -53, 10);
        }
        else
        {
            Preferences.Set("quick", true);
            for (int i = -43; i <= 13; i += 10)
            {
                await Task.Delay(10);
                arrow.Rotation += 30;
                quickroad.Margin = new Thickness(10, 92, i, 10);
                quicksett.Margin = new Thickness(10, 40, i, 10);
            }
        }
            
    }
    private async void ShowSplash()
    {
        foreach (VisualElement el in comps) el.IsVisible = false;
        splash.IsVisible = true;
        this.BackgroundColor = Colors.Black;
        splash.Source = "mainsplash.gif";

        await Task.Delay(2000);

        for (float i = 1; i >= 0; i -= 0.1f)
        {
            splash.Opacity = i;
            await Task.Delay(50);
        }
        splash.IsVisible = false;
        foreach (VisualElement el in comps)
        {
            el.IsVisible = true;
            el.Opacity = 0;
        }
        for (float i = 0; i <= 1; i += 0.1f)
        {
            foreach (VisualElement el in comps) el.Opacity = i;
            await Task.Delay(50);
        }

        Preferences.Set("allow_achievement", true);
        Preferences.Set("allow_splash", true);
    }

    private void TapGestureRecognizer_Tapped(object? sender, TappedEventArgs e)
    {
        if ((sender as Image).BindingContext == "psicea") Navigation.PushAsync(new card("psicea.txt", "sunmoons.txt", true, 0));
        if ((sender as Image).BindingContext == "pluto") Navigation.PushAsync(new card("pluto.txt", "sunmoons.txt", true, 0));
    }
    private async void chestTapped(object sender, EventArgs e)
    {
        float tr = 0f;
        if(!Preferences.Get("gotkey", false))
        {
            textanim();
            for (int i = 1; i <= 5; i++)
            {
                chest.Margin = new Thickness(i, 0, 0, 0);
                await Task.Delay(20);
            }
            for (int i = 5; i <= -5; i++)
            {
                chest.Margin = new Thickness(i, 0, 0, 0);
                await Task.Delay(20);
            }
            for (int i = -5; i <= 0; i++)
            {
                chest.Margin = new Thickness(i, 0, 0, 0);
                await Task.Delay(20);
            }

        }
        else
        {
            chest.GestureRecognizers.Clear();
            chest.Opacity = 1;
            chest.Source = "supernova.png";
            await Task.Delay(200);
            chest.Opacity = 0.5;
            chest.Source = "sunc.png";

            //анимация освобождения
            chesttitle.Text = "Ой!";
            textanim();
            await Task.Delay(1000);
            for (int i = 0; i < 20; i++)
            {
                chest.Rotation += 1;
                await Task.Delay(10);
            }
            for (int i = 0; i < 40; i++)
            {
                chest.Rotation -= 1;
                await Task.Delay(10);
            }
            for (int i = 0; i < 20; i++)
            {
                chest.Rotation += 1;
                await Task.Delay(10);
            }
            chesttitle.Text = "Где я?";
            textanim();
            await Task.Delay(1000);

            //выдача ачивки
            Preferences.Set("sunpower", true);
        }

    }
    private async void textanim()
    {
        float tr = 0;
        chesttitle.Opacity = 0;
        while (tr <= 1f)
        {
            chesttitle.Opacity = tr;
            tr += 0.1f;
            await Task.Delay(20);
        }
        await Task.Delay(300);
        while (tr >= 0f)
        {
            chesttitle.Opacity = tr;
            tr -= 0.1f;
            await Task.Delay(20);
        }
    }
    private async void permission()
    {
        var readExternalPermission = await CheckAndRequestPermission<Permissions.StorageRead>();
        var writeExternalPermission = await CheckAndRequestPermission<Permissions.StorageWrite>();
        var mediaPermission = await CheckAndRequestPermission<Permissions.Media>();
    }
    public async Task<PermissionStatus> CheckAndRequestPermission<T>() where T : Permissions.BasePermission, new()
    {
        var status = await Permissions.CheckStatusAsync<T>();

        if (status == PermissionStatus.Granted)
            return status;

        status = await Permissions.RequestAsync<T>();
        return status;
    }
    private void sunb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("sun.txt", "sunmoons.txt", true, 0));
    }

    private void mercuryb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("mercury.txt", "mercurymoons.txt", true, 0));
    }

    private void venusb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("venus.txt", "venusmoons.txt", true, 0));
    }

    private void earthb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("earth.txt", "earthmoons.txt", true, 0));
    }

    private void marsb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("mars.txt", "marsmoons.txt", true, 0));
    }

    private void jupiterb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("jupiter.txt", "jupitermoons.txt", true, 0));
    }

    private void saturnb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("saturn.txt", "saturnmoons.txt", true, 0));
    }

    private void uranusb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("uranus.txt", "uranusmoons.txt", true, 0));
    }

    private void neptuneb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("neptune.txt", "neptunemoons.txt", true, 0));
    }

    private void neirob_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new neiro());
    }

    private void voyager_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("voyager2.txt", "sunmoons.txt", true, 0));
    }

    private async void spaceb_Clicked(object sender, EventArgs e)
    {
        int need = 5;
#if DEBUG
        need = 0;
#endif
        if (unique.Count >= need) await Navigation.PushAsync(new spacenew());
        else
        {
            redtext();
            for (int i = 1; i <= 5; i++)
            {
                spacei.Margin = new Thickness(i, 0, 0, 0);
                await Task.Delay(20);
            }
            for (int i = 5; i <= -5; i++)
            {
                spacei.Margin = new Thickness(i, 0, 0, 0);
                await Task.Delay(20);
            }
            for (int i = -5; i <= 0; i++)
            {
                spacei.Margin = new Thickness(i, 0, 0, 0);
                await Task.Delay(20);
            }
        }
    }
    private async void redtext()
    {
        spacestate.TextColor = Colors.Coral;
        await Task.Delay(300);
        spacestate.TextColor = Colors.White;
    }

    private void moonb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("moon.txt", empty, true, 0));
    }

    private void fobosb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("fobos.txt", empty, true, 0));
    }

    private void deimosb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("deimos.txt", empty, true, 0));
    }

    private void iob_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("io.txt", empty, true, 0));
    }

    private void callisto_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("callisto.txt", empty, true, 0));
    }

    private void amalteab_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("amaltea.txt", empty, true, 0));
    }

    private void ganymedeb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("ganymede.txt", empty, true, 0));
    }

    private void europab_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("europa.txt", empty, true, 0));
    }

    private void titanb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("titan.txt", empty, true, 0));
    }

    private void mimasb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("mimas.txt", empty, true, 0));
    }

    private void enceladusb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("enceladus.txt", empty, true, 0));
    }

    private void reyab_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("reya.txt", empty, true, 0));
    }

    private void yapetb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("yapet.txt", empty, true, 0));
    }

    private void dioneb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("dione.txt", empty, true, 0));
    }

    private void tephiab_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("tephia.txt", empty, true, 0));
    }

    private void mirandab_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("miranda.txt", empty, true, 0));
    }

    private void titaniab_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("titania.txt", empty, true, 0));
    }

    private void oberonb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("oberon.txt", empty, true, 0));
    }

    private void arielb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("ariel.txt", empty, true, 0));
    }

    private void umbrielb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("umbriel.txt", empty, true, 0));
    }

    private void tritoneb_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("tritone.txt", empty, true, 0));
    }

    private void tg_Tapped(object sender, EventArgs e)
    {
        if (!Preferences.Get("support", false)) Preferences.Set("support", true);
        Navigation.PushAsync(new web("https://t.me/planetpediaTezor"));
    }

    private void coll_Tapped(object sender, EventArgs e)
    {
        Navigation.PushModalAsync(new collect());
    }

    private void gal_Tapped(object sender, EventArgs e)
    {
        Navigation.PushModalAsync(new web("maingallery.html", true));
    }

    private async void Update()
    {
        run1 = true;
        while (run1)
        {
            await Task.Delay(100);

            foreach (string test in Preferences.Get("tests", "").Split(";")) if (!unique.Contains(test)) unique.Add(test);
            if (unique.Count > 0) unique.RemoveAt(0);

            if (Preferences.Get("zonds", true)) foreach (Image el in zonds) el.Opacity = 1;
            else foreach (Image el in zonds) el.Opacity = 0;

            astro.Rotation += 1;
            spacei.Rotation += 0.5;
            roadb.Rotation += 1;
            settingsb.Rotation += 1;
            quicksett.Rotation += 1;
            quickroad.Rotation += 1;
            foreach (Image img in asteroids) img.Rotation += 1;

            if (Math.Round(scrollview.ScrollY / 100, 1) <= 6)
            {
                scroll.IsVisible = false;
                arrow.IsVisible = false;
                quicksett.IsVisible = false;
                quickroad.IsVisible = false;
            }
            else
            {
                quicksett.IsVisible = true;
                quickroad.IsVisible = true;
                scroll.IsVisible = true;
                arrow.IsVisible = true;
                scroll.Opacity = Math.Min(1 - 2.0 / Math.Round(scrollview.ScrollY / 100, 1), 1);
                quicksett.Opacity = Math.Min(1 - 2.0 / Math.Round(scrollview.ScrollY / 100, 1), 1);
                quickroad.Opacity = Math.Min(1 - 2.0 / Math.Round(scrollview.ScrollY / 100, 1), 1);
                arrow.Opacity = Math.Min(1 - 2.0 / Math.Round(scrollview.ScrollY / 100, 1), 1) / 2;
            }

            scroll.Text = $"Расстояние: {Math.Round(scrollview.ScrollY / 100, 2)} ед";
            if (!Preferences.Get("deep", false) && Math.Round(scrollview.ScrollY / 100, 1) >= 300) Preferences.Set("deep", true);

            if(unique.Count >= 5)
            {
                if (!Preferences.Get("dates", "").Contains(DateTime.Now.ToString("dd.MM.yyyy"))) spacestate.Text = "Доступен ежедневный бонус!";
                else spacestate.Text = "";
            }
            else spacestate.Text = $"Осталось тестов до разблокировки: {5 - unique.Count}";
        }
    }

    private async void LateUpdate()
    {
        run2 = true;
        string text = "1001010101110 Console.WriteLine('PlanetPedia'); 1011101";
        string current = "";
        while(run2)
        {
            foreach(char el in text)
            {
                await Task.Delay(200);
                current += el;
                final.Text = current;
            }
            await Task.Delay(1500);
            current = "";

        }
    }

    private async void Rot()
    {
        run3 = true;
        while(run3)
        {
            double speed = Preferences.Get("rotate_speed", 1.0);
            if (speed > 0)
            {
                await Task.Delay((int)(100 / speed));
                int mult = 1;

                bool allowRot = Preferences.Get("allow_rot", true);
                bool reverse = Preferences.Get("reverse", false);

                if (reverse) mult = -1;
                else mult = 1;

                if (allowRot)
                {
                    earthbox.Rotation += 0.1f * mult;
                    earth.Rotation -= 0.1f * mult;
                    marsbox.Rotation += 0.1f * mult;
                    mars.Rotation -= 0.1f * mult;
                    jupiterbox.Rotation += 0.1f * mult;
                    jupiter.Rotation -= 0.1f * mult;
                    saturnbox.Rotation += 0.1f * mult;
                    saturn.Rotation -= 0.1f * mult;
                    uranusbox.Rotation += 0.1f * mult;
                    uranus.Rotation -= 0.1f * mult;
                    neptunebox.Rotation += 0.1f * mult;
                    neptune.Rotation -= 0.1f;
                }
            }
        }
    }
    private void settings_Tapped(object sender, EventArgs e)
    {
        Navigation.PushAsync(new settings());
    }
    private void neiro_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new neiro());
    }
    private void ton_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("ton618.txt", "sunmoons.txt", true, 0));
    }

    private void tresclick_Tapped(object sender, TappedEventArgs e)
    {
        tresimage.Opacity = 1;
        if (!Preferences.Get("tres", false)) Preferences.Set("tres", true);
    }
    private void roadb_Tapped(object sender, TappedEventArgs e)
    {
        Navigation.PushAsync(new road());
    }
    private async void Notificate()
    {
        if (Preferences.Get("daily_notification", true))
        {
            // Отключаем уведомление
            try { NotificationDateTime.CancelNotification(1); } catch { }
            await NotificationDateTime.ScheduleNotification(
                    new TimeSpan(12, 0, 0), // 12:00
                    "Ежедневный бонус",
                    "Не забудь про ежедневный бонус!",
                    notificationId: 1
                );
        }
    }

    private void ContentPage_SizeChanged(object sender, EventArgs e)
    {
        splash.WidthRequest = Math.Min(500, 0.8*Window.Width);
        splash.HeightRequest = splash.WidthRequest;
    }
}