using System;
using System.Linq;
using Ex03.GarageLogic;

namespace Ex03.ConsoleUI
{
    public static class InputValidator
    {
        public static MenuChoice GetValidMenuChoice()
        {
            int numOfChoices = Enum.GetValues(typeof(MenuChoice)).Length;

            while (true)
            {
                Console.Write($"Please choose a number between 1 and {numOfChoices}: ");
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int userChoice) && Enum.IsDefined(typeof(MenuChoice), userChoice))
                {
                    return (MenuChoice)userChoice;
                }

                Console.WriteLine("Invalid input, please try again.");
            }
        }

        public static string GetNonEmptyString(string i_Prompt)
        {
            while (true)
            {
                Console.WriteLine(i_Prompt);
                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input!;
                }

                Console.WriteLine("Input cannot be empty. Please try again.");
            }
        }

        public static string GetLicenseNumber(Garage i_Garage)
        {
			string inputLicenseNumber = GetNonEmptyString("Please enter the vehicle's license number:");
			if (!i_Garage.IsValidLicensePlate(inputLicenseNumber))
			{
				throw new ArgumentException("License must be in format NN-NNN-NN (only digits and two hyphens).");
			}
			return inputLicenseNumber;
		}
        public static string GetVehicleModel(Garage i_Garage)
        {
			string inputVehicleModel = GetNonEmptyString("Please enter the vehicle's model:");

			if (!i_Garage.IsValidVehicleModel(inputVehicleModel))
			{
                throw new ArgumentException("This model is invalid.");
			}
			return inputVehicleModel;

		}
		public static int GetValidIntInRange(string i_Prompt, int i_Min, int i_Max)
        {
            while (true)
            {
                Console.WriteLine(i_Prompt);
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int choice) && choice >= i_Min && choice <= i_Max)
                {
                    return choice;
                }

                Console.WriteLine("Invalid choice, try again.");
            }
        }
        public static float GetPositiveFloat(string i_Prompt)
        {
            while (true)
            {
                Console.WriteLine(i_Prompt);
                string? input = Console.ReadLine();

                if (float.TryParse(input, out float value) && value > 0)
                {
                    return value;
                }

                Console.WriteLine("Invalid amount. Please enter a positive number.");
            }
        }
        public static TEnum GetValidEnumFromUser<TEnum>(string i_Prompt) where TEnum : struct, Enum
        {
            bool isEnumValueValid = false;
            TEnum selectedEnumValue = default;

            while (!isEnumValueValid)
            {
                Console.WriteLine($"{i_Prompt} ({string.Join("/", Enum.GetNames(typeof(TEnum)))})");
                string? userInput = Console.ReadLine()?.Trim();

                if (Enum.TryParse<TEnum>(userInput, true, out selectedEnumValue) && Enum.IsDefined(typeof(TEnum), selectedEnumValue))
                {
                    isEnumValueValid = true;
                }
                else
                {
                    Console.WriteLine("❌ Invalid value. Please try again.");
                }
            }

            return selectedEnumValue;
        }
    }
}