using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Screwdriver : Tool
{
	public Screwdriver(string name) : base(name) { }

	public override void Use()
	{
		Console.WriteLine($"{Name} закручує гвинти.");
	}
}