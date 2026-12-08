
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Floppybird
{
    public class AkadalyPar
    {
        public Rectangle Felso { get; private set; }
        public Rectangle Also { get; private set; }

        private const double Szelesseg = 60;
        private const double Res = 150;

        //akadály alkotása
        public AkadalyPar(Canvas canvas, double xpozition, double random)
        {
            Felso = new Rectangle
            {
                Width = Szelesseg,
                Fill = Brushes.Green
            };

            Also = new Rectangle
            {
                Width = Szelesseg,
                Fill = Brushes.Green
            };

            canvas.Children.Add(Felso);
            canvas.Children.Add(Also);

            Beallitas(xpozition, random, canvas.ActualHeight);
        }
        //akadály helyzetének beállítása
        public void Beallitas(double xpozition, double random, double palyaMagassag)
        {
            Felso.Height = random;
            Also.Height = palyaMagassag - random - Res;

            Canvas.SetLeft(Felso, xpozition);
            Canvas.SetTop(Felso, 0);

            Canvas.SetLeft(Also, xpozition);
            Canvas.SetTop(Also, random + Res);
        }

        public void Mozgat(double speed)
        {
            double x = Canvas.GetLeft(Felso) - speed;

            Canvas.SetLeft(Felso, x);
            Canvas.SetLeft(Also, x);
        }

        //colision detection

        public double Ballszel => Canvas.GetLeft(Felso);

        public double JobbSzel => Ballszel + Szelesseg;

        public Rect FelsoRect => new Rect(
            Ballszel, Canvas.GetTop(Felso),
            Felso.Width, Felso.Height
        );

        public Rect AlsoRect => new Rect(
            Ballszel, Canvas.GetTop(Also),
            Also.Width, Also.Height
        );
    }
}