
using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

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
        // betöltéskor

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            jatek = new Jatek(jateter, img_floppybird, img_eso);

            timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(16)
            };

            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            jatek.Frissites();
            tb_score.Text = $"Score = {jatek.Score}";
            if (jatek.Utkozes())
            { 
                timer.Stop();
                MessageBox.Show("Vesztettél!");
                Application.Current.Shutdown();
            }
        }

        private void Space(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space && timer.IsEnabled)
                jatek.Ugras();
            
        }

        private void cb_eso_Checked(object sender, RoutedEventArgs e)
        {
            if (cb_eso.IsChecked == true)
            {
                img_eso.Visibility = Visibility.Visible;
            }
        }
        private void cb_eso_Unchecked(object sender, RoutedEventArgs e)
        {
            if (cb_eso.IsChecked == false)
            {
                img_eso.Visibility = Visibility.Hidden;
            }
        }

        private void cb_kod_Checked(object sender, RoutedEventArgs e)
        {
            if (cb_kod.IsChecked == true)
            {
                r_kod.Visibility = Visibility.Visible;
            }
        }

        private void cb_kod_Unchecked(object sender, RoutedEventArgs e)
        {
            if (cb_kod.IsChecked == false)
            {
                r_kod.Visibility = Visibility.Hidden;
            }
        }
    }
}