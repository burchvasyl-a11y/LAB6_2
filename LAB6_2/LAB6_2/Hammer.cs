using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

public class Hammer : Tool
{
	public Hammer(string name) : base(name) { }

	public override void Use()
	{
		Console.WriteLine($"{Name} забиває цвяхи.");
	}
}