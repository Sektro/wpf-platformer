using _2DPlatformer.Core;
using _2DPlatformer.Rendering;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _2DPlatformer
{
    public partial class MainWindow : Window
    {
        private int width = 320;
        private int height = 180;
        private Renderer renderer;
        private GameController controller;

        public MainWindow()
        {
            InitializeComponent();
            this.Width = width + 200;
            this.Height = height + 200;

            GameCanvas.Width = width;
            GameCanvas.Height = height;
            GameCanvas.Background = Brushes.LightBlue;
            GameCanvas.ClipToBounds = true;
            GameCanvas.SnapsToDevicePixels = true;

            InitializeGame();

            var rect = new Rectangle
            {
                Width = 16,
                Height = 24,
                Fill = Brushes.Red
            };

            Canvas.SetLeft(rect, 100);
            Canvas.SetTop(rect, 50);
            GameCanvas.Children.Add(rect);

        }

        private void InitializeGame()
        {
            renderer = new Renderer(GameCanvas);
            controller = new GameController(renderer);
        }
    }
}