// SplashKit Usage Example: Draw a circle
// Opens a window, draws one blue circle, shows it for 3 seconds, and exits.
using SplashKitSDK;

Window w = new Window("Draw Circle Example", 400, 300);
SplashKit.ClearScreen(Color.White);
SplashKit.DrawCircle(Color.Blue, 200, 150, 60);
SplashKit.RefreshScreen();
SplashKit.Delay(3000);
