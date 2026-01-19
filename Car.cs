using System;
using System.Collections.Generic;
using System.Text;

namespace CarStuff
{
	public class Car
	{
		public string model { get; set; }
		public int speed { get; set; }
		public Car(string model)
		{
			this.model = model;
			this.speed = 0;
		}
		public void Accelerate()
		{
			this.speed += 10;
		}
		public void Brake()
		{
			this.speed -= 10;
			if (this.speed < 0)
			{
				this.speed = 0;
			}
		}
	}
}
