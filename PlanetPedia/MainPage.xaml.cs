namespace PlanetPedia
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            permission();
        }

        private async void permission()
        {
            var readExternalPermission = await CheckAndRequestPermission<Permissions.StorageRead>();
            var writeExternalPermission = await CheckAndRequestPermission<Permissions.StorageWrite>();
            var mediaPermission = await CheckAndRequestPermission<Permissions.Media>();
        }

        private void planetb_Clicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new planetsnew());
        }


        private void settings_Clicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new settings());
        }

        public async Task<PermissionStatus> CheckAndRequestPermission<T>() where T : Permissions.BasePermission, new()
        {
            var status = await Permissions.CheckStatusAsync<T>();

            if (status == PermissionStatus.Granted)
                return status;

            status = await Permissions.RequestAsync<T>();
            return status;
        }
    }
}
