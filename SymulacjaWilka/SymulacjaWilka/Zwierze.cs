using System;
using System.Collections.Generic;
using System.Windows;

namespace SymulacjaWilkowIZajec
{
    public abstract class Zwierze
    {
        protected double szerokosc, wysokosc;
        protected object lockObj;
        public Point Position;
        protected Random rng = new Random();

        public double X => Position.X;
        public double Y => Position.Y;

        public Zwierze(double szerokosc, double wysokosc, object lockObj, List<Zwierze> inne)
        {
            this.szerokosc = szerokosc;
            this.wysokosc = wysokosc;
            this.lockObj = lockObj;

            Point nowaPozycja;
            bool kolizja;
            do
            {
                nowaPozycja = new Point(rng.Next((int)szerokosc - 20), rng.Next((int)wysokosc - 20));
                kolizja = false;

                lock (lockObj)
                {
                    foreach (var z in inne)
                    {
                        if (Math.Abs(z.X - nowaPozycja.X) < 20 && Math.Abs(z.Y - nowaPozycja.Y) < 20)
                        {
                            kolizja = true;
                            break;
                        }
                    }
                }

            } while (kolizja);

            this.Position = nowaPozycja;
        }

        public abstract void Start(Func<bool> czyKontynuowac);
    }
}
