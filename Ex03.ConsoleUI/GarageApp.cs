// $G$ SFN-004 (-4) The instruction was to print the license plates only without additional information.
// $G$ CSS-017 (-3) The main class should be called Program.
// $G$ SFN-003 (-4) The program does not cope as expected with incorrect input from database, should inform the user with the specific incorrect input.
// Program receives invalid input such as: negative energy %, car with 7 doors, empty wheel manufacturer, 
// $G$ SFN-999 (-8) The program lacks clear interaction with the user. Proper prompts, error messages, and confirmations should be provided.
// When entering an invalid input trying to add a car it just return to the main menu.
// $G$ SFN-999 (-20) The program doesn't fit the requirements of the constants in the instructions.
// Use of GAI (Generative AI).
// $G$ CSS-999 (-10) Spaces between methods are kept poorly throughout the solution.

using System;

namespace Ex03.ConsoleUI
{
    public class GarageApp
    {
        public static void Main()
        {
            ConsoleUI garageConsoleUI = new ConsoleUI();

            garageConsoleUI.Start();
        }
    }
}
