using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows;

namespace SymulacjaWilkowIZajec
{
    public class Wilk : Zwierze
    {
        private List<Zajac> cele;
        private List<Zwierze> zwierzetaRef;

        public Wilk(double szerokosc, double wysokosc, object lockObj, List<Zajac> cele, List<Zwierze> wszystkie)
            : base(szerokosc, wysokosc, lockObj, wszystkie)
        {
            this.cele = cele;
            this.zwierzetaRef = wszystkie;
        }

        public override void Start(Func<bool> czyKontynuowac)
        {
            while (czyKontynuowac())
            {
                Zajac cel = null;

                lock (lockObj)
                {
                    if (cele.Count == 0) return;

                    cel = cele.OrderBy(z => (z.X - X) * (z.X - X) + (z.Y - Y) * (z.Y - Y)).FirstOrDefault();

                    if (cel != null)
                    {
                        double dystans = Math.Sqrt((cel.X - X) * (cel.X - X) + (cel.Y - Y) * (cel.Y - Y));

                        if (dystans < 20)
                        {
                            cele.Remove(cel);
                            zwierzetaRef.Remove(cel);
                            continue;
                        }
                        const double szybkoscruchu = 3;

                        double dx = Math.Sign(cel.X - X) * szybkoscruchu;
                        double dy = Math.Sign(cel.Y - Y) * szybkoscruchu;


                        double newX = Math.Max(0, Math.Min(szerokosc - 20, Position.X + dx));
                        double newY = Math.Max(0, Math.Min(wysokosc - 20, Position.Y + dy));
                        Position = new Point(newX, newY);
                    }
                }

                Thread.Sleep(30);
            }
        }
    }
}
