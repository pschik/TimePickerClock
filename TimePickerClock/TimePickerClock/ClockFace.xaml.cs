using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace TimePickerClock
{
    internal partial class ClockFace
    {
        private const double Center = 140;

        private readonly RadioButton[] _hours;
        private readonly RadioButton[] _minutes;
        private readonly DispatcherTimer _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };

        private TimeSpan? _time;
        private bool _pm = DateTime.Now.Hour >= 12;
        private bool _is24Hour;
        private CultureInfo _culture = CultureInfo.CurrentCulture;

        public ClockFace()
        {
            InitializeComponent();
            _hours = CreateRing(HourRing, 116, 38, 18, i => PickHour(i));
            _minutes = CreateRing(MinuteRing, 74, 30, 12, i => PickMinute(i * 5));
            _timer.Tick += (s, e) => UpdateSecondHand();

            NowButton.Content = Strings.Get("Now");
            ClearButton.Content = Strings.Get("Clear");
            for (var i = 0; i < 12; i++)
            {
                _minutes[i].Content = (i * 5).ToString("00");
                AutomationProperties.SetName(_minutes[i], Strings.Get("Minute") + " " + _minutes[i].Content);
            }
        }

        public event Action<TimeSpan?>? TimePicked;

        public event Action<TimeFormat>? FormatPicked;

        public void Update(TimeSpan? time, bool is24Hour, CultureInfo culture)
        {
            _time = time;
            _is24Hour = is24Hour;
            _culture = culture;
            if (time is TimeSpan value)
                _pm = value.Hours >= 12;
            Refresh();
        }

        public void Start(bool showSecondHand)
        {
            SecondLine.Visibility = showSecondHand ? Visibility.Visible : Visibility.Collapsed;
            if (!showSecondHand)
                return;
            UpdateSecondHand();
            _timer.Start();
        }

        public void Stop() => _timer.Stop();

        public void FocusSelection() => _hours[(_time?.Hours ?? 0) % 12].Focus();

        private void Refresh()
        {
            AmButton.IsChecked = !_pm;
            PmButton.IsChecked = _pm;
            AmButton.Content = _is24Hour ? "00–11" : TimeFormatter.Designator(false, _culture);
            PmButton.Content = _is24Hour ? "12–23" : TimeFormatter.Designator(true, _culture);

            var formatText = Strings.Get(_is24Hour ? "SwitchTo12Hour" : "SwitchTo24Hour");
            FormatButton.Content = _is24Hour ? "12 h" : "24 h";
            FormatButton.ToolTip = formatText;
            AutomationProperties.SetName(FormatButton, formatText);

            for (var i = 0; i < 12; i++)
            {
                var label = _is24Hour ? (i + (_pm ? 12 : 0)).ToString("00") : (i == 0 ? 12 : i).ToString();
                _hours[i].Content = label;
                AutomationProperties.SetName(_hours[i], Strings.Get("Hour") + " " + label);
                _hours[i].IsChecked = _time?.Hours % 12 == i;
                _minutes[i].IsChecked = _time?.Minutes == i * 5;
            }

            HourLine.Visibility = MinuteLine.Visibility = _time.HasValue ? Visibility.Visible : Visibility.Hidden;
            if (_time is TimeSpan time)
            {
                HourHand.Angle = time.Hours % 12 * 30 + time.Minutes * 0.5;
                MinuteHand.Angle = time.Minutes * 6;
            }
        }

        private RadioButton[] CreateRing(Panel ring, double radius, double size, double fontSize, Action<int> pick)
        {
            var style = (Style)FindResource("NumberButton");
            var buttons = Enumerable.Range(0, 12).Select(i =>
            {
                var button = new RadioButton { Style = style, Width = size, Height = size, FontSize = fontSize };
                var angle = i * Math.PI / 6;
                Canvas.SetLeft(button, Center + radius * Math.Sin(angle) - size / 2);
                Canvas.SetTop(button, Center - radius * Math.Cos(angle) - size / 2);
                button.Click += (s, e) => pick(i);
                ring.Children.Add(button);
                return button;
            }).ToArray();

            ring.PreviewKeyDown += (s, e) =>
            {
                var step = e.Key == Key.Right || e.Key == Key.Down ? 1 : e.Key == Key.Left || e.Key == Key.Up ? 11 : 0;
                var index = Array.FindIndex(buttons, b => b.IsKeyboardFocused);
                if (step == 0 || index < 0)
                    return;
                index = (index + step) % 12;
                buttons[index].Focus();
                pick(index);
                e.Handled = true;
            };
            return buttons;
        }

        private void PickHour(int hour) => Pick(hour + (_pm ? 12 : 0), _time?.Minutes ?? 0);

        private void PickMinute(int minute) => Pick(_time?.Hours ?? DateTime.Now.Hour % 12 + (_pm ? 12 : 0), minute);

        private void Pick(int hour, int minute) => TimePicked?.Invoke(new TimeSpan(hour, minute, 0));

        private void UpdateSecondHand() => SecondHand.Angle = DateTime.Now.Second * 6;

        private void OnHalfDayClick(object sender, RoutedEventArgs e)
        {
            _pm = sender == PmButton;
            if (_time is TimeSpan time)
                Pick(time.Hours % 12 + (_pm ? 12 : 0), time.Minutes);
            else
                Refresh();
        }

        private void OnFormatClick(object sender, RoutedEventArgs e) =>
            FormatPicked?.Invoke(_is24Hour ? TimeFormat.TwelveHour : TimeFormat.TwentyFourHour);

        private void OnNowClick(object sender, RoutedEventArgs e)
        {
            var now = DateTime.Now;
            Pick(now.Hour, now.Minute);
        }

        private void OnClearClick(object sender, RoutedEventArgs e) => TimePicked?.Invoke(null);
    }
}
