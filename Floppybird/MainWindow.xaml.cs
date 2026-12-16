
using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using System.IO;

namespace Floppybird
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private Jatek jatek;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        // Betöltéskor
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            jatek = new Jatek(jateter, img_floppybird, img_eso);

            timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(16)
            };
            tb_mhscore.Text = $"High score = {jatek.HighScore}";
            timer.Tick += Timer_Tick;
        }

        // Start gomb
        private void Start_Click(object sender, RoutedEventArgs e)
        {
            startMenu.Visibility = Visibility.Collapsed;

            jatek.Ujrainditas();

            tb_score.Text = "Score = 0";

            timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            jatek.Frissites();

            tb_score.Text = $"Score = {jatek.Score}";

            if (jatek.Utkozes())
            {
                timer.Stop();

                if (jatek.Score > jatek.HighScore)
                {
                    jatek.HighScore = jatek.Score;           
                }
                tb_mhscore.Text = $"High score = {jatek.HighScore}";
                tb_mscore.Text = $"Score = {jatek.Score}";

                startMenu.Visibility = Visibility.Visible;
            }
        }

        private void Space(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space && timer.IsEnabled)
                jatek.Ugras();
        }

        private void cb_eso_Checked(object sender, RoutedEventArgs e)
        {
            jatek.EsoBeallitas(true);
        }

        private void cb_eso_Unchecked(object sender, RoutedEventArgs e)
        {
            jatek.EsoBeallitas(false);
        }

        public void EsoCheckboxAllitas(bool ertek)
        {
            if (ertek)
            {
                cb_eso.IsChecked = true;
                img_eso.Visibility = Visibility.Visible;
            }
            else
            {
                cb_eso.IsChecked = false;
                img_eso.Visibility = Visibility.Hidden;
            }
        }

        private void cb_kod_Checked(object sender, RoutedEventArgs e)
        {
            KodCheckboxAllitas(true);
        }

        private void cb_kod_Unchecked(object sender, RoutedEventArgs e)
        {
            KodCheckboxAllitas(false);
        }

        public void KodCheckboxAllitas(bool ertek)
        {
            if (ertek)
            {
                cb_kod.IsChecked = true;
                r_kod.Visibility = Visibility.Visible;
            }
            else
            {
                cb_kod.IsChecked = false;
                r_kod.Visibility = Visibility.Hidden;
            }
        }
    }
}
