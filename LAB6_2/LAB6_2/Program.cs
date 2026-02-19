using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Program
{
	static void Main()
	{
		List<Tool> tools = new List<Tool>
		{
			new Hammer("Молоток"),
			new Screwdriver("Викрутка"),
			new Saw("Пилка")
		};

		foreach (Tool tool in tools)
		{
			tool.Use();
		}
	}
}