using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _25f_Elagazasok
{
	internal class Program
	{

		static Random r = new Random(); // létrejön egy r nevű új randomszám-generátor
		static void Main(string[] args)
		{
			string a = "Hello! Mi a neved?";
			Console.WriteLine(a);
			string felhasznalo_neve = Console.ReadLine();
			Console.WriteLine("Szia " + felhasznalo_neve + "!");

			Console.WriteLine("Gondolok egy egész számra 1 és 10 között! Találd ki!");

			// 
			int a_szam = r.Next(1,11); // ez egy balról zárt, jobbról nyitott intervallum! Itt gondolt a véletlenszerű számra.
			string tipp = Console.ReadLine();
			int tipp_szam = int.Parse(tipp);


			if (a_szam < tipp_szam)
			{
				Console.WriteLine("Kisebb számra gondoltam. Kapsz még egy esélyt!");
				tipp = Console.ReadLine();
				tipp_szam = int.Parse(tipp);
				if (a_szam == tipp_szam)
				{
					Console.WriteLine("Talált!");
				}
				else 
				{
					Console.WriteLine("Nem Talált! Erre gondoltam: " + a_szam.ToString());
				}
			}
			else if (a_szam > tipp_szam)
			{
				Console.WriteLine("Nagyobb számra gondoltam. Kapsz még egy esélyt!");
				tipp = Console.ReadLine();
				tipp_szam = int.Parse(tipp);
				if (a_szam == tipp_szam)
				{
					Console.WriteLine("Talált!");
				}
				else
				{
					Console.WriteLine("Nem Talált! Erre gondoltam: " + a_szam.ToString());
				}

			}
			else
			{
				Console.WriteLine("Talált!");
			}

			
		}
	}
}
