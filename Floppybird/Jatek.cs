
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Serialization;
using System.IO;
namespace Floppybird
{
    public class Jatek
    {
        private Canvas palya;
        private Madar madar;
        private Random r = new Random();

        private Eso eso;
        private List<AkadalyPar> akadalyok = new List<AkadalyPar>();

        private double Speed = 5;
        private const double Res = 150;

        private int score = 0;

        internal int HighScore
        {
            get
            {
                if (File.Exists("mentes.txt"))
                {
                    string content = File.ReadAllText("mentes.txt");
                    if (int.TryParse(content, out int highScore))
                    {
                        return highScore;
                    }
                }
                return 0;
            }
            set
            {
                File.WriteAllText("mentes.txt", value.ToString());
            }
        }



        private double Tavolsag => palya.ActualWidth * 0.35;

        public int Score => score;

        public Jatek(Canvas palya, Image madarKep, Image esoKep)
        {
            this.palya = palya;
            madar = new Madar(madarKep, esoKep);

            eso = new Eso(palya, esoKep);
            eso.Lathatosag(false);

            for (int i = 0; i < 5; i++)
            {
                UjAkadaly();
            }
        }
        //akadály létrehozása
        private void UjAkadaly()
        {
            double min = palya.ActualHeight * 0.2;
            double max = palya.ActualHeight - Res - min;

            double random = r.Next((int)min, (int)max);

            double xposition = palya.ActualWidth + akadalyok.Count * Tavolsag;

            AkadalyPar uj = new AkadalyPar(palya, xposition, random);

            akadalyok.Add(uj);
        }

        public void Frissites()
        {
            madar.Esik();
            AkadalyMozgas();
            eso.Mozgat();
        }

        private void AkadalyMozgas()
        {
            foreach (AkadalyPar akadaly in akadalyok)
            {
                akadaly.Mozgat(Speed);

                if (akadaly.JobbSzel < 0)
                {
                    double maxX = 0;
                    // Find the rightmost obstacle
                    foreach (AkadalyPar masik in akadalyok)
                    {
                        if (masik.Ballszel > maxX)
                        {
                            maxX = masik.Ballszel;
                        }

                    }
                    double min = palya.ActualHeight * 0.2;
                    double max = palya.ActualHeight - Res - min;

                    double random = r.Next((int)min, (int)max);
                    // Reposition the obstacle to the right of the rightmost obstacle
                    akadaly.Beallitas(
                        maxX + Tavolsag,
                        random,
                        palya.ActualHeight
                    );

                    score++;
                    if (score % 5 == 0)
                    {
                        Random rnd = new Random();
                        if (Speed < 12) 
                        {
                            Speed ++;
                        }
                        switch(rnd.Next(0, 3))
                        {
                            case 0:
                                EsoBeallitas(true);
                                KodBeallitas(false);
                                break;
                            case 1:
                                EsoBeallitas(false);
                                KodBeallitas(true);
                                break;
                            case 2:
                                EsoBeallitas(true);
                                KodBeallitas(true);
                                break;
                            case 3:
                                EsoBeallitas(false);
                                KodBeallitas(false); 
                                break;


                        }
                    }
                   
                }
            }
        }

        public void Ugras()
        {
            madar.Ugrik();
        }

        public bool Utkozes()
        {
            if (madar.Terulet.Top < 0 || 
                madar.Alja > palya.ActualHeight)
            {
                return true;
            }

            foreach (AkadalyPar akadaly in akadalyok)
            {
                if (madar.Terulet.IntersectsWith(akadaly.FelsoRect) ||
                    madar.Terulet.IntersectsWith(akadaly.AlsoRect))
                {
                    return true;
                }
            }

            return false;
        }

        MainWindow main = Application.Current.MainWindow as MainWindow;
        public void EsoBeallitas(bool lathato)
        {
            if (lathato)
            {
                main.EsoCheckboxAllitas(true);
                eso.Lathatosag(true);
            }
            else
            {
                main.EsoCheckboxAllitas(false);
                eso.Lathatosag(false);
            }

        }

        public void KodBeallitas(bool lathato)
        {
            if (lathato)
            {
                main?.KodCheckboxAllitas(true);
            }
            else
            {
                main?.KodCheckboxAllitas(false); 
            }
        }

    }
}