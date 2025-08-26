// SplashKit Usage Example: Draw a circle
// Opens a window, draws one blue circle, shows it for 3 seconds, and exits.
#include "splashkit.h"

int main()
{
    open_window("Draw Circle Example", 400, 300);
    clear_screen(COLOR_WHITE);
    draw_circle(COLOR_BLUE, 200, 150, 60);
    refresh_screen();
    delay(3000);
    return 0;
}
