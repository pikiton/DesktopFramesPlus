using System;
using System.Collections.Generic;
using System.Linq;
using Desktop_Frames.Layouts;

static void Check(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

static LayoutMonitor Display(string id, double left, double top, double width, double height, double scale) =>
    new() { Id = id, Left = left, Top = top, Width = width, Height = height, Scale = scale, HardwareId = id };

var saved = new SavedLayout
{
    Monitors = new()
    {
        Display("left", -1920, 62, 1920, 1080, 1),
        Display("center", 0, 0, 3440, 1380, 1.25),
        Display("right", 3440, 0, 1920, 1200, 1)
    },
    Frames = new()
    {
        new() { Id = "a", MonitorId = "left", X = .25, Y = .5, Width = 600, Height = 200 },
        new() { Id = "b", MonitorId = "center", X = .5, Y = .25, Width = 300, Height = 100 },
        new() { Id = "c", MonitorId = "right", X = .95, Y = .95, Width = 400, Height = 300 }
    }
};
saved.Validate();
string original = saved.Fingerprint();
var live = saved.Copy().Monitors;
live.Reverse();
live[1].Height = 1400;
Check(LayoutResolver.CanRestore(saved, live), "Taskbar height and display order");
Check(!LayoutResolver.CanRestore(saved, live.Take(2).ToList()), "Missing display");
Check(LayoutResolver.Resolve(saved.Frames[0], live[2]) == (-1440, 602, 600, 200), "Negative origin");
Check(LayoutResolver.Resolve(saved.Frames[1], live[1]) == (1720, 350, 375, 125), "Scaled work area");
live[0].Scale = 1.5;
live[0].Left = 3600;
Check(LayoutResolver.CanRestore(saved, live), "Changed scale");
Check(LayoutResolver.Resolve(saved.Frames[2], live[0]) == (4920, 750, 600, 450), "Clamp to right and bottom");
live[0].Id = "new-port";
Check(LayoutResolver.CanRestore(saved, live), "Unique hardware identity");
live[1].HardwareId = live[0].HardwareId;
Check(!LayoutResolver.CanRestore(saved, live), "Ambiguous hardware identity");
live[1].HardwareId = "center";
live[2].Width = 0;
Check(!LayoutResolver.CanRestore(saved, live), "Driver not ready");
Check(saved.Fingerprint() == original, "Restoration must not overwrite the saved layout");
Console.WriteLine("Layout checks passed.");
