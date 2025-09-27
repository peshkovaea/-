using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace убегающая_кнопка
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Random random = new Random();
        private double safeDistance = 50;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void EscapingButton_MouseEnter(object sender, MouseEventArgs e)
        {
            //текущее положение кнопки
            double currentLeft = Canvas.GetLeft(EscapingButton);
            double currentTop = Canvas.GetTop(EscapingButton);

            //положение курсора 
            Point cursorPosition = Mouse.GetPosition(MainCanvas);

            //новое положение кнопки
            Point newPosition = CalculateNewPosition(currentLeft, currentTop, cursorPosition);

            //начальное положение и конечное 
            SetAnimationValues(currentLeft, currentTop, newPosition.X, newPosition.Y);

            StartEscapeAnimation();
        }

        private Point CalculateNewPosition(double currentLeft, double currentTop, Point cursorPosition)
        {
            double newLeft, newTop;
            int attempts = 0;
            const int maxAttempts = 10;

            do
            {
                double angle = random.NextDouble() * 2 * Math.PI;
                double distance = safeDistance + random.NextDouble() * 50;

                newLeft = currentLeft + Math.Cos(angle) * distance;
                newTop = currentTop + Math.Sin(angle) * distance;

                //границы Canvas
                newLeft = Math.Max(0, Math.Min(MainCanvas.ActualWidth - EscapingButton.ActualWidth, newLeft));
                newTop = Math.Max(0, Math.Min(MainCanvas.ActualHeight - EscapingButton.ActualHeight, newTop));

                attempts++;

                double distanceToCursor = Math.Sqrt(
                    Math.Pow(newLeft + EscapingButton.ActualWidth / 2 - cursorPosition.X, 2) +
                    Math.Pow(newTop + EscapingButton.ActualHeight / 2 - cursorPosition.Y, 2));

                if (distanceToCursor >= safeDistance || attempts >= maxAttempts)
                    break;

            } while (true);

            return new Point(newLeft, newTop);
        }

        private void SetAnimationValues(double fromLeft, double fromTop, double toLeft, double toTop)
        {
            var storyboard = (Storyboard)this.Resources["EscapeAnimation"];

            var leftAnimation = (DoubleAnimation)storyboard.Children[0];
            var topAnimation = (DoubleAnimation)storyboard.Children[1];

            leftAnimation.From = fromLeft;
            leftAnimation.To = toLeft;

            topAnimation.From = fromTop;
            topAnimation.To = toTop;
        }

        private void StartEscapeAnimation()
        {
            var storyboard = (Storyboard)this.Resources["EscapeAnimation"];
            storyboard.Begin(EscapingButton);
        }
    }
}
