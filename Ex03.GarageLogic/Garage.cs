using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Ex03.GarageLogic;

namespace Ex03.GarageLogic
{
    public class Garage
    {
        private Dictionary<string, VehicleInfo> m_Vehicles = new Dictionary<string, VehicleInfo>();
        private List<CustomerInfo> m_Customers = new List<CustomerInfo>();
		public Dictionary<string, VehicleInfo> VehiclesInGarage
		{
			get { return m_Vehicles; }
		}
		public void AddVehicleToVehiclesInfo(Vehicle i_Vehicle, CustomerInfo i_Customer, VehicleStatus i_Status)
        {
            VehicleInfo newVehicleInfo = new VehicleInfo(i_Vehicle, i_Customer, i_Status);
            m_Vehicles.Add(i_Vehicle.LicenseNumber, newVehicleInfo);
        }
		public void LoadVehiclesFromFile(string i_FilePath)
		{

			string[] lines = File.ReadAllLines(i_FilePath);
          
			foreach (string line in lines)
			{
							string[] vehicleData = line.Split(',');
																
							string vehicleType = vehicleData[0].Trim();
							string licensePlate = vehicleData[1].Trim();
							string modelName = vehicleData[2].Trim();

							Vehicle newVehicle = VehicleCreator.CreateVehicle(vehicleType, modelName, licensePlate);

							Dictionary<string, string> restProperties = newVehicle.CreatePropertiesDictionaryFromLine(vehicleData);

							newVehicle.UpdateVehicleProperties(restProperties);

							CustomerInfo customer = new CustomerInfo();
							customer.UpdateCustomerParams(restProperties);
							AddVehicleToVehiclesInfo(newVehicle, customer, VehicleStatus.InRepair);
			}
		}
		public bool IsVehicleExistInGarage(string i_LicenseNumber)
        {
            return m_Vehicles.ContainsKey(i_LicenseNumber);
        }
        public void ModifyVehicleStatus(string i_VehicleLicenseNumber, VehicleStatus i_NewStatus)
        {
            VehicleInfo vehicleInfo = GetVehicleInfo(i_VehicleLicenseNumber);
            vehicleInfo.SetVehicleStatus(i_NewStatus);
        }
        public VehicleInfo GetVehicleInfo(string i_LicenseNumber)
        {
            if (m_Vehicles.TryGetValue(i_LicenseNumber, out VehicleInfo vehicleInfo))
            {
                return vehicleInfo;
            }

            throw new ArgumentException(
                $"No vehicle found with license number '{i_LicenseNumber}'.",
                nameof(i_LicenseNumber)
            );
        }
        public void AddCustomer(CustomerInfo i_Customer)
        {
            m_Customers.Add(i_Customer);
        }
        public void RechargeVehicle(string i_LicenseNumber, float i_AmountToCharge)
        {
            VehicleInfo vehicleInfo = GetVehicleInfo(i_LicenseNumber);
            Vehicle vehicle = vehicleInfo.Vehicle;

            if (vehicle.Engine is ElectricEngine electricEngine)
            {
                electricEngine.AddEnergy(i_AmountToCharge);
            }
            else
            {
                throw new ArgumentException("This vehicle does not have an electric engine.");
            }
        }
        public Dictionary<string, VehicleInfo> GetVehiclesByStatus(VehicleStatus i_Status)
        {
            return m_Vehicles
                .Where(pair => pair.Value.VehicleStatus == i_Status)
                .ToDictionary(pair => pair.Key, pair => pair.Value);
        }
		public bool IsValidLicensePlate(string i_LicensePlate)
		{
			var parts = i_LicensePlate.Split('-');
            
			return (parts.Length == 3 && parts[0].Length == 2 && parts[1].Length == 3 && parts[2].Length == 2);
		}
        public bool IsValidVehicleModel(string i_VehicleModel)
        {
			if (string.IsNullOrWhiteSpace(i_VehicleModel))
			{
                throw new ArgumentException("Vehicle model cannot be empty or whitespace.");
			}
           
            //Here we can add more logic in the future. Currently we accept all cars models.
			return true;
		}

        public bool IsVehicleHasFuelEngine(string i_LicensePlate)
        {
            VehicleInfo vehicleInfo = GetVehicleInfo(i_LicensePlate);
            return vehicleInfo.Vehicle.Engine is FuelEngine;
        }
        public bool IsVehicleHasElectricEngine(string i_LicensePlate)
        {
			VehicleInfo vehicleInfo = GetVehicleInfo(i_LicensePlate);
			return vehicleInfo.Vehicle.Engine is ElectricEngine;
		}
	}
}