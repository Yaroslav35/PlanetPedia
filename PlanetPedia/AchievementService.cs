using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetPedia
{
    public class AchievementService : IDisposable
    {
        private readonly System.Timers.Timer _timer;
        private bool _isDisposed;

        public AchievementService()
        {
            /* Preferences.Set("got_sun", false);
            Preferences.Set("got_mercury", false);
            Preferences.Set("got_venus", false);
            Preferences.Set("got_earth", false);
            Preferences.Set("got_mars", false);
            Preferences.Set("got_jupiter", false);
            Preferences.Set("got_saturn", false);
            Preferences.Set("got_uranus", false);
            Preferences.Set("got_neptune", false);
            Preferences.Set("got_level10", false);
            Preferences.Set("got_level50", false);
            Preferences.Set("got_level100", false);
            Preferences.Set("got_deep", false);
            Preferences.Set("got_tres", false);
            Preferences.Set("got_support", false);
            Preferences.Set("got_scientist", false);
            Preferences.Set("got_explorer", false); */
            _timer = new System.Timers.Timer(1000);
            _timer.Elapsed += OnTimerElapsed;
            _timer.AutoReset = true;
            _timer.Start();
        }

        private async void OnTimerElapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                //тут вся работа с обработкой и перекидкой
                var currentPage = GetCurrentPage();
                //await currentPage.Navigation.PushModalAsync(new space());
                string tests = Preferences.Get("tests", "");
                List<string> unique = new List<string>();
                foreach (string test in tests.Split(';'))
                {
                    if (!unique.Contains(test)) unique.Add(test);
                }
                unique.RemoveAt(0);

                List<string> objtest = new List<string>()
                {
                    "Пульсар","Чёрная дыра","Комета","Облако Оорта","Млечный путь",
                    "Великий Аттрактор","Воид","Туманность","Ланиакея","Космическая паутина"
                };
                List<string> exos = new List<string>()
                {
                    "Kepler-22 b","Corot-7b","Tres-2b","Проксима Центавра b",
                    "HD 189733 A b","j1407 (Суперсатурн)","Gj 1214b"
                };

                int expe = 0, lvl = 0;
                expe = Preferences.Get("exp", 0);
                while (expe >= 100 * lvl && lvl <= 100)
                {
                    expe -= 100 * lvl;
                    lvl++;
                }
                if (lvl == 101) lvl = 100;

                if (Preferences.Get("allow_achievement", false))
                {
                    if(unique.Contains("Солнце") && unique.Contains("Солнце контрольный") && !Preferences.Get("got_sun", false))
                    {
                        Preferences.Set("got_sun", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("sun"));
                    }
                    else if (unique.Contains("Меркурий") && unique.Contains("Меркурий контрольный") && !Preferences.Get("got_mercury", false))
                    {
                        Preferences.Set("got_mercury", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("mercury"));
                    }
                    else if (unique.Contains("Венера") && unique.Contains("Венера контрольный") && !Preferences.Get("got_venus", false))
                    {
                        Preferences.Set("got_venus", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("venus"));
                    }
                    else if (unique.Contains("Земля") && unique.Contains("Земля контрольный") && !Preferences.Get("got_earth", false))
                    {
                        Preferences.Set("got_earth", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("earth"));
                    }
                    else if (unique.Contains("Марс") && unique.Contains("Марс контрольный") && !Preferences.Get("got_mars", false))
                    {
                        Preferences.Set("got_mars", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("mars"));
                    }
                    else if (unique.Contains("Юпитер") && unique.Contains("Юпитер контрольный") && !Preferences.Get("got_jupiter", false))
                    {
                        Preferences.Set("got_jupiter", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("jupiter"));
                    }
                    else if (unique.Contains("Сатурн") && unique.Contains("Сатурн контрольный") && !Preferences.Get("got_saturn", false))
                    {
                        Preferences.Set("got_saturn", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("saturn"));
                    }
                    else if (unique.Contains("Уран") && unique.Contains("Уран контрольный") && !Preferences.Get("got_uranus", false))
                    {
                        Preferences.Set("got_uranus", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("uranus"));
                    }
                    else if (unique.Contains("Нептун") && unique.Contains("Нептун контрольный") && !Preferences.Get("got_neptune", false))
                    {
                        Preferences.Set("got_neptune", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("neptune"));
                    }
                    else if (unique.Contains("Плутон") && !Preferences.Get("got_pluto", false))
                    {
                        Preferences.Set("got_pluto", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("pluto"));
                    }
                    else if (lvl >= 10 && !Preferences.Get("got_level10", false))
                    {
                        Preferences.Set("got_level10", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("level10"));
                    }
                    else if (lvl >= 50 && !Preferences.Get("got_level50", false))
                    {
                        Preferences.Set("got_level50", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("level50"));
                    }
                    else if (lvl >= 100 && !Preferences.Get("got_level100", false))
                    {
                        Preferences.Set("got_level100", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("level100"));
                    }
                    else if (Preferences.Get("deep", false) && !Preferences.Get("got_deep", false))
                    {
                        Preferences.Set("got_deep", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("deep"));
                    }
                    else if (Preferences.Get("tres", false) && !Preferences.Get("got_tres", false))
                    {
                        Preferences.Set("got_tres", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("tres"));
                    }
                    else if (Preferences.Get("support", false) && !Preferences.Get("got_support", false))
                    {
                        Preferences.Set("got_support", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("support"));
                    }
                    else if (unique.Except(objtest).Any() && !Preferences.Get("got_scientist", false))
                    {
                        Preferences.Set("got_scientist", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("scientist"));
                    }
                    else if (unique.Except(exos).Any() && !Preferences.Get("got_explorer", false))
                    {
                        Preferences.Set("got_explorer", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("explorer"));
                    }
                }
            });
        }
        public void Dispose()
        {
            if (!_isDisposed)
            {
                _timer?.Dispose();
                _isDisposed = true;
            }
        }

        private Page GetCurrentPage()
        {
            if (Application.Current?.MainPage == null)
                return null;

            var currentPage = Application.Current.MainPage;

            if (currentPage is NavigationPage navPage)
                return navPage.CurrentPage;

            if (currentPage is Shell shell)
                return shell.CurrentPage;

            if (currentPage is TabbedPage tabbedPage)
                return tabbedPage.CurrentPage;

            if (currentPage is FlyoutPage flyoutPage)
                return flyoutPage.Detail;

            return currentPage;
        }
    }
}
