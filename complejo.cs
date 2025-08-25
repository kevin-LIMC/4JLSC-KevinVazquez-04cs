using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4JLSC_KevinVazquez_04cs
{
	internal class complejo
	{
		public double real;
		public double imaginario;
	}

	public class NumerosComplejos
	{
		stacti void Main()
		{
			complejo p;
			complejo q;

			p = new complejo();
			q = new complejo();

			p.real = 4;
			p.imaginario = 10;

			q.real = -4;
			q.imaginario = 1;

			Console.WriteLine("p = {0} + {1}i", p.real, p.imaginario);
			Console.WriteLine("q = {0} + {1}i", q.real, q.imaginario);
		}
	}
}
