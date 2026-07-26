namespace MusicExperiments.AvaloniaUIDemo
{
    using Avalonia;
    using ReactiveUI.Avalonia;

    internal static class Program
    {
        [STAThread]
        internal static void Main(string[] args)
        {
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }

        internal static AppBuilder BuildAvaloniaApp()
        {
            return AppBuilder
                .Configure<MusicApplication>()
                .UsePlatformDetect()
                .UseReactiveUI(x => { });
        }
    }
}
