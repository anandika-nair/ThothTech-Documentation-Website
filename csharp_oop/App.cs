using SplashKitSDK;

namespace DrawCircleExample
{
    internal class App
    {
        private readonly Window _window;

        public App()
        {
            _window = new Window("Draw Circle Example", 400, 300);
        }

        public void Run()
        {
            SplashKit.ClearScreen(Color.White);
            SplashKit.DrawCircle(Color.Blue, 200, 150, 60);
            SplashKit.RefreshScreen();
            SplashKit.Delay(3000);
        }
    }
}
