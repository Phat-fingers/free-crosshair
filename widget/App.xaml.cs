using System;
using Microsoft.Gaming.XboxGameBar;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;

namespace FreeCrosshairWidget
{
    sealed partial class App : Application
    {
        // Each widget gets its own window (and UI thread). Both live in this one process,
        // so the settings widget can tell the crosshair widget to redraw.
        XboxGameBarWidget crosshairWidget;
        XboxGameBarWidget settingsWidget;

        internal static CrosshairWidget CrosshairPage;

        public App()
        {
            InitializeComponent();
            Suspending += OnSuspending;
        }

        protected override void OnActivated(IActivatedEventArgs args)
        {
            XboxGameBarWidgetActivatedEventArgs widgetArgs = null;
            if (args.Kind == ActivationKind.Protocol)
            {
                var protocolArgs = args as IProtocolActivatedEventArgs;
                if (protocolArgs != null && protocolArgs.Uri.Scheme.Equals("ms-gamebarwidget"))
                    widgetArgs = args as XboxGameBarWidgetActivatedEventArgs;
            }
            if (widgetArgs == null || !widgetArgs.IsLaunchActivation) return; // repeat activations: nothing to do

            var rootFrame = new Frame();
            rootFrame.NavigationFailed += OnNavigationFailed;
            Window.Current.Content = rootFrame;

            if (widgetArgs.AppExtensionId == "CrosshairSettings")
            {
                settingsWidget = new XboxGameBarWidget(widgetArgs, Window.Current.CoreWindow, rootFrame);
                rootFrame.Navigate(typeof(SettingsWidget), settingsWidget);
                Window.Current.Closed += (s, e) => settingsWidget = null;
            }
            else
            {
                crosshairWidget = new XboxGameBarWidget(widgetArgs, Window.Current.CoreWindow, rootFrame);
                rootFrame.Navigate(typeof(CrosshairWidget), crosshairWidget);
                Window.Current.Closed += (s, e) => { crosshairWidget = null; CrosshairPage = null; };
            }
            Window.Current.Activate();
        }

        /// <summary>Opened from the Start menu instead of Game Bar: show how to use it.</summary>
        protected override void OnLaunched(LaunchActivatedEventArgs e)
        {
            var rootFrame = Window.Current.Content as Frame;
            if (rootFrame == null)
            {
                rootFrame = new Frame();
                rootFrame.NavigationFailed += OnNavigationFailed;
                Window.Current.Content = rootFrame;
            }
            if (!e.PrelaunchActivated)
            {
                if (rootFrame.Content == null) rootFrame.Navigate(typeof(MainPage), e.Arguments);
                Window.Current.Activate();
            }
        }

        void OnNavigationFailed(object sender, NavigationFailedEventArgs e)
        {
            throw new Exception("Failed to load Page " + e.SourcePageType.FullName);
        }

        void OnSuspending(object sender, SuspendingEventArgs e)
        {
            var deferral = e.SuspendingOperation.GetDeferral();
            crosshairWidget = null;
            settingsWidget = null;
            deferral.Complete();
        }
    }
}
