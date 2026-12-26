# TimePickerClock

An analog clock time picker for WPF. Pick the hour and minute on a single clock face, in 12-hour or 24-hour format.

| Light, 24-hour | Dark, 12-hour |
| --- | --- |
| ![24-hour clock in light mode](https://raw.githubusercontent.com/pschik/TimePickerClock/main/docs/light.png) | ![12-hour clock in dark mode](https://raw.githubusercontent.com/pschik/TimePickerClock/main/docs/dark.png) |

## Features

- Two-way bindable `SelectedTime` (`TimeSpan?`)
- 12/24-hour format from the Windows region settings, set in code, or switched by the user
- Culture-aware time display; interface text in English, German, French and Spanish
- Light and dark mode with the WPF Fluent theme, Windows accent color (.NET 10) and high contrast
- Keyboard support and names for screen readers
- Vector graphics, with the clock face created only when it is first opened

Targets .NET 10 and .NET Framework 4.8 on Windows.

## Usage

Reference `TimePickerClock/TimePickerClock/TimePickerClock.csproj` from your project, then:

```xml
<Window xmlns:tpc="clr-namespace:TimePickerClock;assembly=TimePickerClock" ...>
    <tpc:TimePickerClock SelectedTime="{Binding StartTime}" />
</Window>
```

| Property | Default | Description |
| --- | --- | --- |
| `SelectedTime` | `null` | Selected time, from 00:00 up to but not including 24:00 |
| `Format` | `System` | `System`, `TwelveHour` or `TwentyFourHour` |
| `Culture` | current culture | Culture used to display the time, e.g. `de-DE` |
| `ShowFormatSwitch` | `True` | Shows the 12/24-hour button |
| `AllowClear` | `True` | Shows the Clear button; turn it off when binding to a non-nullable `TimeSpan` |
| `ShowSecondHand` | `True` | Shows a second hand that follows the current time |

`SelectedTimeChanged` is raised whenever the time changes.

## Keyboard

| Key | Action |
| --- | --- |
| Up / Down | Change by one minute (closed) |
| Page Up / Page Down | Change by one hour (closed) |
| F4 or Alt+Down | Open the clock |
| Arrow keys | Move around the hour or minute ring (open) |
| Enter / Esc | Close the clock; changes apply immediately |

## Build

Requires the .NET 10 SDK.

```
dotnet build TimePickerClock.slnx
dotnet test --solution TimePickerClock.slnx
dotnet run --project TimePickerClockTest/TimePickerClockTest
```

## License

[MIT](https://github.com/pschik/TimePickerClock/blob/main/LICENSE)

## Support

If this control is useful to you, you can [buy me a coffee](https://buymeacoffee.com/pschik).
