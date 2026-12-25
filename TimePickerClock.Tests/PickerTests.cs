using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TimePickerClock;
using Picker = TimePickerClock.TimePickerClock;

namespace TimePickerClockTests
{
    [STATestClass]
    public class PickerTests
    {
        private static void Click(ButtonBase button)
        {
            if (button is RadioButton radio)
                radio.IsChecked = true;
            button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        }

        private static RadioButton Hour(Picker picker, int index) => (RadioButton)picker.EnsureFace().HourRing.Children[index];

        private static RadioButton Minute(Picker picker, int index) => (RadioButton)picker.EnsureFace().MinuteRing.Children[index];

        [TestMethod]
        [DataRow("en-US", TimeFormat.System, "2:05 PM")]
        [DataRow("de-DE", TimeFormat.System, "14:05")]
        [DataRow("de-DE", TimeFormat.TwelveHour, "2:05 PM")]
        [DataRow("en-US", TimeFormat.TwentyFourHour, "14:05")]
        [DataRow("fr-CA", TimeFormat.TwelveHour, "2:05 p.m.")]
        public void FormatsForCulture(string name, TimeFormat format, string expected)
        {
            var culture = new CultureInfo(name, false);
            var text = TimeFormatter.Format(new TimeSpan(14, 5, 0), TimeFormatter.Is24Hour(format, culture), culture);
            Assert.AreEqual(expected, text.Replace('\u202F', ' ').Replace('\u00A0', ' '));
        }

        [TestMethod]
        public void MidnightAndNoonAreTwelveIn12HourFormat()
        {
            var culture = CultureInfo.InvariantCulture;
            Assert.AreEqual("12:00 AM", TimeFormatter.Format(TimeSpan.Zero, false, culture));
            Assert.AreEqual("12:00 PM", TimeFormatter.Format(TimeSpan.FromHours(12.0), false, culture));
        }

        [TestMethod]
        public void PickingMinutesMovesHourHand()
        {
            var picker = new Picker { SelectedTime = new TimeSpan(2, 0, 0) };
            Click(Minute(picker, 7));
            Assert.AreEqual(new TimeSpan(2, 35, 0), picker.SelectedTime);
            Assert.AreEqual(77.5, picker.Face!.HourHand.Angle);
            Assert.AreEqual(210, picker.Face.MinuteHand.Angle);
        }

        [TestMethod]
        public void HalfDaySwitchKeepsClockPosition()
        {
            var picker = new Picker { SelectedTime = new TimeSpan(2, 35, 0) };
            Click(picker.EnsureFace().PmButton);
            Assert.AreEqual(new TimeSpan(14, 35, 0), picker.SelectedTime);
            Click(Hour(picker, 0));
            Assert.AreEqual(new TimeSpan(12, 35, 0), picker.SelectedTime);
        }

        [TestMethod]
        public void FormatSwitchRelabelsWithoutChangingTime()
        {
            var picker = new Picker { Format = TimeFormat.TwelveHour, Culture = new CultureInfo("en-US"), SelectedTime = new TimeSpan(15, 0, 0) };
            Assert.AreEqual("3", Hour(picker, 3).Content);
            Click(picker.Face!.FormatButton);
            Assert.AreEqual(TimeFormat.TwentyFourHour, picker.Format);
            Assert.AreEqual("15", Hour(picker, 3).Content);
            Assert.AreEqual(new TimeSpan(15, 0, 0), picker.SelectedTime);
        }

        [TestMethod]
        public void ClearRemovesSelection()
        {
            var picker = new Picker { SelectedTime = new TimeSpan(3, 15, 0) };
            Click(picker.EnsureFace().ClearButton);
            Assert.IsNull(picker.SelectedTime);
            Assert.IsFalse(Hour(picker, 3).IsChecked);
            Assert.IsFalse(Minute(picker, 3).IsChecked);
        }

        [TestMethod]
        public void SteppingWrapsAroundMidnight()
        {
            var picker = new Picker { SelectedTime = TimeSpan.Zero };
            picker.AddMinutes(-1);
            Assert.AreEqual(new TimeSpan(23, 59, 0), picker.SelectedTime);
            picker.AddMinutes(1);
            Assert.AreEqual(TimeSpan.Zero, picker.SelectedTime);
        }

        [TestMethod]
        public void RejectsTimesOutsideOneDay() =>
            Assert.ThrowsExactly<ArgumentException>(() => new Picker().SelectedTime = TimeSpan.FromDays(1));

        [TestMethod]
        public void ClockFaceIsCreatedOnDemand() => Assert.IsNull(new Picker { SelectedTime = TimeSpan.Zero }.Face);

        [TestMethod]
        public void RaisesSelectedTimeChanged()
        {
            var picker = new Picker();
            TimeSpan? raised = null;
            picker.SelectedTimeChanged += (s, e) => raised = e.NewValue;
            Click(Minute(picker, 1));
            Assert.AreEqual(picker.SelectedTime, raised);
            Assert.AreEqual(5, raised!.Value.Minutes);
        }
    }
}
