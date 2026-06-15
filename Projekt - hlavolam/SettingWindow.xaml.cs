using Projekt___hlavolam;
using System.Windows;

namespace Projekt___hlavolam
{
    public partial class SettingWindow : Window
    {
        public SettingWindow()
        {
            InitializeComponent();
            LoadValues();
            SldShuffleMoves.ValueChanged += (s, e) => LblShuffleMoves.Text = $"{(int)SldShuffleMoves.Value}";
            SldShuffleDelay.ValueChanged += (s, e) => LblShuffleDelay.Text = $"{(int)SldShuffleDelay.Value} ms";
        }

        private void LoadValues()
        {
            var s = AppSettings.Instance;
            SldShuffleMoves.Value = s.ShuffleMoves;
            SldShuffleDelay.Value = s.ShuffleDelayMs;
            LblShuffleMoves.Text = $"{s.ShuffleMoves}";
            LblShuffleDelay.Text = $"{s.ShuffleDelayMs} ms";
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            var s = AppSettings.Instance;
            s.ShuffleMoves = (int)SldShuffleMoves.Value;
            s.ShuffleDelayMs = (int)SldShuffleDelay.Value;
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}