using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public abstract class Tool
{
	public string Name { get; set; }

	public Tool(string name)
	{
		Name = name;
	}

	public abstract void Use();
}