using Microsoft.Win32;
using Projekt___hlavolam;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Projekt___hlavolam
{
    public partial class MainWindow : Window
    {
        private PuzzleBoard board;
        private BitmapImage sourceImage;
        private DispatcherTimer timer;
        private DateTime startTime;
        private int gridSize = 3;

        public MainWindow()
        {
            InitializeComponent();
            GridSlider.ValueChanged += GridSlider_ValueChanged;
            ImageCombo.SelectionChanged += ImageCombo_SelectionChanged;

            LoadEmbeddedImage("1080");
            SetupTimer();
            ResetBoard();
        }

        private void SetupTimer()
        {
            timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            timer.Tick += (s, e) =>
            {
                var elapsed = DateTime.Now - startTime;
                TimerLabel.Text = $"{elapsed.Minutes:D2}:{elapsed.Seconds:D2}";
            };
        }

        private void GridSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            gridSize = (int)GridSlider.Value;
            GridLabel.Text = $"{gridSize} × {gridSize}";
            ResetBoard();
        }

        private void ImageCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var name = ((ComboBoxItem)ImageCombo.SelectedItem).Content.ToString();
            LoadEmbeddedImage(name);
            ResetBoard();
        }

        private void BtnLoad_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp" };
            if (dlg.ShowDialog() == true)
            {
                sourceImage = new BitmapImage(new Uri(dlg.FileName));
                ResetBoard();
            }
        }

        private void LoadEmbeddedImage(string key)
        {
            string path = key.ToLower() switch
            {
                "phpstorm" => "pack://application:,,,/Assets/phpstorm.png",
                "arduino" => "pack://application:,,,/Assets/arduino.png",
                "gtx1080" => "pack://application:,,,/Assets/1080.jpg",
                _ => "pack://application:,,,/Assets/1080.jpg"
            };

            try { sourceImage = new BitmapImage(new Uri(path)); }
            catch { sourceImage = null; }
        }

        private void ResetBoard()
        {
            if (sourceImage == null) return;
            var square = ResizeToSquare(sourceImage, 900);
            board = new PuzzleBoard(square, gridSize);
            board.OnMove += Board_OnMove;
            board.OnSolved += Board_OnSolved;
            MovesLabel.Text = "0";
            TimerLabel.Text = "00:00";
            StatusText.Text = "";
            timer.Stop();
            RenderBoard();
        }

        public static BitmapSource ResizeToSquare(BitmapSource source, int size)
        {
            var group = new DrawingGroup();
            RenderOptions.SetBitmapScalingMode(group, BitmapScalingMode.HighQuality);

            group.Children.Add(new ImageDrawing(source, new Rect(0, 0, size, size)));

            var drawingVisual = new DrawingVisual();
            using (var drawingContext = drawingVisual.RenderOpen())
                drawingContext.DrawDrawing(group);

            var resized = new RenderTargetBitmap(size, size, 96, 96, PixelFormats.Pbgra32);
            resized.Render(drawingVisual);
            return resized;
        }

        private void Board_OnSolved(object sender, EventArgs e)
        {
            timer.Stop();
            StatusText.Text = "Gratulace — vyhráli jste!";
        }

        private void Board_OnMove(object sender, EventArgs e)
        {
            MovesLabel.Text = board.Moves.ToString();
            if (!timer.IsEnabled)
            {
                startTime = DateTime.Now;
                timer.Start();
            }
        }

        private void RenderBoard() //použito ai
        {
            BoardGrid.Children.Clear();
            BoardGrid.Rows = gridSize;
            BoardGrid.Columns = gridSize;

            for (int r = 0; r < gridSize; r++)
                for (int c = 0; c < gridSize; c++)
                {
                    var tile = board.GetTileAt(r, c);
                    var btn = new Button { Padding = new Thickness(0), Background = Brushes.Transparent, BorderThickness = new Thickness(0) };
                    btn.Tag = tile;
                    btn.Click += Tile_Click;

                    if (tile.IsEmpty)
                    {
                        //var rect = new Border { Background = new SolidColorBrush(Color.FromRgb(245, 247, 250)), CornerRadius = new CornerRadius(4) };
                        //btn.Content = rect;
                    }
                    else
                    {
                        var img = new Image { Source = tile.Image, Stretch = Stretch.UniformToFill, Width=120, Height=120};
                        var container = new Grid();
                        container.Children.Add(img);
                        container.RenderTransform = new TranslateTransform();
                        btn.Content = container;
                    }

                    BoardGrid.Children.Add(btn);
                }
        }

        private async void Tile_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            var tile = (Tile)btn.Tag;
            var emptyPos = board.FindEmptyPosition();
            if (!board.IsNeighbor(tile.Row, tile.Col, emptyPos.row, emptyPos.col)) return;

            Button emptyBtn = null;
            foreach (Button b in BoardGrid.Children)
            {
                var t = (Tile)b.Tag;
                if (t.IsEmpty) { emptyBtn = b; break; }
            }
    
            if (board.TryMoveTile(tile))
            {
                RenderBoard();
            }
        }

        private async void BtnShuffle_Click(object sender, RoutedEventArgs e) //použito ai
        {
            BtnShuffle.IsEnabled = false;
            BtnReset.IsEnabled = false;
            StatusText.Text = "Míchám...";
            int moves = AppSettings.Instance.ShuffleMoves;
            int delay = AppSettings.Instance.ShuffleDelayMs;

            await board.ShuffleAsync(moves, delay, (moveCount) =>
            {
                Dispatcher.Invoke(() =>
                {
                    RenderBoard();
                });
            });

            RenderBoard();
            StatusText.Text = "Hotovo.";
            BtnShuffle.IsEnabled = true;
            BtnReset.IsEnabled = true;
            MovesLabel.Text = "0";
            TimerLabel.Text = "00:00";
            timer.Stop();
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e) => ResetBoard();

        private void BtnSettings_Click(object sender, RoutedEventArgs e)
        {
            var win = new SettingWindow { Owner = this };
            if (win.ShowDialog() == true) StatusText.Text = "Nastavení uloženo.";
        }
    }
}
