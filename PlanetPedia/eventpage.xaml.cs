namespace PlanetPedia;

public partial class eventpage : ContentPage
{
	public eventpage()
	{
		InitializeComponent();
	}

    private void web_Navigating(object sender, WebNavigatingEventArgs e)
    {
		if(e.Url.StartsWith("https://mauii.net"))
		{
			e.Cancel = true;
			string data = e.Url.Substring("https://mauii.net/".Length);
			int id = int.Parse(data.Split(';')[0]);
            int reward = int.Parse(data.Split(';')[1]);

			string ids = Preferences.Get("eventid", "");

			if(!ids.Contains(id.ToString()))
			{
				ids += $"{id};";
				Preferences.Set("eventid", ids);
				Preferences.Set("exp", Preferences.Get("exp", 0) + reward);
			}
        }
    }
}