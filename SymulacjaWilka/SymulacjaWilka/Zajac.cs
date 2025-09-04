using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows;

namespace SymulacjaWilkowIZajec
{
    public class Zajac : Zwierze
    {
        private SemaphoreSlim semafor;
        private double dx;
        private double dy;

        public Zajac(double szerokosc, double wysokosc, object lockObj, SemaphoreSlim semafor, List<Zwierze> wszystkie)
            : base(szerokosc, wysokosc, lockObj, wszystkie)
        {
            this.semafor = semafor;

            dx = rng.Next(2, 6) * (rng.Next(0, 2) == 0 ? -1 : 1);
            dy = rng.Next(2, 6) * (rng.Next(0, 2) == 0 ? -1 : 1);
        }

        public override void Start(Func<bool> czyKontynuowac)
        {
            while (czyKontynuowac())
            {
                semafor.Wait();

                double newX = Position.X + dx;
                double newY = Position.Y + dy;

                if (newX < 0 || newX > szerokosc - 30)
                {
                    dx = -dx;
                    newX = Position.X + dx;
                }

                if (newY < 0 || newY > wysokosc - 30)
                {
                    dy = -dy;
                    newY = Position.Y + dy;
                }

                lock (lockObj)
                {
                    Position = new Point(newX, newY);
                }

                semafor.Release();
                Thread.Sleep(30);
            }
        }
    }
}
