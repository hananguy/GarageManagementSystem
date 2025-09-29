using System;
using System.Collections.Generic;
using Ex03.GarageLogic;

namespace Ex03.ConsoleUI
{
    // $G$ DSN-001 (-10) The UI must not know specific types and their properties concretely! 
	// Hard coding the additional properties is considered bad practice (.Contains("numberofdoors")).
    // It means that when adding a new type you'll have to change the code here too!

    public class ConsoleUIHelper
	{
		public void PrintMenu()
		{
			Console.WriteLine("=== Garage Management System ===");
			Console.WriteLine("1. Load vehicles from file");
			Console.WriteLine("2. Add New Vehicle");
			Console.WriteLine("3. Show All Vehicles");
			Console.WriteLine("4. Show Vehicles by Status");
			Console.WriteLine("5. Update Vehicle Status");
			Console.WriteLine("6. Refuel Vehicle");
			Console.WriteLine("7. Recharge Vehicle");
			Console.WriteLine("8. Inflate Vehicle Wheels");
			Console.WriteLine("9. Show Vehicle details");
			Console.WriteLine("10. Exit");
		}
		public MenuChoice ReadValidOption() => InputValidator.GetValidMenuChoice();
		public string GetLicenseNumberFromUser(Garage i_Garage) => InputValidator.GetLicenseNumber(i_Garage);
		public string GetVehicleModelFromUser(Garage i_Garage) => InputValidator.GetVehicleModel(i_Garage);
		public Dictionary<string, string> GetParametersFromUser(Dictionary<string, string> paramTemplate)
		{
			Dictionary<string, string> userInputs = new();

			foreach (var param in paramTemplate)
			{
				string key = param.Key;
				string prompt = param.Value;
				string input = string.Empty;
				bool isValid = false;

				while (!isValid)
				{
                    // $G$ DSN-007 (-5) This method is too long, should be divided into several methods.
                    Console.WriteLine(prompt);

					if (key.ToLower().Contains("percentage") || key.ToLower().Contains("air") || key.ToLower().Contains("capacity"))
					{
						input = Console.ReadLine()?.Trim() ?? string.Empty;

						if (!float.TryParse(input, out float number) || number < 0)
						{
							throw new FormatException("Please enter a valid positive number.");
						}
					}
					else if (key.ToLower().Contains("hazard"))
					{
						input = Console.ReadLine()?.Trim().ToLower() ?? string.Empty;

						if (input != "yes" && input != "no")
						{
							throw new ArgumentException("Please answer Yes or No.");
						}
					}
					else if (key.ToLower().Contains("license"))
					{
						var licenseType = InputValidator.GetValidEnumFromUser<LicenseType>(prompt);
						input = licenseType.ToString();
					}
					else if (key.ToLower().Contains("fuel"))
					{
						var fuelType = InputValidator.GetValidEnumFromUser<FuelType>(prompt);
						input = fuelType.ToString();
					}
					else if (key.ToLower().Contains("phone"))
					{
						input = Console.ReadLine()?.Trim() ?? string.Empty;

						if (!input.All(char.IsDigit) || input.Length < 7 || input.Length > 15)
						{
							throw new ArgumentException("Phone number must contain only digits (7–15 digits).");
						}
					}
					else if (key.ToLower().Contains("color"))
					{
						var colors = Enum.GetValues(typeof(CarColor));

						for (int i = 0; i < colors.Length; i++)
						{
							Console.WriteLine($"{i + 1}. {colors.GetValue(i)}");
						}

						int choice = InputValidator.GetValidIntInRange("Enter number for car color:", 1, colors.Length);
						input = colors.GetValue(choice - 1).ToString();

						Console.WriteLine($"Car color set to: {input}");
					}
					else if (key.ToLower().Contains("numberofdoors"))
					{
						input = Console.ReadLine()?.Trim() ?? string.Empty;

						if (!int.TryParse(input, out int doors) || doors < Car.k_MinDoors || doors > Car.k_MaxDoors)
						{
							throw new ValueRangeException(Car.k_MinDoors, Car.k_MaxDoors, doors);
						}
					}
					else
					{
						input = Console.ReadLine()?.Trim() ?? string.Empty;
						if (string.IsNullOrWhiteSpace(input))
						{
							throw new ArgumentException("Input cannot be empty.");
						}
					}

					isValid = true;
					userInputs[key] = input;
				}
			}

				return userInputs;
		}
		public void PrintVehicleTypes(List<string> i_VehicleTypes)
		{
			for (int vehicleTypeIndex = 0; vehicleTypeIndex < i_VehicleTypes.Count; vehicleTypeIndex++)
			{
				Console.WriteLine($"{vehicleTypeIndex + 1}: {i_VehicleTypes[vehicleTypeIndex]}");
			}
		}
		public void PrintVehicleStatuses()
		{
			int statusIndex = 1;

			foreach (VehicleStatus status in Enum.GetValues(typeof(VehicleStatus)))
			{
				Console.WriteLine($"{statusIndex++} - {status}");
			}
		}
		public void LoadVehiclesFromFile(Garage i_Garage, string i_FilePath)
		{
				i_Garage.LoadVehiclesFromFile(i_FilePath);
				Console.WriteLine("Vehicles loaded from file successfully.");
		}
		public void AddNewVehicle(Garage i_Garage)
		{
				string license = GetLicenseNumberFromUser(i_Garage);

				if (i_Garage.IsVehicleExistInGarage(license))
				{
					Console.WriteLine("Vehicle already exists in the garage.");
					i_Garage.ModifyVehicleStatus(license, VehicleStatus.InRepair);
				}
				else
				{ 
					PrintVehicleTypes(VehicleCreator.SupportedTypes);
					int choice = InputValidator.GetValidIntInRange("Please choose which type of vehicle you would like to bring: ", 1, VehicleCreator.SupportedTypes.Count);
					string type = VehicleCreator.SupportedTypes[choice - 1];
					string model = GetVehicleModelFromUser(i_Garage);
					Vehicle vehicle = VehicleCreator.CreateVehicle(type, model, license);

					vehicle.UpdateVehicleProperties(GetParametersFromUser(vehicle.CreateParametersDictForUser()));

					CustomerInfo customer = new CustomerInfo();
					Dictionary<string, string> customerInputs = GetParametersFromUser(customer.CreateParametersDictForUser());

					customer.UpdateCustomerParams(customerInputs);
					i_Garage.AddCustomer(customer);
					i_Garage.AddVehicleToVehiclesInfo(vehicle, customer, VehicleStatus.InRepair);
					Console.WriteLine("New vehicle added successfully.");
				}
		}
		public void ShowAllVehicles(Garage i_Garage)
		{
			foreach (KeyValuePair<string, VehicleInfo> vehiclePair in i_Garage.VehiclesInGarage)
			{
				Console.WriteLine(vehiclePair.Value.ToString());
			}
		}
		public void UpdateVehicleStatus(Garage i_Garage)
		{
			string license = GetLicenseNumberFromUser(i_Garage);

			if (!i_Garage.IsVehicleExistInGarage(license))
			{ 
				throw new ArgumentException("Vehicle doesn't exist in the garage.");
			}

			Console.WriteLine("Please select the new status:");
			PrintVehicleStatuses();
			int choice = InputValidator.GetValidIntInRange("Your Choice: ", 1, Enum.GetValues(typeof(VehicleStatus)).Length);

			i_Garage.ModifyVehicleStatus(license, (VehicleStatus)choice);
		}
		public void InflateAirPressureToMax(Garage i_Garage)
		{
			string license = GetLicenseNumberFromUser(i_Garage);
			if (!i_Garage.IsVehicleExistInGarage(license))
			{
				throw new ArgumentException("Vehicle not found in the garage.");
			}

			var wheels = i_Garage.GetVehicleInfo(license).Vehicle.Wheels;

			foreach (var wheel in wheels)
			{
				wheel.InflateToMax();
			}

			Console.WriteLine("All wheels inflated to max air pressure.");
			Console.WriteLine("Current air pressures of each wheel:");

			int i = 1;
			foreach (var wheel in wheels)
			{
				Console.WriteLine($"Wheel {i}: Manufacturer: {wheel.ManufacturerName}, Current Air Pressure: {wheel.CurrentAirPressure} / Max Air Pressure: {wheel.MaxAirPressure}");
				i++;
			}
		}
		public void ShowVehicleDetails(Garage i_Garage)
		{
			string license = GetLicenseNumberFromUser(i_Garage);
			if (!i_Garage.IsVehicleExistInGarage(license))
			{
				throw new ArgumentException("Vehicle not found in the garage.");
			}

			VehicleInfo info = i_Garage.GetVehicleInfo(license);

			Console.WriteLine(info.Vehicle.GetDetails());
			Console.WriteLine($"Owner name: {info.Owner.PersonName}");
			Console.WriteLine($"Owner phone: {info.Owner.PhoneNumber}");
			Console.WriteLine($"Vehicle status: {info.VehicleStatus}");
		}
		public void RefuelVehicle(Garage i_Garage)
		{
			string licenseNumber = GetLicenseNumberFromUser(i_Garage);

			if (!i_Garage.IsVehicleExistInGarage(licenseNumber))
			{
				throw new ArgumentException("Vehicle not found in the garage.");
			}

			VehicleInfo vehicleInfo = i_Garage.GetVehicleInfo(licenseNumber);

			if(i_Garage.IsVehicleHasFuelEngine(licenseNumber) == false)
			{
				Console.WriteLine("This vehicle does not support refueling with fuel.");
			}

			else
			{

				FuelEngine fuelEngine = vehicleInfo.Vehicle.Engine as FuelEngine;
				Console.WriteLine("Available fuel types:");
				int i = 1;

				foreach (string fuelTypeName in Enum.GetNames(typeof(FuelType)))
				{
					Console.WriteLine($"{i++}. {fuelTypeName}");
				}

				var fuelTypes = Enum.GetValues(typeof(FuelType));
				FuelType selectedFuelType = (FuelType)InputValidator.GetValidIntInRange("Enter number for car color:", 1, fuelTypes.Length);

				if (selectedFuelType != fuelEngine.FuelType)
				{
					Console.WriteLine($"This vehicle requires {fuelEngine.FuelType}, you entered {selectedFuelType}.");
					return;
				}	

				float fuelAmount = InputValidator.GetPositiveFloat("Enter amount to refuel (liters):");

				try
				{
					fuelEngine.AddEnergy(fuelAmount);
					Console.WriteLine("Vehicle refueled successfully.");
				}
				catch (Exception ex)
				{
					throw new ArgumentException(ex.Message);
				}
			}
		}
		public void RechargeVehicle(Garage i_Garage)
		{
			string licenseNumber = GetLicenseNumberFromUser(i_Garage);

			if (!i_Garage.IsVehicleExistInGarage(licenseNumber))
			{
				throw new ArgumentException("Vehicle not found in the garage.");
			}

			VehicleInfo info = i_Garage.GetVehicleInfo(licenseNumber);
	
			if (i_Garage.IsVehicleHasElectricEngine(licenseNumber) == false)
			{
				Console.WriteLine("This vehicle does not support refueling with fuel.");
			}
			else
			{
				float amount = InputValidator.GetPositiveFloat("Enter amount of charge to add (in hours):");
				try
				{
					i_Garage.RechargeVehicle(licenseNumber, amount);
					Console.WriteLine("Vehicle recharged successfully.");
				}
				catch (Exception ex)
				{
					throw new ArgumentException(ex.Message);
				}
			}
		}
		public void ShowVehiclesByStatus(Garage garage)
		{
				Console.WriteLine("Select vehicle status to filter:");
				PrintVehicleStatuses();
				int choice = InputValidator.GetValidIntInRange("Your choice: ", 1, Enum.GetValues(typeof(VehicleStatus)).Length);
				
				foreach (var info in garage.GetVehiclesByStatus((VehicleStatus)choice).Values)
				{ 
					Console.WriteLine(info.ToString());
				}
		}
	}
}
