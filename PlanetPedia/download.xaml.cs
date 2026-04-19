using System;
using System.Net;

namespace PlanetPedia;

public partial class download : ContentPage
{
	Dictionary<string, string> urls = new Dictionary<string, string>()
	{
		{"sun", "https://getfile.dokpub.com/yandex/get/https://disk.yandex.com/i/DGdnPfNnqHEvrw"},
		{"mercury", "https://getfile.dokpub.com/yandex/get/https://disk.yandex.com/i/GkICFPOwd9J2Cw"},
        {"venus", "https://getfile.dokpub.com/yandex/get/https://disk.yandex.com/i/kTqxQJj7dVenrw"},
        {"earth", "https://getfile.dokpub.com/yandex/get/https://disk.yandex.com/i/zLWXlP4PEfJtAg"},
        {"mars", "https://getfile.dokpub.com/yandex/get/https://disk.yandex.com/i/yoJRP3C3_CgrWg"},
        {"jupiter", "https://getfile.dokpub.com/yandex/get/https://disk.yandex.com/i/GoAc4xQwkQKA5g"},
        {"saturn", "https://getfile.dokpub.com/yandex/get/https://disk.yandex.com/i/TLW-FDl2zkBk6g"},
        {"uranus", "https://getfile.dokpub.com/yandex/get/https://disk.yandex.com/i/umQCEuX7mcn72A"},
        {"neptune", "https://getfile.dokpub.com/yandex/get/https://disk.yandex.com/i/mMgFE1al2NRPQA"},
        {"moon", "https://getfile.dokpub.com/yandex/get/https://disk.yandex.com/i/uW6DAhxz5ilVuQ"},
        {"fobos", "https://getfile.dokpub.com/yandex/get/https://disk.yandex.com/i/l6WhWlFDy-vfbg"},
        {"io", "https://getfile.dokpub.com/yandex/get/https://disk.yandex.com/i/ILDP4jc0Z5qFEg"},
        {"titan", "https://getfile.dokpub.com/yandex/get/https://disk.yandex.com/i/HNkR-cjf9_wn_A"},
        {"titania", "https://getfile.dokpub.com/yandex/get/https://disk.yandex.com/i/d3NWM1iIrN7sVA"},
        {"tritone", "https://getfile.dokpub.com/yandex/get/https://disk.yandex.com/i/ybGFqoyPlIP3yQ"}
    };
    List<string> add, delete;
    string android_dir;
	public download(List<string> add_get, List<string> delete_get, string android_dir_get)
	{
		InitializeComponent();
        add = add_get;
        delete = delete_get;
        android_dir = android_dir_get;

        #if WINDOWS
        windows();
        #elif ANDROID
        android();
        #endif
    }

    private async void windows()
    {
#if WINDOWS
        string userFolder = System.Environment.GetFolderPath(System.Environment.SpecialFolder.UserProfile);

        status.Text = "Удаляем файлы";
        foreach (string filename in delete)
        {
            task.Text = $"Удаляем: {filename}";
            File.Delete(Path.Combine(userFolder, "PlanetPedia", filename + ".mp4"));
            await Task.Delay(500);
        }

        status.Text = "Скачиваем файлы";
        foreach(string filename in add)
        {
            task.Text = $"Скачиваем: {filename}";
            using (WebClient client = new WebClient())
            {
                client.DownloadProgressChanged += (sender, e) =>
                {
                    progres.Text = $"Загружено: {e.ProgressPercentage}%";
                };

                await client.DownloadFileTaskAsync(new Uri(urls[filename]), Path.Combine(userFolder,"PlanetPedia", filename + ".mp4"));
            }
            await Task.Delay(500);
        }

        Navigation.PopModalAsync();
#endif
    }

    private async void android()
    {
        status.Text = "Удаляем файлы";
        foreach (string filename in delete)
        {
            task.Text = $"Удаляем: {filename}";
            File.Delete(Path.Combine(android_dir, filename + ".mp4"));
            await Task.Delay(500);
        }

        status.Text = "Скачиваем файлы";
        foreach (string filename in add)
        {
            task.Text = $"Скачиваем: {filename}";
            using (WebClient client = new WebClient())
            {
                client.DownloadProgressChanged += (sender, e) =>
                {
                    progres.Text = $"Загружено: {e.ProgressPercentage}%";
                };

                await client.DownloadFileTaskAsync(new Uri(urls[filename]), Path.Combine(android_dir, filename + ".mp4"));
            }
            await Task.Delay(500);
        }

        Navigation.PopModalAsync();
    }
}