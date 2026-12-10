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
            //Preferences.Set("gotspace", false);

            /*Preferences.Set("got_sun", false);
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
            Preferences.Set("got_explorer", false);
            Preferences.Set("got_solar", false);
            Preferences.Set("got_solar", false);
            Preferences.Set("got_asteroids", false);
            Preferences.Set("got_sunpower", false);*/

            //Preferences.Set("solar", false);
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
                    "HD 189733 A b","J1407 b (Суперсатурн)","GJ 1214b"
                };

                int expe = 0, lvl = 0;
                expe = Preferences.Get("exp", 0);
                while (expe >= 100 * lvl && lvl <= 100)
                {
                    expe -= 100 * lvl;
                    lvl++;
                }
                if (lvl == 101) lvl = 100;

                //Уведомления
                if (Preferences.Get("allow_achievement", false) && Preferences.Get("allow_splash", true))
                {
                    if (!Preferences.Get("gotspace", false) && unique.Count > 4)
                    {
                        Preferences.Set("allow_achievement", false);
                        Preferences.Set("gotspace", true);

                        Grid main = (currentPage as ContentPage).Content as Grid;

                        Border bor = new Border()
                        {
                            Margin = new Thickness(20),
                            VerticalOptions = LayoutOptions.Start,
                            Stroke = Colors.White,
                            Background = Color.FromRgba(80, 80, 80, 205),
                            Opacity = 0,
                            ZIndex = 999
                        };
                        main.Children.Add(bor);
                        HorizontalStackLayout hor = new HorizontalStackLayout();
                        bor.Content = hor;
                        Image img = new Image()
                        {
                            Source = "space.png",
                            HeightRequest = 80,
                            Margin = new Thickness(10)
                        };
                        hor.Children.Add(img);
                        VerticalStackLayout vert = new VerticalStackLayout();
                        vert.VerticalOptions = LayoutOptions.Center;
                        hor.Children.Add(vert);
                        Label title = new Label()
                        {
                            Text = "Открыто пространство!",
                            FontAttributes = FontAttributes.Bold,
                            FontSize = 22,
                            TextColor = Colors.White
                        };
                        if (main.Width <= 400) title.FontSize = 18;
                        vert.Children.Add(title);
                        Label subtitle = new Label()
                        {
                            Text = "Вперёд!",
                            FontAttributes = FontAttributes.Bold,
                            FontSize = 18,
                            TextColor = Colors.White,
                            Margin = new Thickness(0, 7, 0, 0)
                        };
                        vert.Children.Add(subtitle);

                        //bor.Opacity = 1;
                        AlertAnim(bor);
                    }
                    else if (!Preferences.Get("dates","").Contains(DateTime.Now.ToString("dd.MM.yyyy")) && !Preferences.Get("messagedates","").Contains(DateTime.Now.ToString("dd.MM.yyyy")) && unique.Count > 4)
                    {
                        Preferences.Set("allow_achievement", false);
                        string mes = Preferences.Get("messagedates", "") + DateTime.Now.ToString("dd.MM.yyyy");
                        Preferences.Set("messagedates", mes);

                        Grid main = (currentPage as ContentPage).Content as Grid;

                        Border bor = new Border()
                        {
                            Margin = new Thickness(20),
                            VerticalOptions = LayoutOptions.Start,
                            Stroke = Colors.White,
                            Background = Color.FromRgba(80, 80, 80, 205),
                            Opacity = 0,
                            ZIndex = 999
                        };
                        main.Children.Add(bor);
                        HorizontalStackLayout hor = new HorizontalStackLayout();
                        bor.Content = hor;
                        Image img = new Image()
                        {
                            Source = "chest.png",
                            HeightRequest = 80,
                            Margin = new Thickness(10)
                        };
                        hor.Children.Add(img);
                        VerticalStackLayout vert = new VerticalStackLayout();
                        vert.VerticalOptions = LayoutOptions.Center;
                        hor.Children.Add(vert);
                        Label title = new Label()
                        {
                            Text = "Ежедневный бонус!",
                            FontAttributes = FontAttributes.Bold,
                            FontSize = 22,
                            TextColor = Colors.White
                        };
                        if (main.Width <= 400) title.FontSize = 18;
                        vert.Children.Add(title);
                        Label subtitle = new Label()
                        {
                            Text = "Успей забрать!",
                            FontAttributes = FontAttributes.Bold,
                            FontSize = 18,
                            TextColor = Colors.White,
                            Margin = new Thickness(0, 7, 0, 0)
                        };
                        vert.Children.Add(subtitle);

                        AlertAnim(bor);
                    }

                    foreach (int str in new int[9] { 10, 20, 30, 40, 50, 60, 70, 80, 90 })
                    {
                        if (lvl >= str)
                        {
                            if (!Preferences.Get($"gotlevel{str}", false))
                            {
                                Preferences.Set("allow_achievement", false);
                                Dictionary<string, string> dct = new Dictionary<string, string>()
                            {
                                    {"10","asterlvl2.png"},
                                    {"20","asterlvl3.png"},
                                    {"30","asterlvl4.png"},
                                    {"40","asterlvl5.png"},
                                    {"50","asterlvl6.png"},
                                    {"60","asterlvl7.png"},
                                    {"70","asterlvl8.png"},
                                    {"80","asterlvl9.png"},
                                    {"90","asterlvl10.png"}
                            };
                                Preferences.Set($"gotlevel{str}", true);
                                LevelAlert(str.ToString(), dct[str.ToString()]);
                            }
                        }
                    }
                }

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
                    else if (lvl >= 20 && !Preferences.Get("got_level20", false))
                    {
                        Preferences.Set("got_level20", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("level20"));
                    }
                    else if (lvl >= 30 && !Preferences.Get("got_level30", false))
                    {
                        Preferences.Set("got_level30", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("level30"));
                    }
                    else if (lvl >= 40 && !Preferences.Get("got_level40", false))
                    {
                        Preferences.Set("got_level40", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("level40"));
                    }
                    else if (lvl >= 50 && !Preferences.Get("got_level50", false))
                    {
                        Preferences.Set("got_level50", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("level50"));
                    }
                    else if (lvl >= 60 && !Preferences.Get("got_level60", false))
                    {
                        Preferences.Set("got_level60", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("level60"));
                    }
                    else if (lvl >= 70 && !Preferences.Get("got_level70", false))
                    {
                        Preferences.Set("got_level70", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("level70"));
                    }
                    else if (lvl >= 80 && !Preferences.Get("got_level80", false))
                    {
                        Preferences.Set("got_level80", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("level80"));
                    }
                    else if (lvl >= 90 && !Preferences.Get("got_level90", false))
                    {
                        Preferences.Set("got_level90", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("level90"));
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
                    else if (objtest.All(unique.Contains) && !Preferences.Get("got_scientist", false))
                    {
                        Preferences.Set("got_scientist", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("scientist"));
                    }
                    else if (exos.All(unique.Contains) && !Preferences.Get("got_explorer", false))
                    {
                        Preferences.Set("got_explorer", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("explorer"));
                    }
                    else if (Preferences.Get("sunpower", false) && !Preferences.Get("got_sunpower", false))
                    {
                        Preferences.Set("got_sunpower", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("sunpower"));
                    }
                    else if (Preferences.Get("asteroids", 0) >= 100 && !Preferences.Get("got_asteroids", false))
                    {
                        Preferences.Set("got_asteroids", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("asteroids"));
                    }
                    else if (Preferences.Get("solar", false) && !Preferences.Get("got_solar", false))
                    {
                        Preferences.Set("got_solar", true);
                        Preferences.Set("allow_achievement", false);
                        await currentPage.Navigation.PushModalAsync(new AchieveAnim("solar"));
                    }
                }
            });
        }

        private async void AlertAnim(VisualElement el)
        {
            float tr = 0;
            while(tr <= 1)
            {
                el.Opacity = tr;
                tr += 0.05f;
                await Task.Delay(20);
            }

            await Task.Delay(2000);

            while(tr >= 0)
            {
                el.Opacity = tr;
                tr -= 0.05f;
                await Task.Delay(20);
            }
            el.Opacity = 0;
            Preferences.Set("allow_achievement", true);
        }
        private void LevelAlert(string level, string src)
        {
            Random rand = new Random();
            List<string> subtitles = new List<string>() 
            { 
                "Отлично!", "Так держать!", "Успех!", "Замечательно!", "Чудесно!"
            };

            var currentPage = GetCurrentPage();
            Grid main = (currentPage as ContentPage).Content as Grid;

            Border bor = new Border()
            {
                Margin = new Thickness(20),
                VerticalOptions = LayoutOptions.Start,
                Stroke = Colors.White,
                Background = Color.FromRgba(80, 80, 80, 205),
                Opacity = 0,
                ZIndex = 999
            };
            main.Children.Add(bor);
            HorizontalStackLayout hor = new HorizontalStackLayout();
            bor.Content = hor;
            Image img = new Image()
            {
                Source = src,
                HeightRequest = 80,
                Margin = new Thickness(10)
            };
            hor.Children.Add(img);
            VerticalStackLayout vert = new VerticalStackLayout();
            vert.VerticalOptions = LayoutOptions.Center;
            hor.Children.Add(vert);
            Label title = new Label()
            {
                Text = $"Уровень {level}",
                FontAttributes = FontAttributes.Bold,
                FontSize = 22,
                TextColor = Colors.White
            };
            vert.Children.Add(title);
            Label subtitle = new Label()
            {
                Text = subtitles[rand.Next(0,subtitles.Count)],
                FontAttributes = FontAttributes.Bold,
                FontSize = 18,
                TextColor = Colors.White,
                Margin = new Thickness(0, 7, 0, 0)
            };
            vert.Children.Add(subtitle);

            AlertAnim(bor);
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
