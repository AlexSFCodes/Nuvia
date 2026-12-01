using Microsoft.Maui.Controls.Shapes;

namespace NuviaApp.Views;

internal static class Ui
{
    public static readonly Color Green = Color.FromArgb("#247452");
    public static readonly Color Ink = Color.FromArgb("#20352C");
    public static readonly Color Muted = Color.FromArgb("#68786F");
    public static readonly Color Background = Color.FromArgb("#F5F7F4");
    public static Label Text(string text, double size = 14, Color? color = null) =>
        new() { Text = text, FontSize = size, TextColor = color ?? Ink, LineBreakMode = LineBreakMode.WordWrap };
    public static Label Heading(string text, double size = 24) =>
        new() { Text = text, FontSize = size, TextColor = Ink, FontAttributes = FontAttributes.Bold };
    public static Entry Input(string placeholder, bool password = false) =>
        new() { Placeholder = placeholder, IsPassword = password, BackgroundColor = Colors.White,
            TextColor = Ink, PlaceholderColor = Muted, MinimumHeightRequest = 48,
            ClearButtonVisibility = password ? ClearButtonVisibility.Never : ClearButtonVisibility.WhileEditing };
    public static Button Button(string text, bool secondary = false) =>
        new() { Text = text, TextColor = secondary ? Green : Colors.White,
            BackgroundColor = secondary ? Color.FromArgb("#E9F2EC") : Green,
            CornerRadius = 10, Padding = new Thickness(16, 12), MinimumHeightRequest = 46 };
    public static VerticalStackLayout Stack(params View[] views)
    {
        var stack = new VerticalStackLayout { Spacing = 12 };
        foreach (var view in views) stack.Add(view);
        return stack;
    }
    public static Border Card(View content) => new()
    {
        Content = content, Padding = 20, BackgroundColor = Colors.White,
        Stroke = Color.FromArgb("#DFE7E0"), StrokeShape = new RoundRectangle { CornerRadius = 14 }
    };
    public static Grid Row(View left, View right)
    {
        var grid = new Grid { ColumnSpacing = 14, ColumnDefinitions = new ColumnDefinitionCollection
            { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) } };
        grid.Add(left, 0); grid.Add(right, 1);
        return grid;
    }
}
