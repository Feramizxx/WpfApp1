using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace WpfApp1
{
    public delegate void valueChange(byte newVal);

    public partial class BinaryInputControl : UserControl
    {
        // Internal storage for current value
        private byte _dataByte = 0x00;

        // Event raised when the value changes
        public event valueChange ValueChanged;

        public BinaryInputControl()
        {
            InitializeComponent();
            // Initialize UI from default value
            UpdateUiFromDataByte();
        }

        // DependencyProperty wrapper for DataByte
        public static readonly DependencyProperty DataByteProperty = DependencyProperty.Register(
            "DataByte",
            typeof(byte),
            typeof(BinaryInputControl),
            new PropertyMetadata((byte)0x00, OnDataByteChanged));

        public byte DataByte
        {
            get => (byte)GetValue(DataByteProperty);
            set => SetValue(DataByteProperty, value);
        }

        private static void OnDataByteChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is BinaryInputControl control)
            {
                control.OnDataByteChanged((byte)e.NewValue);
            }
        }

        private bool _suspendToggleHandlers = false;

        private void OnDataByteChanged(byte newValue)
        {
            // Update internal storage
            _dataByte = newValue;

            // Update UI elements without triggering toggle handlers
            UpdateUiFromDataByte();

            // Raise event (avoid double-raising when change originated from internal SetValue call)
            if (!_suspendToggleHandlers)
            {
                ValueChanged?.Invoke(_dataByte);
            }
        }

        private void UpdateUiFromDataByte()
        {
            _suspendToggleHandlers = true;
            try
            {
                // Update each toggle according to the corresponding bit
                Bit0.IsChecked = ((_dataByte & (1 << 0)) != 0);
                Bit1.IsChecked = ((_dataByte & (1 << 1)) != 0);
                Bit2.IsChecked = ((_dataByte & (1 << 2)) != 0);
                Bit3.IsChecked = ((_dataByte & (1 << 3)) != 0);
                Bit4.IsChecked = ((_dataByte & (1 << 4)) != 0);
                Bit5.IsChecked = ((_dataByte & (1 << 5)) != 0);
                Bit6.IsChecked = ((_dataByte & (1 << 6)) != 0);
                Bit7.IsChecked = ((_dataByte & (1 << 7)) != 0);

                // Update bit contents (show "0" or "1")
                UpdateBitContents();

                // Update hex label
                HexLabel.Text = $"0x{_dataByte:X2}";
            }
            finally
            {
                _suspendToggleHandlers = false;
            }
        }

        private void UpdateBitContents()
        {
            Bit0.Content = (Bit0.IsChecked == true) ? "1" : "0";
            Bit1.Content = (Bit1.IsChecked == true) ? "1" : "0";
            Bit2.Content = (Bit2.IsChecked == true) ? "1" : "0";
            Bit3.Content = (Bit3.IsChecked == true) ? "1" : "0";
            Bit4.Content = (Bit4.IsChecked == true) ? "1" : "0";
            Bit5.Content = (Bit5.IsChecked == true) ? "1" : "0";
            Bit6.Content = (Bit6.IsChecked == true) ? "1" : "0";
            Bit7.Content = (Bit7.IsChecked == true) ? "1" : "0";
        }

        // Common handler for Checked
        private void Bit_Checked(object sender, RoutedEventArgs e)
        {
            if (_suspendToggleHandlers) return;
            if (sender is ToggleButton tb)
            {
                int bitIndex = GetBitIndexFromName(tb.Name);
                if (bitIndex >= 0)
                {
                    _dataByte = (byte)(_dataByte | (1 << bitIndex));
                    // Keep DependencyProperty in sync without re-entrancy
                    SetValueInternal(_dataByte);
                }
                UpdateBitContents();
            }
        }

        // Common handler for Unchecked
        private void Bit_Unchecked(object sender, RoutedEventArgs e)
        {
            if (_suspendToggleHandlers) return;
            if (sender is ToggleButton tb)
            {
                int bitIndex = GetBitIndexFromName(tb.Name);
                if (bitIndex >= 0)
                {
                    _dataByte = (byte)(_dataByte & ~(1 << bitIndex));
                    SetValueInternal(_dataByte);
                }
                UpdateBitContents();
            }
        }

        // Prevent recursive updates when setting the DependencyProperty from within control
        private void SetValueInternal(byte newVal)
        {
            // Set flag so PropertyChanged callback will still update UI but not double-raise
            _suspendToggleHandlers = true;
            try
            {
                SetValue(DataByteProperty, newVal);
            }
            finally
            {
                _suspendToggleHandlers = false;
            }

            // Update hex label and raise event
            HexLabel.Text = $"0x{newVal:X2}";
            ValueChanged?.Invoke(newVal);
        }

        private int GetBitIndexFromName(string name)
        {
            // Expect names like "Bit0".."Bit7"
            if (name.StartsWith("Bit") && name.Length == 4)
            {
                if (int.TryParse(name.Substring(3, 1), out int idx))
                {
                    if (idx >= 0 && idx <= 7) return idx;
                }
            }
            return -1;
        }
    }
}
