using System;
using System.Collections.Generic;


namespace Ex03.GarageLogic
{
	public class FuelMotorcycle : Motorcycle
	{
		private const float k_FuelTankCapacity = 5.8f;
		private const FuelType k_FuelType = FuelType.Octan98;

		public FuelMotorcycle(string i_Model, string i_LicenseNumber) : base(i_Model, i_LicenseNumber, new FuelEngine(k_FuelType, k_FuelTankCapacity))
		{
		}
	}
}
