using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace SymulacjaWilkowIZajec
{
    public partial class MainWindow : Window
    {
        private List<Zajac> zajace = new List<Zajac>();
        private Wilk wilk;
        private List<Zwierze> zwierzeta = new List<Zwierze>();
        private readonly object lockObj = new object();
        private volatile bool koniecSymulacji = false;
        private SemaphoreSlim semaforZajec = new SemaphoreSlim(3);

        public bool CzySymulacjaAktywna() => !koniecSymulacji;

        public MainWindow()
        {
            InitializeComponent();
            CompositionTarget.Rendering += OnRendering;
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            if (zwierzeta.Count > 0) return;

            Dispatcher.BeginInvoke(new Action(() =>
            {
                double szer = MainCanvas.ActualWidth;
                double wys = MainCanvas.ActualHeight;

                if (szer == 0 || wys == 0)
                {
                    MessageBox.Show("Canvas niegotowy. Spróbuj ponownie.");
                    return;
                }

                for (int i = 0; i < 5; i++)
                {
                    Zajac zajac = new Zajac(szer, wys, lockObj, semaforZajec, zwierzeta);
                    zajace.Add(zajac);
                    zwierzeta.Add(zajac);

                    ThreadPool.QueueUserWorkItem(_ => zajac.Start(CzySymulacjaAktywna));
                }

                wilk = new Wilk(szer, wys, lockObj, zajace, zwierzeta);
                zwierzeta.Add(wilk);

                ThreadPool.QueueUserWorkItem(_ => wilk.Start(CzySymulacjaAktywna));

            }), DispatcherPriority.Loaded);
        }

        private void OnRendering(object sender, EventArgs e)
        {
            Rysuj();
        }

        private void Rysuj()
        {
            MainCanvas.Children.RemoveRange(1, MainCanvas.Children.Count - 1);
            lock (lockObj)
            {
                foreach (var z in zwierzeta)
                {
                    string nazwaObrazu = z is Zajac ? "zajac" : "wilk";

                    Ellipse e = new Ellipse
                    {
                        Width = 30,
                        Height = 30,
                        Fill = new ImageBrush
                        {
                            ImageSource = new BitmapImage(
                                new Uri($"pack://application:,,,/Images/{nazwaObrazu}.jpg", UriKind.Absolute)),
                            Stretch = Stretch.UniformToFill
                        }
                    };

                    Canvas.SetLeft(e, z.X);
                    Canvas.SetTop(e, z.Y);
                    MainCanvas.Children.Add(e);
                }
            }
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            koniecSymulacji = true;
            base.OnClosing(e);
        }
    }
}
