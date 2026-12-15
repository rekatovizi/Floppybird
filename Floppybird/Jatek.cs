
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.IO;

namespace Floppybird
{
    public class Jatek
    {
        private Canvas palya;
        private Madar madar;
        private Random r = new Random();

        private Eso eso;
        private Image esoKep;

        private List<AkadalyPar> akadalyok = new List<AkadalyPar>();

        private double Speed = 5;
        private const double Res = 150;

        private int score = 0;

        // Rekord mentése és betöltése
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
            this.esoKep = esoKep;

            madar = new Madar(madarKep, esoKep);

            eso = new Eso(palya, esoKep);
            eso.Lathatosag(false);

            for (int i = 0; i < 5; i++)
            {
                UjAkadaly();
            }
        }

        // Akadály létrehozása
        private void UjAkadaly()
        {
            double min = palya.ActualHeight * 0.2;
            double max = palya.ActualHeight - Res - min;

            double random = r.Next((int)min, (int)max);

            double xposition = palya.ActualWidth + akadalyok.Count * Tavolsag;

            AkadalyPar uj = new AkadalyPar(palya, xposition, random);

            akadalyok.Add(uj);
        }

        // Játék frissítése
        public void Frissites()
        {
            madar.Esik();
            AkadalyMozgas();
            eso.Mozgat();
        }

        // Akadályok mozgatása
        private void AkadalyMozgas()
        {
            foreach (AkadalyPar akadaly in akadalyok)
            {
                akadaly.Mozgat(Speed);

                if (akadaly.JobbSzel < 0)
                {
                    double maxX = 0;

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

                    akadaly.Beallitas(
                        maxX + Tavolsag,
                        random,
                        palya.ActualHeight
                    );

                    score++;

                    if (score % 5 == 0)
                    {
                        if (Speed < 12)
                        {
                            Speed++;
                        }

                        switch (r.Next(0, 3))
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
                        }
                    }
                }
            }
        }

        // Ugrás
        public void Ugras()
        {
            madar.Ugrik();
        }

        // Ütközésvizsgálat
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

        // Eső beállítása
        MainWindow main = Application.Current.MainWindow as MainWindow;

        public void EsoBeallitas(bool lathato)
        {
            if (lathato)
            {
                main?.EsoCheckboxAllitas(true);
                eso.Lathatosag(true);
            }
            else
            {
                main?.EsoCheckboxAllitas(false);
                eso.Lathatosag(false);
            }
        }

        // Köd beállítása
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

        // Új játék indítása
        public void Ujrainditas()
        {
            foreach (AkadalyPar akadaly in akadalyok)
            {
                palya.Children.Remove(akadaly.Felso);
                palya.Children.Remove(akadaly.Also);
            }

            akadalyok.Clear();

            eso.Torles();

            eso = new Eso(palya, esoKep);
            eso.Lathatosag(false);

            madar.Alaphelyzet();

            score = 0;
            Speed = 5;

            EsoBeallitas(false);
            KodBeallitas(false);

            for (int i = 0; i < 5; i++)
            {
                UjAkadaly();
            }
        }
    }
}
