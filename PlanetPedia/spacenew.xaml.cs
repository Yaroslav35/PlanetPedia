using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Xml;

namespace PlanetPedia;

public partial class spacenew : ContentPage
{
    int lvl = 1;
    int expe = 0;
    bool run = false;
    bool appear;
    int asteroids = 0;
    int perclick = 1;
    List<int> costs = new List<int>() { 0, 30, 100, 180, 250, 350, 480, 620, 800, 1000 };

    List<VisualElement> asters = new List<VisualElement>();
    List<float> asterrots = new List<float>();
    List<string> asterpic = new List<string>();
    public spacenew()
	{
		InitializeComponent();
        appear = true;

        if (!Preferences.Get("quick", true))
        {
            arrow.Rotation += 180;
            quickroad.Margin = new Thickness(10, 92, -43, 10);
            quicksett.Margin = new Thickness(10, 40, -43, 10);
        }
    }
    private async void hide(object sender, EventArgs e)
    {
        if (Preferences.Get("quick", true))
        {
            Preferences.Set("quick", false);
            for (int i = 13; i >= -43; i -= 10)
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

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        run = false;
        appear = false;
    }
    private void settings_Tapped(object sender, EventArgs e)
    {
        Navigation.PushAsync(new settings());
    }
    private void roadb_Tapped(object sender, EventArgs e)
    {
        Navigation.PushAsync(new road());
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();

        if(Preferences.Get("gotkey", false)) key.IsVisible = false;
        else key.IsVisible = true;

        asteroids = Preferences.Get("asteroids", 0);
        perclick = Preferences.Get("perclick", 1);
        counter.Text = $"Разрушено астероидов: {asteroids}";
        adding.Text = $"+{perclick} за астероид";

        if (perclick != costs.Count) update.Text = $"Улучшение: {costs[perclick]}";
        else update.Text = "Улучшение MAX";

            run = true;
        List<int> days = new List<int>();
        List<string> dates = Preferences.Get("dates", "").Split(";").ToList();
        if (!dates.Contains(DateTime.Now.ToString("dd.MM.yyyy")))
        {
            rewardlbl.Text = "Забрать!";
        }
        else
        {
            rewardlbl.Text = "Заходи завтра!";
        }

        scroll.Text = "Расстояние: 0 св. лет";

        expe = Preferences.Get("exp", 0);
        lvl = 0;
        while (expe >= 100 * lvl && lvl <= 100)
        {
            expe -= 100 * lvl;
            lvl++;
        }
        if (lvl == 101) lvl = 100;
        labellvl.Text = lvl.ToString();
        labellvl.TextColor = Colors.White;
        progress.Text = $"Опыт: {expe}/{lvl * 100}";
        lvltitle.Text = $"Уровень {lvl}";

        if (lvl < 11) lvlpic.Source = "asterlvl1.png";
        else if (lvl > 10 && lvl < 21)
        {
            lvlpic.Source = "asterlvl2.png";
            labellvl.TextColor = Colors.Black;
        }
        else if (lvl > 20 && lvl < 31)
        {
            lvlpic.Source = "asterlvl3.png";
            labellvl.TextColor = Colors.Black;
        }
        else if (lvl > 30 && lvl < 41) lvlpic.Source = "asterlvl4.png";
        else if (lvl > 40 && lvl < 51) lvlpic.Source = "asterlvl5.png";
        else if (lvl > 50 && lvl < 61) lvlpic.Source = "asterlvl6.png";
        else if (lvl > 60 && lvl < 71) lvlpic.Source = "asterlvl7.png";
        else if (lvl > 70 && lvl < 81) lvlpic.Source = "asterlvl8.png";
        else if (lvl > 80 && lvl < 91) lvlpic.Source = "asterlvl9.png";
        else lvlpic.Source = "asterlvl10.png";

        int prestige = 0;
        expe = Preferences.Get("exp", 0);
        if (expe >= 495000)
        {
            int prestigeexp = Preferences.Get("exp", 0) - 495000;
            prestige = prestigeexp / 10000;
            labellvl.Text = (prestige + 1).ToString();
            lvlpic.Source = "asterlvl11.png";
            progress.Text = $"Опыт: {prestigeexp % 10000}/10000";
            lvltitle.Text = $"Престиж {prestige + 1}";
        }

        asters = new List<VisualElement>() { easter2, easter3, easter4, easter5, easter6, easter7 };
        asterrots = new List<float>() { 0.1f, 0.1f, 0.1f, 0.1f, 0.1f, 0.1f };
        asterpic = new List<string>() { "asterlvl2.png", "asterlvl4.png", "asterlvl6.png", "asterlvl8.png", "asterlvl9.png", "asterlvl11.png" };

        rotate();
        Learn();
        eartheaster();
    }

    private async void Learn()
    {
        await Task.Delay(30000);
        string learn = Preferences.Get("learn", "");

        if (!learn.Contains("space") && appear) learn += "space;";
        Preferences.Set("learn", learn);
    }

    private void scrollview_Scrolled(object sender, ScrolledEventArgs e)
    {
        double dist = Math.Round(scrollview.ScrollY / 100, 2);
        scroll.Text = $"Расстояние: {dist} св. лет";
    }
    private void keyTapped(object sender, EventArgs e)
    {
        Preferences.Set("gotkey", true);
        key.IsVisible = false;
    }
    private void testsClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new randomtest());
    }
    private void chestClicked(object sender, EventArgs e)
    {
        List<int> days = new List<int>();
        List<string> dates = Preferences.Get("dates", "").Split(";").ToList();
        if (!dates.Contains(DateTime.Now.ToString("dd.MM.yyyy")))
        {
            string date = Preferences.Get("dates", "");
            Preferences.Set("dates", date + ";" + DateTime.Now.ToString("dd.MM.yyyy"));

            int expe = Preferences.Get("exp", 0);
            Preferences.Set("exp", expe + 500);
            OnAppearing();
        }
    }
    private async void eartheaster()
    {
        Random rand = new Random();
        while(run)
        {
            await Task.Delay(100);

            if (rand.Next(0, 30) == 5)
            {
                easter9.Source = "earth.png";
                await Task.Delay(200);
                easter9.Source = "sun.png";
            }
        }
    }
    private async void rotate()
    {
        int solarticks = 0;
        int scalemult = 1;
        while(run)
        {
            await Task.Delay(10);

            //видимость скролла
            double dist = Math.Round(scrollview.ScrollY / 100, 2);
            if (dist <= 6)
            {
                scroll.IsVisible = false;
                quicksett.IsVisible = false;
                quickroad.IsVisible = false;
                arrow.IsVisible = false;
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

            solarticks++;

            List<string> dates = Preferences.Get("dates", "").Split(";").ToList();
            if(dates.Contains(DateTime.Now.ToString("dd.MM.yyyy")))
            {
                DateTime tomorrow = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(1);
                rewardlbl.Text = (tomorrow - DateTime.Now).ToString(@"hh\:mm\:ss");
            }

            quickroad.Rotation += 0.1f;
            quicksett.Rotation += 0.1f;
            lvlpic.Rotation += 0.1;
            rot1.Rotation += 0.1;
            rot2.Rotation += 0.1;
            rot5.Rotation += 0.1;
            rot3.Rotation += 1;
            rot4.Rotation += 0.05;
            easter8.Rotation += 0.05f;
            key.Rotation += 0.1;

            foreach (var el in asters) el.Rotation += asterrots[int.Parse(el.BindingContext.ToString())];

            if (easter1.Scale >= 1.2) scalemult = -1;
            if (easter1.Scale <= 1) scalemult = 1;

            easter1.Scale += 0.002f * scalemult;

            if(solarticks == 120 * 100)
            {
                solareaster();
                solarticks = 0;
            }
        }
    }
    private async void solareaster()
    {
        int x = -800;
        while(x < 2500)
        {
            if(!Preferences.Get("solar", false))
            {
                if (x > -200 && x < 500 && solarlabel.Opacity < 1) solarlabel.Opacity += 0.1f;
                else if (x > 800 && solarlabel.Opacity > 0) solarlabel.Opacity -= 0.1f;
            }
                
            x += 5;
            await Task.Delay(5);
            solarcontainer.Margin = new Thickness(x, 10000, 0, 0);
        }
    }
    private async void boomTapped(object sender, EventArgs e)
    {
        int ind = int.Parse((sender as VisualElement).BindingContext.ToString());

        if((asters[ind] as Image).Opacity != 0 && (asters[ind] as Image).Source != ImageSource.FromFile("supernova.png"))
        {
            (asters[ind] as Image).Source = ImageSource.FromFile("supernova.png");
            asterrots[ind] = 0;
            asteroids += perclick;
            Preferences.Set("asteroids", asteroids);
            counter.Text = $"Разрушено астероидов: {asteroids}";

            await Task.Delay(200);
            asters[ind].Opacity = 0;
            (asters[ind] as Image).Source = asterpic[ind];

            await Task.Delay(10000);
            
            for(float tr = 0f; tr <= 1f; tr += 0.1f)
            {
                await Task.Delay(20);
                asters[ind].Opacity = tr;
            }

            asterrots[ind] = 0.1f;
        }
    }
    private async void UpdateTapped(object sender, EventArgs e)
    {
        if (costs.Count != perclick)
        {
            if (asteroids >= costs[perclick])
            {
                update.TextColor = Colors.LightGreen;
                buy.Stroke = Colors.LightGreen;
                asteroids -= costs[perclick];
                perclick++;

                counter.Text = $"Разрушено астероидов: {asteroids}";
                adding.Text = $"+{perclick} за астероид";
                if (perclick != costs.Count) update.Text = $"Улучшение: {costs[perclick]}";
                else update.Text = "Улучшение MAX";

                Preferences.Set("asteroids", asteroids);
                Preferences.Set("perclick", perclick);

                await Task.Delay(300);
                update.TextColor = Colors.White;
                buy.Stroke = Colors.White;
            }
        }
        else
        {
            if (costs.Count != perclick)
            {
                update.TextColor = Colors.Salmon;
                buy.Stroke = Colors.Salmon;
                for (int i = 0; i <= 5; i++)
                {
                    buy.Margin = new Thickness(i, 20, 0, 0);
                    await Task.Delay(10);
                }
                for (int i = 5; i <= -5; i--)
                {
                    buy.Margin = new Thickness(i, 20, 0, 0);
                    await Task.Delay(10);
                }
                for (int i = -5; i <= 0; i++)
                {
                    buy.Margin = new Thickness(i, 20, 0, 0);
                    await Task.Delay(10);
                }
                update.TextColor = Colors.White;
                buy.Stroke = Colors.White;
            }
        }
    }

    private void pulsarClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("pulsar.txt", "sunmoons.txt", true, 0));
    }
    private void eventClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new eventpage());
    }
    private void cometClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("comet.txt", "sunmoons.txt", true, 0));
    }
    private void keplerClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("kepler22.txt", "sunmoons.txt", true, 0));
    }
    private void proximaClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("proximab.txt", "sunmoons.txt", true, 0));
    }
    private void gjClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("gj1214b.txt", "sunmoons.txt", true, 0));
    }
    private void corotClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("corot7b.txt", "sunmoons.txt", true, 0));
    }
    private void hdClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("hd189733ab.txt", "sunmoons.txt", true, 0));
    }
    private void tresClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("tres2b.txt", "sunmoons.txt", true, 0));
    }
    private void oortaClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("oorta.txt", "sunmoons.txt", true, 0));
    }
    private void milkywayClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("milkyway.txt", "sunmoons.txt", true, 0));
    }
    private void attractorClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("attractor.txt", "sunmoons.txt", true, 0));
    }
    private void voidClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("void.txt", "sunmoons.txt", true, 0));
    }
    private void nebulaClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("nebula.txt", "sunmoons.txt", true, 0));
    }
    private void laniakeaClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("laniakea.txt", "sunmoons.txt", true, 0));
    }
    private void webClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("webspace.txt", "sunmoons.txt", true, 0));
    }
    private void blackholeClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("blackhole.txt", "sunmoons.txt", true, 0));
    }
    private void supersaturnClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("supersaturn.txt", "sunmoons.txt", true, 0));
    }
    private void solar_Tapped(object sender, EventArgs e)
    {
        Preferences.Set("solar", true);
    }
}