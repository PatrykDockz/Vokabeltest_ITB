using System;
using System.Collections.Generic;
using System.IO;

namespace Vokabeltest
{
	internal class Vokabel
	{
		private readonly Dictionary<string, string> deutschEnglisch;
		private readonly Dictionary<string, string> deutschSpanisch;
		private readonly Random random;
        
        System.IO.File.ReadAllLines("H:\\Vokabeln.txt");
        dateiPfad = "Vokabeln.txt";

        public Vokabel(string dateiPfad)
		{
			deutschEnglisch = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			deutschSpanisch = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			random = new Random();

			string[] zeilen = File.ReadAllLines(dateiPfad);

			foreach (string zeile in zeilen)
			{
				if (string.IsNullOrWhiteSpace(zeile))
				{
					continue;
				}

				string[] teile = zeile.Split(';');
				if (teile.Length < 3)
				{
					teile = zeile.Split(',');
				}
				if (teile.Length < 3)
				{
					teile = zeile.Split('\t');
				}

				if (teile.Length < 3)
				{
					continue;
				}

				string deutsch = teile[0].Trim();
				string englisch = teile[1].Trim();
				string spanisch = teile[2].Trim();

				if (deutsch.Length == 0 || englisch.Length == 0 || spanisch.Length == 0)
				{
					continue;
				}

				deutschEnglisch[deutsch] = englisch;
				deutschSpanisch[deutsch] = spanisch;
			}
		}

		public void Ausgeben()
		{
			Console.WriteLine();
			Console.WriteLine("{0,-16} {1,-16} {2,-16}", "Deutsch", "Englisch", "Spanisch");
			Console.WriteLine(new string('-', 50));

			foreach (KeyValuePair<string, string> eintrag in deutschEnglisch)
			{
				string deutsch = eintrag.Key;
				string englisch = eintrag.Value;
				string spanisch = deutschSpanisch.ContainsKey(deutsch) ? deutschSpanisch[deutsch] : "-";

				Console.WriteLine("{0,-16} {1,-16} {2,-16}", deutsch, englisch, spanisch);
			}

			Console.WriteLine();
		}

		public int Abfrage(string sprache)
		{
			Dictionary<string, string> zielTabelle;

			if (sprache.Equals("englisch", StringComparison.OrdinalIgnoreCase))
			{
				zielTabelle = deutschEnglisch;
			}
			else if (sprache.Equals("spanisch", StringComparison.OrdinalIgnoreCase))
			{
				zielTabelle = deutschSpanisch;
			}
			else
			{
				Console.WriteLine("Unbekannte Sprachrichtung.");
				return 0;
			}

			List<string> woerter = new List<string>(zielTabelle.Keys);

			for (int i = woerter.Count - 1; i > 0; i--)
			{
				int j = random.Next(i + 1);
				string temp = woerter[i];
				woerter[i] = woerter[j];
				woerter[j] = temp;
			}

			int richtigeAntworten = 0;
			Console.WriteLine();
			Console.WriteLine("Abfrage Deutsch-{0}", char.ToUpper(sprache[0]) + sprache.Substring(1).ToLower());

			foreach (string deutsch in woerter)
			{
				Console.Write("Deutsch: {0} -> ", deutsch);
				string? eingabe = Console.ReadLine();

				if (eingabe != null &&
					eingabe.Trim().Equals(zielTabelle[deutsch], StringComparison.OrdinalIgnoreCase))
				{
					Console.WriteLine("Richtig!");
					richtigeAntworten++;
				}
				else
				{
					Console.WriteLine("Falsch. Richtig waere: {0}", zielTabelle[deutsch]);
				}
			}

			Console.WriteLine("Sie haben {0} richtige Antworten.", richtigeAntworten);
			Console.WriteLine();
			return richtigeAntworten;
		}
	}

	internal class Program
	{
		private static void Main()
		{
			const string dateiPfad = "vokabel.txt";

			if (!File.Exists(dateiPfad))
			{
				Console.WriteLine("Die Datei 'vokabel.txt' wurde nicht gefunden.");
				return;
			}

			Vokabel vokabeln = new Vokabel(dateiPfad);

			while (true)
			{
				Console.WriteLine("(1) Alle Vokabeln anzeigen");
				Console.WriteLine("(2) Vokabelabfrage Deutsch-Englisch");
				Console.WriteLine("(3) Vokabelabfrage Deutsch-Spanisch");
				Console.WriteLine("(4) Ende");
				Console.Write("Auswahl: ");

				string? auswahl = Console.ReadLine();
				Console.WriteLine();

				switch (auswahl)
				{
					case "1":
						vokabeln.Ausgeben();
						break;
					case "2":
						vokabeln.Abfrage("englisch");
						break;
					case "3":
						vokabeln.Abfrage("spanisch");
						break;
					case "4":
						return;
					default:
						Console.WriteLine("Ungueltige Auswahl. Bitte 1 bis 4 eingeben.\n");
						break;
				}
			}
		}
	}
}