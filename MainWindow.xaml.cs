using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace TrafficLight
{
    public partial class MainWindow : Window
    {
        public SolidColorBrush myYellow = new SolidColorBrush(System.Windows.Media.Color.FromArgb(255, 255, 235, 0));

        public int count = 0;
        
        public MainWindow()
        {
            InitializeComponent();
            
        }

        async private void PowerReady(object sender, MouseButtonEventArgs e)
        {
            CountReset();
            count++;

            while (count == 1)
            {
                yellowLight.Fill = myYellow;
                await Task.Delay(900);
                yellowLight.Fill = Brushes.DarkGray;
                await Task.Delay(600);        
            }
        }

        private void PowerOff(object sender, MouseButtonEventArgs e)
        {
            redLight.Fill = Brushes.DarkGray;
            yellowLight.Fill = Brushes.DarkGray;
            greenLight.Fill = Brushes.DarkGray;
            count = 0;
        }

        async private void PowerOn(object sender, MouseButtonEventArgs e)
        {
            CountReset();
            count++;

            while (count == 1)
            {
                redLight.Fill = Brushes.Red;
                await Task.Delay(3000);
                yellowLight.Fill = myYellow;
                await Task.Delay(1000);
                redLight.Fill = Brushes.DarkGray;
                yellowLight.Fill = Brushes.DarkGray;
                greenLight.Fill = Brushes.Green;
                await Task.Delay(3000);
                greenLight.Fill = Brushes.DarkGray;
                await Task.Delay(600);
                greenLight.Fill = Brushes.Green;
                await Task.Delay(900);
                greenLight.Fill = Brushes.DarkGray;
                await Task.Delay(600);
                greenLight.Fill = Brushes.Green;
                await Task.Delay(900);
                greenLight.Fill = Brushes.DarkGray;
                await Task.Delay(600);
                greenLight.Fill = Brushes.Green;
                await Task.Delay(900);
                greenLight.Fill = Brushes.DarkGray;
                yellowLight.Fill = myYellow;
                await Task.Delay(1000);
                yellowLight.Fill = Brushes.DarkGray;
            }
        }

        private void CountReset()
        {
            if (count > 1)
            {
                count = 0;
            }
        }
    }
}