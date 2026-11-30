using Avalonia;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Styling;

namespace AlchemyStars.Avalonia;

internal static class ModernDesktopAppearance
{
    private static readonly ModernDesktopStyles Controls = new();
    public static void Remove(Application app)
    {
        AppearanceTheme.RemoveControlSkin(app, Controls);
        app.Resources["AppearanceUseDesktopIcons"] = false;
        app.Resources["AlchemyActionTextBrush"] = Brushes.White;
    }
    public static void Apply(Application app, bool dark, bool customTheme)
    {
        var r = app.Resources;
        void Brush(string name, string color)
        {
            var value = Color.Parse(color);
            r["Alchemy" + name] = value;
            r["Alchemy" + name + "Brush"] = new SolidColorBrush(value);
        }

        // Zinc surfaces and semantic states shared by the native workbench controls.
        var background = dark ? "#09090b" : "#f4f4f5";
        var surface = dark ? "#18181b" : "#ffffff";
        var raised = dark ? "#222225" : "#fafafa";
        var ink = dark ? "#fafafa" : "#18181b";
        var muted = dark ? "#a1a1aa" : "#6b6b74";
        var accent = dark ? "#c4c4cc" : "#52525b";
        var selected = dark ? "#303036" : "#efeff1";
        // An imported theme may supply a custom action fill paired with white text.
        var invertAction = dark && !customTheme;
        var action = invertAction ? "#e4e4e7" : dark ? "#52525b" : "#18181b";
        var actionHover = invertAction ? "#fafafa" : dark ? "#5c5c65" : "#303036";
        var actionPressed = invertAction ? "#c4c4cc" : "#09090b";
        Brush("Background", background);
        Brush("Sidebar", dark ? "#141416" : "#fafafa");
        Brush("Header", surface);
        Brush("Surface", surface);
        Brush("SubtleSurface", raised);
        Brush("SurfaceRaised", raised);
        Brush("Canvas", dark ? "#121214" : "#f4f4f5");
        Brush("CommandBar", surface);
        Brush("CommandText", ink);
        Brush("OnDarkMuted", muted);
        Brush("DarkTile", raised);
        Brush("Text", ink);
        Brush("MutedText", muted);
        Brush("Border", dark ? "#303036" : "#e4e4e7");
        Brush("BorderStrong", dark ? "#73737d" : "#85858f");
        Brush("Accent", accent);
        Brush("Action", action);
        Brush("ActionText", invertAction ? "#18181b" : "#ffffff");
        Brush("ActionPressed", actionPressed);
        Brush("Focus", dark ? "#a1a1aa" : "#52525b");
        Brush("AccentHover", actionHover);
        Brush("AccentBorder", accent);
        Brush("Hover", dark ? "#27272a" : "#f4f4f5");
        Brush("Pressed", dark ? "#3f3f46" : "#e4e4e7");
        Brush("Selected", selected);
        Brush("NavigationSelected", selected);
        Brush("NavigationSelectedText", ink);
        Brush("Control", dark ? "#1c1c1f" : "#ffffff");
        Brush("Hero", raised);
        Brush("Success", dark ? "#67ce8d" : "#237542");
        Brush("Error", dark ? "#ff8d9b" : "#b3263b");
        Brush("Chip", selected);
        Brush("BaseClip", selected);
        Brush("BaseEdge", accent);
        Brush("LayerClip", raised);
        Brush("LayerEdge", muted);
        r["SystemAccentColor"] = Color.Parse(accent);
        r["SystemAccentColorDark1"] = Color.Parse(accent);
        r["SystemAccentColorLight1"] = Color.Parse(accent);

        r["AppearanceRaisedShadow"] = BoxShadows.Parse("none");
        r["AppearanceInsetShadow"] = BoxShadows.Parse("none");
        r["AppearancePanelShadow"] = BoxShadows.Parse("none");
        r["AppearancePanelRadius"] = new CornerRadius(8);
        r["AppearanceHeaderRadius"] = new CornerRadius(8, 8, 0, 0);
        r["AppearanceButtonRadius"] = new CornerRadius(6);
        r["AppearanceActionRadius"] = new CornerRadius(6);
        r["AppearanceCardRadius"] = new CornerRadius(8);
        r["AppearanceCardBorder"] = new Thickness(1);
        Brush("Icon", muted);
        r["AppearanceUseClassicIcons"] = false;
        r["AppearanceUseWindowsXpIcons"] = false;
        r["AppearanceUseDesktopIcons"] = true;
        r["AppearanceControlFontSize"] = 13d;
        r["AppearanceActionFontSize"] = 13d;
        r["AppearanceActionFontWeight"] = FontWeight.SemiBold;
        r["AppearanceCardPadding"] = new Thickness(16);
        if (!app.Styles.Contains(Controls)) app.Styles.Add(Controls);
    }
}

internal sealed partial class ModernDesktopStyles : Styles
{
    public ModernDesktopStyles() => AvaloniaXamlLoader.Load(this);
}
