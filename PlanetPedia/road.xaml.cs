
namespace PlanetPedia;

public partial class road : ContentPage
{
    List<string> unique = new List<string>();
    int coun = 0;
    public road()
	{
		InitializeComponent();
        foreach (VisualElement el in stack.Children) el.Opacity = 0;

        foreach (string test in Preferences.Get("tests", "").Split(";")) if (!unique.Contains(test)) unique.Add(test);
        if (unique.Count > 0) unique.RemoveAt(0);
        testcounter.Text = $"Осталось тестов: {5 - unique.Count}";
        if (unique.Count > 4) testcounter.IsVisible = false;

        foreach (VisualElement el in stack.Children) if (el is Border)
            {
                el.BackgroundColor = Color.FromRgba(85, 85, 85, 0.2);
                
                string[] parts = el.BindingContext.ToString().Split(":");

                if (parts[0] == "1" && Preferences.Get("learn", "").Contains(parts[1])) Hide(el as Border);
                else if (parts[0] == "2" && Preferences.Get("tests", "").Contains(parts[1])) Hide(el as Border);
                else if (parts[0] == "4" && Preferences.Get("dates", "").Length > 0) Hide(el as Border);
                else if (parts[0] == "5" && Preferences.Get("exp", 0) >= int.Parse(parts[1])) Hide(el as Border);
                else el.BindingContext = "1";
            }

        counter.Text = $"Прогресс {coun}/32 ({Math.Round(((double)coun * 100) / 32, 0)}%)";
        Anim();
    }
    private void Hide(Border sender)
    {
        sender.BindingContext = "0,5";

        sender.GestureRecognizers.Clear();

        HorizontalStackLayout hor = sender.Content as HorizontalStackLayout;
        VerticalStackLayout vert = hor.Children[1] as VerticalStackLayout;
        foreach (Label el in vert.Children) el.TextDecorations = TextDecorations.Strikethrough;

        coun += 1;
    }
    private async void Anim()
    {
        foreach(VisualElement el in stack.Children)
        {
            float max = float.Parse(el.BindingContext.ToString());
            for(float i = 0;  i < max; i += 0.1f)
            {
                el.Opacity = i;
                await Task.Delay(1);
            }
        }
    }

    private void tier1_Tapped(object sender, TappedEventArgs e)
    {
        Navigation.PushAsync(new card("sun.txt", "sunmoons.txt", true, 0));
    }
    private void tier4_Tapped(object sender, TappedEventArgs e)
    {
        Navigation.PushAsync(new card("mercury.txt", "sunmoons.txt", true, 0));
    }
    private void tier7_Tapped(object sender, TappedEventArgs e)
    {
        Navigation.PushAsync(new card("venus.txt", "sunmoons.txt", true, 0));
    }
    private void tier10_Tapped(object sender, TappedEventArgs e)
    {
        if (unique.Count >= 5) Navigation.PushAsync(new spacenew());
    }
    private void tier12_Tapped(object sender, TappedEventArgs e)
    {
        Navigation.PushAsync(new card("earth.txt", "earthmoons.txt", true, 0));
    }
    private void tier15_Tapped(object sender, TappedEventArgs e)
    {
        Navigation.PushAsync(new card("mars.txt", "marsmoons.txt", true, 0));
    }
    private void tier18_Tapped(object sender, TappedEventArgs e)
    {
        Navigation.PushAsync(new card("jupiter.txt", "jupitermoons.txt", true, 0));
    }
    private void tier21_Tapped(object sender, TappedEventArgs e)
    {
        Navigation.PushAsync(new card("saturn.txt", "saturnmoons.txt", true, 0));
    }
    private void tier24_Tapped(object sender, TappedEventArgs e)
    {
        Navigation.PushAsync(new card("uranus.txt", "uranusmoons.txt", true, 0));
    }
    private void tier27_Tapped(object sender, TappedEventArgs e)
    {
        Navigation.PushAsync(new card("neptune.txt", "neptunemoons.txt", true, 0));
    }
}