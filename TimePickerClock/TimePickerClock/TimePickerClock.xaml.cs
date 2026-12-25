using System;
using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Input;
using System.Windows.Media;

namespace TimePickerClock
{
    /// <summary>
    /// Interaktionslogik für TimePickerClock.xaml
    /// </summary>
    public partial class TimePickerClock
    {
        private const int MinutesPerDay = 24 * 60;

        public static readonly DependencyProperty SelectedTimeProperty = DependencyProperty.Register(
            nameof(SelectedTime), typeof(TimeSpan?), typeof(TimePickerClock),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedTimeChanged),
            value => value is not TimeSpan time || time >= TimeSpan.Zero && time < TimeSpan.FromDays(1));

        public static readonly DependencyProperty FormatProperty = DependencyProperty.Register(
            nameof(Format), typeof(TimeFormat), typeof(TimePickerClock),
            new FrameworkPropertyMetadata(TimeFormat.System, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnDisplayChanged));

        public static readonly DependencyProperty CultureProperty = DependencyProperty.Register(
            nameof(Culture), typeof(CultureInfo), typeof(TimePickerClock), new PropertyMetadata(null, OnDisplayChanged));

        public static readonly DependencyProperty ShowFormatSwitchProperty = DependencyProperty.Register(
            nameof(ShowFormatSwitch), typeof(bool), typeof(TimePickerClock), new PropertyMetadata(true, OnDisplayChanged));

        public static readonly DependencyProperty AllowClearProperty = DependencyProperty.Register(
            nameof(AllowClear), typeof(bool), typeof(TimePickerClock), new PropertyMetadata(true, OnDisplayChanged));

        public static readonly DependencyProperty ShowSecondHandProperty = DependencyProperty.Register(
            nameof(ShowSecondHand), typeof(bool), typeof(TimePickerClock), new PropertyMetadata(true));

