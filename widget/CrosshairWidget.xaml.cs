using System;
using Microsoft.Gaming.XboxGameBar;
using Windows.ApplicationModel.Core;
using Windows.Graphics.Display;
using Windows.Storage;
using Windows.UI.Core;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;

namespace FreeCrosshairWidget
{
    public sealed partial class CrosshairWidget : Page
    {
        XboxGameBarWidget widget;

        public CrosshairWidget()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            widget = e.Parameter as XboxGameBarWidget;
            App.CrosshairPage = this;

            if (widget != null)
            {
                widget.SettingsClicked += async (s, a) => { try { await widget.ActivateSettingsAsync(); } catch { } };
                widget.PinnedChanged += async (s, a) => await Dispatcher.RunAsync(CoreDispatcherPriority.Normal, () => Recenter());
            }

            // Settings are also stored in LocalSettings; react if they change from anywhere.
            ApplicationData.Current.DataChanged += (s, a) => RefreshFromOtherThread();
            DisplayInformation.GetForCurrentView().DpiChanged += (s, a) => Redraw();
            SizeChanged += (s, a) => Recenter();

            Redraw();
            Recenter();
        }

        /// <summary>Called by the settings widget (which runs on a different UI thread).</summary>
        public void RefreshFromOtherThread()
        {
            var _ = Dispatcher.RunAsync(CoreDispatcherPriority.Normal, () => { Redraw(); Recenter(); });
        }

        void Redraw()
        {
            double scale = 1.0;
            try { scale = DisplayInformation.GetForCurrentView().RawPixelsPerViewPixel; } catch { }
            if (scale <= 0) scale = 1.0;
            WidgetCrosshair.Load().Draw(CrosshairCanvas, scale);
        }

        /// <summary>Ask Game Bar to put the middle of this widget in the middle of the screen.</summary>
        public async void Recenter()
        {
            if (widget == null) return;
            try { await widget.CenterWindowAsync(); } catch { }
        }
    }
}
