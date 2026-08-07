using System.Collections.Generic;
using System.Xml;

namespace PlanetPedia;

public partial class spacenew : ContentPage
{
    int lvl = 1;
    int expe = 0;
    bool run = false;

    List<VisualElement> asters = new List<VisualElement>();
    List<float> asterrots = new List<float>();
    List<string> asterpic = new List<string>();
    public spacenew()
	{
		InitializeComponent();
	}

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        run = false;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();

        if(Preferences.Get("gotkey", false)) key.IsVisible = false;
        else key.IsVisible = true;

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
        eartheaster();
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
            solarticks++;

            List<string> dates = Preferences.Get("dates", "").Split(";").ToList();
            if(dates.Contains(DateTime.Now.ToString("dd.MM.yyyy")))
            {
                DateTime tomorrow = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day).AddDays(1);
                rewardlbl.Text = (tomorrow - DateTime.Now).ToString(@"hh\:mm\:ss");
            }

            lvlpic.Rotation += 0.1;
            rot1.Rotation += 0.1;
            rot2.Rotation += 0.1;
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
        (asters[ind] as Image).Source = "supernova.png";
        asterrots[ind] = 0;
        Preferences.Set("asteroids", Preferences.Get("asteroids",0) + 1);
        CounterAnim();

        await Task.Delay(200);
        asters[ind].Opacity = 0;

        await Task.Delay(10000);
        asters[ind].Opacity = 1;
        asterrots[ind] = 0.1f;
        (asters[ind] as Image).Source = asterpic[ind];
    }
    private async void CounterAnim()
    {
        counter.Text = $"Разрушено {Preferences.Get("asteroids",0)} астероидов";
        float tr = 0;
        counter.Opacity = 0;
        while (tr <= 1f)
        {
            counter.Opacity = tr;
            tr += 0.1f;
            await Task.Delay(15);
        }
        await Task.Delay(300);
        while (tr >= 0f)
        {
            counter.Opacity = tr;
            tr -= 0.1f;
            await Task.Delay(10);
        }
    }

    private void pulsarClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new card("pulsar.txt", "sunmoons.txt", true, 0));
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