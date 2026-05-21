using System;
using System.IO;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;


namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Game fields
        private DispatcherTimer timer;
        private Random random = new Random();
        private int timeLeft = 10;
        private byte requestedValue = 0x00;
        private bool gameRunning = false;
        // Sound players
        private SoundPlayer winPlayer;
        private SoundPlayer tickPlayer;
        private SoundPlayer losePlayer;
        // Display mode: true = hex, false = decimal
        private bool displayHex = true;

        public MainWindow()
        {
            InitializeComponent();
            // Timer setup
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;

            // Initialize UI
            StateLabel.Text = "Ready for new Game";
            TimeLabel.Text = timeLeft.ToString();
            TargetLabel.Text = string.Empty;

            // Subscribe to binary input changes
            BinaryInput.ValueChanged += BinaryInput_ValueChanged;

            // Load sound players (safe)
            LoadSoundPlayers();
        }

        private void DisplayModeRadio_Checked(object sender, RoutedEventArgs e)
        {
            // Update internal flag and refresh target display
            displayHex = (HexRadioButton.IsChecked == true);
            UpdateTargetDisplay();
        }

        private void UpdateTargetDisplay()
        {
            if (requestedValue == 0 && !gameRunning)
            {
                // If no game running and requestedValue is default, show empty
                TargetLabel.Text = string.Empty;
                return;
            }

            if (displayHex)
            {
                TargetLabel.Text = $"0x{requestedValue:X2}";
            }
            else
            {
                TargetLabel.Text = requestedValue.ToString();
            }
        }

        private void LoadSoundPlayers()
        {
            // Paths relative to the running assembly (as requested)
            string winPath = @"..\..\..\won.wav";
            string tickPath = @"..\..\..\tick.wav";
            string losePath = @"..\..\..\lost.wav";

            try
            {
                if (File.Exists(winPath)) winPlayer = new SoundPlayer(winPath);
            }
            catch { winPlayer = null; }

            try
            {
                if (File.Exists(tickPath)) tickPlayer = new SoundPlayer(tickPath);
            }
            catch { tickPlayer = null; }

            try
            {                   
                if (File.Exists(losePath)) losePlayer = new SoundPlayer(losePath);
            }
            catch { losePlayer = null; }
        }

        private void PlaySafe(SoundPlayer player)
        {
            if (player == null) return;
            try
            {
                player.Play();
            }
            catch
            {
                // ignore audio errors to keep game running
            }
        }

        private void NewGameButton_Click(object sender, RoutedEventArgs e)
        {
            // Stop any previous game
            timer.Stop();
            gameRunning = false;

            // Setup new game
            timeLeft = 10;
            requestedValue = (byte)random.Next(0, 256);
            UpdateTargetDisplay();

            // Reset input control to zero
            BinaryInput.DataByte = 0x00;

            // Update UI and start
            TimeLabel.Text = timeLeft.ToString();
            StateLabel.Text = "Game running!";
            gameRunning = true;
            timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (!gameRunning) return;

            timeLeft--;
            TimeLabel.Text = timeLeft.ToString();

            // Play tick sound each second while game is running
            PlaySafe(tickPlayer);

            if (timeLeft <= 0)
            {
                timer.Stop();
                gameRunning = false;
                StateLabel.Text = "Looser";
                // Play lose sound
                PlaySafe(losePlayer);
            }
        }

        private void BinaryInput_ValueChanged(byte newVal)
        {
            // Immediate win detection
            if (!gameRunning) return;
            if (newVal == requestedValue)
            {
                timer.Stop();
                gameRunning = false;
                StateLabel.Text = "Winner";
                // Play win sound
                PlaySafe(winPlayer);
            }
        }
    }
}