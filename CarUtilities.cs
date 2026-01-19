using System;
using System.Collections.Generic;
using System.Text;
using CarStuff;

namespace Utilities
{
	public static class CarUtilities
	{
		public static void DisplayCar(Car car)
		{
			Console.WriteLine($"Model: {car.model} | Speed: {car.speed}");
		}
	}
}
