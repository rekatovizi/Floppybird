
using System.Windows;
using System.Windows.Controls;

namespace Floppybird
{
    public class Madar
    {
        private Image kep;
        private Image eso;

        private double kezdoX;
        private double kezdoY;

        public bool EsoBekapcsolva = false;

        private const double Gravity = 2;
        private const double Jump = -40;

        public Madar(Image kep, Image eso)
        {
            this.kep = kep;
            this.eso = eso;

            kezdoX = Canvas.GetLeft(kep);
            kezdoY = Canvas.GetTop(kep);
        }

        public void Esik()
        {
            if (eso.Visibility == Visibility.Visible)
            {
                double yposition = Canvas.GetTop(kep) + Gravity + 2;
                Canvas.SetTop(kep, yposition);
            }
            else
            {
                double yposition = Canvas.GetTop(kep) + Gravity;
                Canvas.SetTop(kep, yposition);
            }
        }

        public void Ugrik()
        {
            Canvas.SetTop(kep, Canvas.GetTop(kep) + Jump);
        }

        // Madár visszaállítása
        public void Alaphelyzet()
        {
            Canvas.SetLeft(kep, kezdoX);
            Canvas.SetTop(kep, kezdoY);
        }

        // Ütközésvizsgálat
        public Rect Terulet => new Rect(
            Canvas.GetLeft(kep),
            Canvas.GetTop(kep),
            kep.ActualWidth,
            kep.ActualHeight
        );

        public double Alja => Canvas.GetTop(kep) + kep.ActualHeight;
    }
}
