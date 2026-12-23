using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SS14.Launcher.ViewModels.MainWindowTabs;
using SS14.Launcher.Views.MainWindowTabs;

// The [DEV] tab on a short (landscape phone) viewport: scrollable like the Options tab, the two Android manifest
// URL fields first, and a focused field is brought into view.
internal static class DevTabLayoutChecks
{
    public static void Run(Action<bool, string> check)
    {
        var view = new DevelopmentTabView { DataContext = new DevelopmentTabViewModel() };
        var host = new Window { Width = 800, Height = 260, Content = view };
        host.Show();
        Dispatcher.UIThread.RunJobs();

        var scroll = view.FindControl<ScrollViewer>("DevScroll");
        check(scroll != null, "dev tab: content is inside a ScrollViewer");
        if (scroll == null)
            return;

        check(scroll.Extent.Height > scroll.Viewport.Height + 50, "dev tab: content is taller than a landscape phone viewport");
        check(scroll.HorizontalScrollBarVisibility == Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
            "dev tab: same scroll setup as the Options tab (no horizontal bar)");

        var boxes = view.GetVisualDescendants().OfType<TextBox>().ToList();
        check(boxes.Count >= 3 && boxes[0].Watermark?.Contains("modules.android-lan.json") == true
              && boxes[1].Watermark?.Contains("engines.android-lan.json") == true,
            "dev tab: the module and engine manifest URL fields come first");

        double Top(Control c) => c.TranslatePoint(new Point(0, 0), scroll)!.Value.Y;
        check(Top(boxes[0]) >= 0 && Top(boxes[1]) + boxes[1].Bounds.Height <= scroll.Viewport.Height,
            "dev tab: both URL fields are visible without scrolling");

        // The lowest field (engine override path) is below the fold until scrolled to.
        var last = boxes[^1];
        check(Top(last) > scroll.Viewport.Height, "dev tab: the lower fields start below the fold");
        scroll.Offset = new Vector(0, scroll.Extent.Height);
        Dispatcher.UIThread.RunJobs();
        check(scroll.Offset.Y > 0 && Top(last) < scroll.Viewport.Height, "dev tab: scrolling reaches the lower fields");

        // Focus brings a field into view, with room left below it for the keyboard.
        scroll.Offset = new Vector(0, 0);
        Dispatcher.UIThread.RunJobs();
        last.Focus();
        Dispatcher.UIThread.RunJobs();
        Dispatcher.UIThread.RunJobs(DispatcherPriority.Background);
        var bottom = Top(last) + last.Bounds.Height;
        check(Top(last) >= 0 && bottom <= scroll.Viewport.Height + 1 && scroll.Offset.Y > 0,
            "dev tab: focusing a lower field scrolls it into view");
        check(scroll.Extent.Height - (scroll.Offset.Y + scroll.Viewport.Height) >= 0
              && view.FindControl<Border>("KeyboardSpace")?.Height >= 200,
            "dev tab: a spacer lets a field be scrolled above the soft keyboard");
        host.Close();
    }
}
