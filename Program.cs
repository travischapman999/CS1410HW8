using CarStuff;
using Utilities;

namespace Main
{
	public class Program
	{
		public static void Main()
		{
			Console.WriteLine("Please enter car model: ");
			Car car1 = new Car(Console.ReadLine());
			Console.WriteLine("Please enter a second car model: ");
			Car car2 = new Car(Console.ReadLine());
			car1.Accelerate();
			car2.Accelerate();
			CarUtilities.DisplayCar(car1);
			CarUtilities.DisplayCar(car2);
			car1.Accelerate();
			car2.Accelerate();
			CarUtilities.DisplayCar(car1);
			CarUtilities.DisplayCar(car2);
			car1.Brake();
			car2.Brake();
			CarUtilities.DisplayCar(car1);
			CarUtilities.DisplayCar(car2);
		}
	}
}