
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace Floppybird
{
    public class Eso
    {
        private Canvas palya;
        private List<Image> esocseppek = new List<Image>();
        private Random r = new Random();

        private const double Speed = 5;
        private const int Darab = 30;

        //eső cseppek létrehozása
        public Eso(Canvas palya, Image eso)
        {
            this.palya = palya;

            for (int i = 0; i < Darab; i++)
            {
                Image csepp = new Image
                {
                    Source = eso.Source,
                    Width = 15,
                    Height = 25,
                    Visibility = Visibility.Visible
                };

                Canvas.SetLeft(csepp, r.Next(0, (int)palya.ActualWidth));
                Canvas.SetTop(csepp, r.Next(0, (int)palya.ActualHeight));

                palya.Children.Add(csepp);
                Canvas.SetZIndex(csepp, 5);

                esocseppek.Add(csepp);
            }
        }

        public void Mozgat()
        {
            foreach (Image csepp in esocseppek)
            {
                double y = Canvas.GetTop(csepp) + Speed;

                if (y > palya.ActualHeight)
                {
                    y = -25;

                    Canvas.SetLeft(csepp,
                        r.Next(0, (int)palya.ActualWidth));
                }

                Canvas.SetTop(csepp, y);
            }
        }

        public void Lathatosag(bool lathato)
        {
            foreach (Image csepp in esocseppek)
            {
                if (lathato)
                {
                    csepp.Visibility = Visibility.Visible;
                }
                else
                {
                    csepp.Visibility = Visibility.Hidden;
                }
            }
        }

        // Régi esőcseppek törlése
        public void Torles()
        {
            foreach (Image csepp in esocseppek)
            {
                palya.Children.Remove(csepp);
            }

            esocseppek.Clear();
        }
    }
}
