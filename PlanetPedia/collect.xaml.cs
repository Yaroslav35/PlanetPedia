namespace PlanetPedia;

public partial class collect : ContentPage
{
	bool run = false;
	List<VisualElement> els = new List<VisualElement>();
    List<VisualElement> cards = new List<VisualElement>();
    public collect()
	{
		InitializeComponent();
		els = new List<VisualElement>()
		{
			suncont, mercurycont, venuscont, earthcont,
			marscont, jupitercont, saturncont, uranuscont, neptunecont,
			level10coun, level20coun, level30coun, level40coun, level50coun, level60coun, level70coun, level80coun, level90coun, level100coun, scientistcoun,
			explorercoun, deepcoun, trescoun, supportcoun, plutocont, sunpowercoun, asterscoun,
            solarcoun
		};
		cards = new List<VisualElement>()
		{
			sun, mercury, venus, earth, mars,
			jupiter, saturn, uranus, neptune,
			level10, level20, level30, level40, level50, level60, level70, level80, level90, level100, scientist,
			explorer, deep, tres, support, pluto, sunpower, asters,
            solar
		};
		rotate();

        string tests = Preferences.Get("tests", "");
        List<string> unique = new List<string>();
        foreach (string test in tests.Split(';'))
        {
            if (!unique.Contains(test)) unique.Add(test);
        }
        unique.RemoveAt(0);
		Console.WriteLine(unique);

		int expe = 0, lvl = 0;
        expe = Preferences.Get("exp", 0);
        while (expe >= 100 * lvl && lvl <= 100)
        {
            expe -= 100 * lvl;
            lvl++;
        }
        if (lvl == 101) lvl = 100;

		//отображение полученных карт
		//Солнечная система
		int solarpoints = 0;
        List<string> objtest = new List<string>()
        {
            "Пульсар","Чёрная дыра","Комета","Облако Оорта","Млечный путь",
            "Великий Аттрактор","Воид","Туманность","Ланиакея","Космическая паутина"
        };
        List<string> exos = new List<string>()
        {
            "Kepler-22 b","Corot-7b","Tres-2b","Проксима Центавра b",
            "HD 189733 A b","J1407 b (Суперсатурн)","GJ 1214b"
        };
		if (unique.Contains("Солнце") && unique.Contains("Солнце контрольный"))
		{
			sun.Source = "sunanime.png";
			suntext.Text = "Рассвет";
			solarpoints++;
		}
		if (unique.Contains("Меркурий") && unique.Contains("Меркурий контрольный"))
		{
			mercury.Source = "mercuryanime.jpeg";
            mercurytext.Text = "Лунная планета";
            solarpoints++;
        }
		if (unique.Contains("Венера") && unique.Contains("Венера контрольный"))
		{
			venus.Source = "venusanime.jpeg";
            venustext.Text = "Богиня красоты";
            solarpoints++;
        }
		if (unique.Contains("Земля") && unique.Contains("Земля контрольный"))
		{
			earth.Source = "earthanime.jpeg";
            earthtext.Text = "Колыбель разума";
            solarpoints++;
        }
		if (unique.Contains("Марс") && unique.Contains("Марс контрольный"))
		{
			mars.Source = "marsanime.jpeg";
            marstext.Text = "Красная планета";
            solarpoints++;
        }
		if (unique.Contains("Юпитер") && unique.Contains("Юпитер контрольный"))
		{
			jupiter.Source = "jupiteranime.jpeg";
            jupitertext.Text = "Защитник";
            solarpoints++;
        }
		if (unique.Contains("Сатурн") && unique.Contains("Сатурн контрольный"))
		{
			saturn.Source = "saturnanime.jpeg";
            saturntext.Text = "Властелин колец";
            solarpoints++;
        }
		if (unique.Contains("Уран") && unique.Contains("Уран контрольный"))
		{
			uranus.Source = "uranusanime.jpeg";
            uranustext.Text = "Жажда холода";
            solarpoints++;
        }
		if (unique.Contains("Нептун") && unique.Contains("Нептун контрольный"))
		{
			neptune.Source = "neptuneanime.jpeg";
            neptunetext.Text = "На окраине";
            solarpoints++;
        }
        if (unique.Contains("Плутон"))
        {
            pluto.Source = "plutoanime.png";
            plutotext.Text = "Планета с сердцем";
            solarpoints++;
        }
        solarsystem.Text = $"Солнечная система ({solarpoints}/10)";
		//Освоители космоса
		int exppoints = 0;
		if (lvl >= 10)
		{
			level10.Source = "level10anime.jpeg";
            level10text.Text = "Юные космонавты";
            exppoints++;
		}
        if (lvl >= 20)
        {
            level20.Source = "level20anime.png";
            level20text.Text = "Галактический меч";
            exppoints++;
        }
        if (lvl >= 30)
        {
            level30.Source = "level30anime.png";
            level30text.Text = "Техногород";
            exppoints++;
        }
        if (lvl >= 40)
        {
            level40.Source = "level40anime.png";
            level40text.Text = "Космический король";
            exppoints++;
        }
        if (lvl >= 50)
		{
			level50.Source = "level50anime.jpeg";
            level50text.Text = "Космовоин";
            exppoints++;
        }
        if (lvl >= 60)
        {
            level60.Source = "level60anime.png";
            level60text.Text = "Сфера Дайсона";
            exppoints++;
        }
        if (lvl >= 70)
        {
            level70.Source = "level70anime.png";
            level70text.Text = "Космополис";
            exppoints++;
        }
        if (lvl >= 80)
        {
            level80.Source = "level80anime.png";
            level80text.Text = "Космический корабль";
            exppoints++;
        }
        if (lvl >= 90)
        {
            level90.Source = "level90anime.png";
            level90text.Text = "Кольцевая";
            exppoints++;
        }
        if (lvl >= 100)
		{
			level100.Source = "level100anime.jpeg";
            level100text.Text = "Цивилизация";
            exppoints++;
        }
        if (objtest.All(unique.Contains))
        {
            scientist.Source = "scientistanime.jpeg";
            scientisttext.Text = "Учёный-исследователь";
            exppoints++;
        }
        if (exos.All(unique.Contains))
        {
            explorer.Source = "exploreranime.jpeg";
            explorertext.Text = "Путешественник";
            exppoints++;
        }
        explorers.Text = $"Освоители космоса ({exppoints}/12)";
		//тайны вселенной
		int secpoints = 0;
		if (Preferences.Get("deep", false))
		{
			deep.Source = "deepanime.jpeg";
            deeptext.Text = "Глубь пространства";
            secpoints++;
		}
        if (Preferences.Get("tres", false))
        {
            tres.Source = "tresanime.jpeg";
            trestext.Text = "Планета тьмы";
            secpoints++;
        }
        if (Preferences.Get("support", false))
        {
            support.Source = "supportanime.jpeg";
            supporttext.Text = "Поддержка";
            secpoints++;
        }
        secrets.Text = $"Тайны Вселенной ({secpoints}/3)";
        //неизвестность
        int unknown = 0;
        if(Preferences.Get("sunpower", false))
        {
            sunpower.Source = "sunpoweranime.gif";
            sunpowertext.Text = "Солнечная фигура";
            unknown++;
        }
        if(Preferences.Get("asteroids", 0) >= 100)
        {
            asters.Source = "astersanime.gif";
            asterstext.Text = "Самоцветы";
            unknown++;
        }
        if (Preferences.Get("solar", false))
        {
            solar.Source = "solaranime.gif";
            solartext.Text = "Планетарная система";
            unknown++;
        }
        easters.Text = $"Неизвестность ({unknown}/3)";
    }

