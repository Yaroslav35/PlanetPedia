namespace PlanetPedia
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            var _achievementService = new AchievementService();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
        
    }
}