        public static readonly RoutedEvent SelectedTimeChangedEvent = EventManager.RegisterRoutedEvent(
            nameof(SelectedTimeChanged), RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<TimeSpan?>), typeof(TimePickerClock));

        // These follow theme resources so that a light/dark, accent or contrast change updates the palette.
        private static readonly DependencyProperty HostTextProperty = RegisterThemeProperty("HostText");
        private static readonly DependencyProperty LightAccentProperty = RegisterThemeProperty("LightAccent");
        private static readonly DependencyProperty DarkAccentProperty = RegisterThemeProperty("DarkAccent");
        private static readonly DependencyProperty SystemTextProperty = RegisterThemeProperty("SystemText");

        private ClockFace? _face;

        public TimePickerClock()
        {
            InitializeComponent();
            SetResourceReference(HostTextProperty, "TextFillColorPrimaryBrush");
            SetResourceReference(SystemTextProperty, SystemColors.WindowTextBrushKey);
#if NET
            SetResourceReference(LightAccentProperty, SystemColors.AccentColorDark1BrushKey);
            SetResourceReference(DarkAccentProperty, SystemColors.AccentColorLight2BrushKey);
#endif
            PickerToggle.ToolTip = Strings.Get("ChooseTime");
            Unloaded += (s, e) => Close();
            UpdatePalette();
            UpdateDisplay();
        }

        public event RoutedPropertyChangedEventHandler<TimeSpan?> SelectedTimeChanged
        {
            add => AddHandler(SelectedTimeChangedEvent, value);
            remove => RemoveHandler(SelectedTimeChangedEvent, value);
        }

        public TimeSpan? SelectedTime
        {
            get => (TimeSpan?)GetValue(SelectedTimeProperty);
            set => SetValue(SelectedTimeProperty, value);
        }

        public TimeFormat Format
        {
            get => (TimeFormat)GetValue(FormatProperty);
            set => SetValue(FormatProperty, value);
        }

        public CultureInfo? Culture
        {
            get => (CultureInfo?)GetValue(CultureProperty);
            set => SetValue(CultureProperty, value);
        }

        public bool ShowFormatSwitch
        {
            get => (bool)GetValue(ShowFormatSwitchProperty);
            set => SetValue(ShowFormatSwitchProperty, value);
        }

        public bool AllowClear
        {
            get => (bool)GetValue(AllowClearProperty);
            set => SetValue(AllowClearProperty, value);
        }

        public bool ShowSecondHand
        {
            get => (bool)GetValue(ShowSecondHandProperty);
            set => SetValue(ShowSecondHandProperty, value);
        }

        internal ClockFace? Face => _face;

        internal ClockFace EnsureFace()
        {
            if (_face == null)
            {
                _face = new ClockFace();
                _face.TimePicked += time => SetCurrentValue(SelectedTimeProperty, time);
                _face.FormatPicked += format => SetCurrentValue(FormatProperty, format);
                ClockPopup.Child = _face;
                UpdateDisplay();
            }
            return _face;
        }

        private static DependencyProperty RegisterThemeProperty(string name) => DependencyProperty.Register(
            name, typeof(Brush), typeof(TimePickerClock), new PropertyMetadata(null, (d, e) => ((TimePickerClock)d).UpdatePalette()));

        private static void OnSelectedTimeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var picker = (TimePickerClock)d;
            picker.UpdateDisplay();
            picker.RaiseEvent(new RoutedPropertyChangedEventArgs<TimeSpan?>(
                (TimeSpan?)e.OldValue, (TimeSpan?)e.NewValue, SelectedTimeChangedEvent));
        }

        private static void OnDisplayChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
            ((TimePickerClock)d).UpdateDisplay();

        private void UpdateDisplay()
        {
            var culture = Culture ?? CultureInfo.CurrentCulture;
            var is24Hour = TimeFormatter.Is24Hour(Format, culture);
            TimeText.Text = SelectedTime is TimeSpan time ? TimeFormatter.Format(time, is24Hour, culture) : "--:--";
            AutomationProperties.SetName(PickerToggle, Strings.Get("ChooseTime") + ", " + TimeText.Text);

            if (_face == null)
                return;
            _face.FormatButton.Visibility = ShowFormatSwitch ? Visibility.Visible : Visibility.Collapsed;
            _face.ClearButton.Visibility = AllowClear ? Visibility.Visible : Visibility.Collapsed;
            _face.Update(SelectedTime, is24Hour, culture);
        }

        private void UpdatePalette()
        {
            if (SystemParameters.HighContrast)
            {
                SetPalette(SystemColors.WindowColor, SystemColors.WindowColor, SystemColors.WindowTextColor, SystemColors.WindowTextColor,
                    SystemColors.WindowTextColor, SystemColors.ControlColor, SystemColors.HighlightColor, SystemColors.HighlightTextColor);
                return;
            }

            // The Fluent theme uses light text in dark mode; without that theme WPF apps are light.
            var dark = GetValue(HostTextProperty) is SolidColorBrush text && Luminance(text.Color) > 0.5;
            var accent = (GetValue(dark ? DarkAccentProperty : LightAccentProperty) as SolidColorBrush)?.Color
                ?? (dark ? Rgb(0x4CC2FF) : Rgb(0x005FB8));
            var onAccent = Luminance(accent) > 0.18 ? Colors.Black : Colors.White;
            if (dark)
                SetPalette(Rgb(0x2C2C2C), Rgb(0x383838), Rgb(0xFFFFFF), Rgb(0xC5C5C5), Rgb(0x5A5A5A), Rgb(0x4A4A4A), accent, onAccent);
            else
                SetPalette(Rgb(0xFFFFFF), Rgb(0xF3F3F3), Rgb(0x1B1B1B), Rgb(0x5D5D5D), Rgb(0xC4C4C4), Rgb(0xE0E0E0), accent, onAccent);
        }

        private void SetPalette(Color surface, Color dial, Color text, Color subtle, Color border, Color hover, Color accent, Color onAccent)
        {
            void Set(string key, Color color)
            {
                var brush = new SolidColorBrush(color);
                brush.Freeze();
                Resources["Tpc." + key] = brush;
            }

            Set("Surface", surface);
            Set("Dial", dial);
            Set("Text", text);
            Set("Subtle", subtle);
            Set("Border", border);
            Set("Hover", hover);
            Set("Accent", accent);
            Set("OnAccent", onAccent);
        }

        private static Color Rgb(int value) => Color.FromRgb((byte)(value >> 16), (byte)(value >> 8), (byte)value);

        private static double Luminance(Color color) => 0.2126 * color.ScR + 0.7152 * color.ScG + 0.0722 * color.ScB;

        internal void AddMinutes(int minutes)
        {
            var current = SelectedTime ?? DateTime.Now.TimeOfDay;
            var total = ((int)current.TotalMinutes + minutes + MinutesPerDay) % MinutesPerDay;
            SetCurrentValue(SelectedTimeProperty, TimeSpan.FromMinutes((double)total));
        }

        private void Close() => PickerToggle.IsChecked = false;

        private void OnToggleChecked(object sender, RoutedEventArgs e)
        {
            EnsureFace();
            ClockPopup.IsOpen = true;
        }

        private void OnToggleUnchecked(object sender, RoutedEventArgs e) => ClockPopup.IsOpen = false;

        private void OnPopupOpened(object? sender, EventArgs e)
        {
            // Otherwise the click that dismisses the popup would immediately reopen it.
            PickerToggle.IsHitTestVisible = false;
            _face!.Start(ShowSecondHand);
            _face.FocusSelection();
        }

        private void OnPopupClosed(object? sender, EventArgs e)
        {
            _face!.Stop();
            PickerToggle.IsHitTestVisible = true;
            Close();
        }

        private void OnPopupPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Escape && (e.Key != Key.Enter || e.OriginalSource is System.Windows.Controls.Button))
                return;
            Close();
            PickerToggle.Focus();
            e.Handled = true;
        }

        private void OnTogglePreviewKeyDown(object sender, KeyEventArgs e)
        {
            var key = e.Key == Key.System ? e.SystemKey : e.Key;
            if (key == Key.F4 && Keyboard.Modifiers == ModifierKeys.None || key == Key.Down && Keyboard.Modifiers == ModifierKeys.Alt)
                PickerToggle.IsChecked = true;
            else if (Keyboard.Modifiers != ModifierKeys.None)
                return;
            else if (key == Key.Up || key == Key.Down)
                AddMinutes(key == Key.Up ? 1 : -1);
            else if (key == Key.PageUp || key == Key.PageDown)
                AddMinutes(key == Key.PageUp ? 60 : -60);
            else
                return;
            e.Handled = true;
        }
    }
}
