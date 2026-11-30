using System;
using Microsoft.Gaming.XboxGameBar;
using Windows.ApplicationModel.DataTransfer;
using Windows.Graphics.Display;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;

namespace FreeCrosshairWidget
{
    public sealed partial class SettingsWidget : Page
    {
        XboxGameBarWidget widget;

        public SettingsWidget()
        {
            InitializeComponent();
            foreach (var p in WidgetCrosshair.Presets)
            {
                var preset = p.Value;
                var b = new Button { Content = p.Key, HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(0, 0, 6, 6) };
                b.Click += (s, e) => Use(preset, "Using preset: " + p.Key);
                PresetPanel.Children.Add(b);
            }
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            widget = e.Parameter as XboxGameBarWidget;
            var current = WidgetCrosshair.Load();
            CodeBox.Text = current.ToCode();
            ShowPreview(current);
        }

        async void PasteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var content = Clipboard.GetContent();
                if (content.Contains(StandardDataFormats.Text))
                {
                    CodeBox.Text = (await content.GetTextAsync()).Trim();
                    ApplyButton_Click(sender, e);
                    return;
                }
                StatusText.Text = "The clipboard has no text. Copy a crosshair code first.";
            }
            catch
            {
                StatusText.Text = "Couldn't read the clipboard. Paste into the box with Ctrl+V instead.";
            }
        }

        void ApplyButton_Click(object sender, RoutedEventArgs e)
        {
            if (WidgetCrosshair.TryParse(CodeBox.Text, out var c)) Use(c, "Crosshair updated.");
            else StatusText.Text = "That isn't a valid crosshair code. It should start with FC1:";
        }

        void CenterButton_Click(object sender, RoutedEventArgs e)
        {
            var page = App.CrosshairPage;
            if (page == null) { StatusText.Text = "Open the Free Crosshair widget first (Game Bar widget menu)."; return; }
            page.RefreshFromOtherThread();
            StatusText.Text = "Crosshair re-centered.";
        }

        void Use(WidgetCrosshair c, string message)
        {
            c.Save();
            CodeBox.Text = c.ToCode();
            ShowPreview(c);
            App.CrosshairPage?.RefreshFromOtherThread();
            StatusText.Text = message + (App.CrosshairPage == null ? " Open the Free Crosshair widget to see it." : "");
        }

        void ShowPreview(WidgetCrosshair c)
        {
            double scale = 1.0;
            try { scale = DisplayInformation.GetForCurrentView().RawPixelsPerViewPixel; } catch { }
            c.Draw(PreviewCanvas, scale);
            // Draw() adds the position offset for the real overlay; the preview just zooms in 3x around the middle.
            PreviewCanvas.RenderTransform = new Windows.UI.Xaml.Media.ScaleTransform { ScaleX = 3, ScaleY = 3, CenterX = PreviewCanvas.Width / 2, CenterY = PreviewCanvas.Height / 2 };
        }
    }
}