    private void back_Clicked(object sender, EventArgs e)
    {
		Navigation.PopModalAsync();
    }

	private void sun_Tapped(object sender, EventArgs e)
	{
		if(suntext.Text != "???") Navigation.PushModalAsync(new achievement("sun", true));
		else Navigation.PushModalAsync(new achievement("sun", false));
    }
    private void mercury_Tapped(object sender, EventArgs e)
    {
        if (mercurytext.Text != "???") Navigation.PushModalAsync(new achievement("mercury", true));
        else Navigation.PushModalAsync(new achievement("mercury", false));
    }
    private void venus_Tapped(object sender, EventArgs e)
    {
        if (venustext.Text != "???") Navigation.PushModalAsync(new achievement("venus", true));
        else Navigation.PushModalAsync(new achievement("venus", false));
    }
    private void earth_Tapped(object sender, EventArgs e)
    {
        if (earthtext.Text != "???") Navigation.PushModalAsync(new achievement("earth", true));
        else Navigation.PushModalAsync(new achievement("earth", false));
    }
    private void mars_Tapped(object sender, EventArgs e)
    {
        if (marstext.Text != "???") Navigation.PushModalAsync(new achievement("mars", true));
        else Navigation.PushModalAsync(new achievement("mars", false));
    }
    private void jupiter_Tapped(object sender, EventArgs e)
    {
        if (jupitertext.Text != "???") Navigation.PushModalAsync(new achievement("jupiter", true));
        else Navigation.PushModalAsync(new achievement("jupiter", false));
    }
    private void saturn_Tapped(object sender, EventArgs e)
    {
        if (saturntext.Text != "???") Navigation.PushModalAsync(new achievement("saturn", true));
        else Navigation.PushModalAsync(new achievement("saturn", false));
    }
    private void uranus_Tapped(object sender, EventArgs e)
    {
        if (uranustext.Text != "???") Navigation.PushModalAsync(new achievement("uranus", true));
        else Navigation.PushModalAsync(new achievement("uranus", false));
    }
    private void neptune_Tapped(object sender, EventArgs e)
    {
        if (neptunetext.Text != "???") Navigation.PushModalAsync(new achievement("neptune", true));
        else Navigation.PushModalAsync(new achievement("neptune", false));
    }
    private void pluto_Tapped(object sender, EventArgs e)
    {
        if (plutotext.Text != "???") Navigation.PushModalAsync(new achievement("pluto", true));
        else Navigation.PushModalAsync(new achievement("pluto", false));
    }
    private void level10_Tapped(object sender, EventArgs e)
    {
        if (level10text.Text != "???") Navigation.PushModalAsync(new achievement("level10", true));
        else Navigation.PushModalAsync(new achievement("level10", false));
    }
    private void level20_Tapped(object sender, EventArgs e)
    {
        if (level20text.Text != "???") Navigation.PushModalAsync(new achievement("level20", true));
        else Navigation.PushModalAsync(new achievement("level20", false));
    }
    private void level30_Tapped(object sender, EventArgs e)
    {
        if (level30text.Text != "???") Navigation.PushModalAsync(new achievement("level30", true));
        else Navigation.PushModalAsync(new achievement("level30", false));
    }
    private void level40_Tapped(object sender, EventArgs e)
    {
        if (level40text.Text != "???") Navigation.PushModalAsync(new achievement("level40", true));
        else Navigation.PushModalAsync(new achievement("level40", false));
    }
    private void level50_Tapped(object sender, EventArgs e)
    {
        if (level50text.Text != "???") Navigation.PushModalAsync(new achievement("level50", true));
        else Navigation.PushModalAsync(new achievement("level50", false));
    }
    private void level60_Tapped(object sender, EventArgs e)
    {
        if (level60text.Text != "???") Navigation.PushModalAsync(new achievement("level60", true));
        else Navigation.PushModalAsync(new achievement("level60", false));
    }
    private void level70_Tapped(object sender, EventArgs e)
    {
        if (level70text.Text != "???") Navigation.PushModalAsync(new achievement("level70", true));
        else Navigation.PushModalAsync(new achievement("level70", false));
    }
    private void level80_Tapped(object sender, EventArgs e)
    {
        if (level80text.Text != "???") Navigation.PushModalAsync(new achievement("level80", true));
        else Navigation.PushModalAsync(new achievement("level80", false));
    }
    private void level90_Tapped(object sender, EventArgs e)
    {
        if (level90text.Text != "???") Navigation.PushModalAsync(new achievement("level90", true));
        else Navigation.PushModalAsync(new achievement("level90", false));
    }
    private void level100_Tapped(object sender, EventArgs e)
    {
        if (level100text.Text != "???") Navigation.PushModalAsync(new achievement("level100", true));
        else Navigation.PushModalAsync(new achievement("level100", false));
    }
    private void deep_Tapped(object sender, EventArgs e)
    {
        if (deeptext.Text != "???") Navigation.PushModalAsync(new achievement("deep", true));
        else Navigation.PushModalAsync(new achievement("deep", false));
    }
    private void tres_Tapped(object sender, EventArgs e)
    {
        if (trestext.Text != "???") Navigation.PushModalAsync(new achievement("tres", true));
        else Navigation.PushModalAsync(new achievement("tres", false));
    }
    private void support_Tapped(object sender, EventArgs e)
    {
        if (supporttext.Text != "???") Navigation.PushModalAsync(new achievement("support", true));
        else Navigation.PushModalAsync(new achievement("support", false));
    }
    private void scientist_Tapped(object sender, EventArgs e)
    {
        if (scientisttext.Text != "???") Navigation.PushModalAsync(new achievement("scientist", true));
        else Navigation.PushModalAsync(new achievement("scientist", false));
    }
    private void explorer_Tapped(object sender, EventArgs e)
    {
        if (explorertext.Text != "???") Navigation.PushModalAsync(new achievement("explorer", true));
        else Navigation.PushModalAsync(new achievement("explorer", false));
    }
    private void sunpower_Tapped(object sender, EventArgs e)
    {
        if (sunpowertext.Text != "???") Navigation.PushModalAsync(new achievement("sunpower", true));
        else Navigation.PushModalAsync(new achievement("sunpower", false));
    }
    private void asters_Tapped(object sender, EventArgs e)
    {
        if (asterstext.Text != "???") Navigation.PushModalAsync(new achievement("asteroids", true));
        else Navigation.PushModalAsync(new achievement("asteroids", false));
    }
    private void solar_Tapped(object sender, EventArgs e)
    {
        if (solartext.Text != "???") Navigation.PushModalAsync(new achievement("solar", true));
        else Navigation.PushModalAsync(new achievement("solar", false));
    }

    private async void rotate()
	{
		int angle = 0;
		int dir = 1;
		run = true;
		while (run)
		{
			await Task.Delay(100);
			foreach (var card in cards) card.RotationY = angle;
			if (angle > 30) dir = -1;
			if (angle == 1) dir = 1;
			angle += dir;
		}
	}
}