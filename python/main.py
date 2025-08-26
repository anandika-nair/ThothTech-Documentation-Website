# SplashKit Usage Example: Draw a circle
# Opens a window, draws one blue circle, shows it for 3 seconds, and exits.
from splashkit import *

open_window("Draw Circle Example", 400, 300)
clear_screen(ColorWhite)
draw_circle(ColorBlue, 200, 150, 60)
refresh_screen()
delay(3000)
