namespace PlanetPedia;

public partial class randomtest : ContentPage
{
	public randomtest()
	{
		InitializeComponent();

        bor1.BackgroundColor = Color.FromRgba(105, 108, 138, 0.3);
        bor2.BackgroundColor = Color.FromRgba(105, 108, 138, 0.3);
    }

    private void easy_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new test("Лёгкий тест","","easy"));
    }
    private void hard_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new test("Сложный тест", "", "hard"));
    }
}