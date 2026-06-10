using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Vokabeltest
{
	internal enum Sprache
	{
		Englisch,
		Spanisch
	}

	internal enum AbfrageModus
	{
		Freitext,
		MultipleChoice
	}

	internal class VokabelEintrag
	{
		public string Deutsch { get; }
		public string Englisch { get; set; }
		public string Spanisch { get; set; }
		public int FehlerZaehler { get; set; }

		public VokabelEintrag(string deutsch, string englisch, string spanisch)
		{
			Deutsch = deutsch;
			Englisch = englisch;
			Spanisch = spanisch;
			FehlerZaehler = 0;
		}

		public string Antwort(Sprache sprache)
		{
			return sprache == Sprache.Englisch ? Englisch : Spanisch;
		}
	}

	internal class AbfrageErgebnis
	{
		public int Fragen { get; set; }
		public int Richtig { get; set; }
		public int WiederholteFehler { get; set; }

		public int Falsch
		{
			get { return Fragen - Richtig; }
		}
	}

	internal class LernStatistik
	{
		private class SprachStatistik
		{
			public int Fragen { get; set; }
			public int Richtig { get; set; }
		}

		private readonly Dictionary<Sprache, SprachStatistik> sprachStats;

		public int Sitzungen { get; private set; }
		public int GesamtFragen { get; private set; }
		public int GesamtRichtig { get; private set; }

		public LernStatistik()
		{
			sprachStats = new Dictionary<Sprache, SprachStatistik>
			{
				{ Sprache.Englisch, new SprachStatistik() },
				{ Sprache.Spanisch, new SprachStatistik() }
			};
		}

		public void ErfasseAbfrage(Sprache sprache, AbfrageErgebnis ergebnis)
		{
			Sitzungen++;
			GesamtFragen += ergebnis.Fragen;
			GesamtRichtig += ergebnis.Richtig;

			sprachStats[sprache].Fragen += ergebnis.Fragen;
			sprachStats[sprache].Richtig += ergebnis.Richtig;
		}

		public void Anzeigen()
		{
			Console.WriteLine();
			Console.WriteLine("Statistik");
			Console.WriteLine(new string('-', 50));
			Console.WriteLine("Sitzungen: {0}", Sitzungen);
			Console.WriteLine("Gesamtfragen: {0}", GesamtFragen);
			Console.WriteLine("Gesamtrichtig: {0}", GesamtRichtig);

			double quote = GesamtFragen == 0 ? 0.0 : (double)GesamtRichtig / GesamtFragen * 100.0;
			Console.WriteLine("Gesamtquote: {0:0.0}%", quote);

			foreach (KeyValuePair<Sprache, SprachStatistik> eintrag in sprachStats)
			{
				double sprachQuote = eintrag.Value.Fragen == 0
					? 0.0
					: (double)eintrag.Value.Richtig / eintrag.Value.Fragen * 100.0;

				Console.WriteLine("{0}: {1}/{2} ({3:0.0}%)",
					eintrag.Key,
					eintrag.Value.Richtig,
					eintrag.Value.Fragen,
					sprachQuote);
			}

			Console.WriteLine();
		}
	}

	internal class Vokabel
	{
		private readonly List<VokabelEintrag> eintraege;
		private readonly Dictionary<string, VokabelEintrag> indexDeutsch;
		private readonly Random random;
		private readonly string dateiPfad;

		public int Anzahl
		{
			get { return eintraege.Count; }
		}

		public Vokabel(string dateiPfad)
		{
			this.dateiPfad = dateiPfad;
			eintraege = new List<VokabelEintrag>();
			indexDeutsch = new Dictionary<string, VokabelEintrag>(StringComparer.OrdinalIgnoreCase);
			random = new Random();

			Laden();
		}

		private void Laden()
		{
			if (!File.Exists(dateiPfad))
			{
				return;
			}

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

				if (indexDeutsch.ContainsKey(deutsch))
				{
					continue;
				}

				VokabelEintrag eintrag = new VokabelEintrag(deutsch, englisch, spanisch);
				eintraege.Add(eintrag);
				indexDeutsch[deutsch] = eintrag;
			}
		}

		public void Speichern()
		{
			List<string> zeilen = new List<string>();
			foreach (VokabelEintrag eintrag in eintraege.OrderBy(e => e.Deutsch, StringComparer.OrdinalIgnoreCase))
			{
				zeilen.Add(string.Format("{0};{1};{2}", eintrag.Deutsch, eintrag.Englisch, eintrag.Spanisch));
			}

			File.WriteAllLines(dateiPfad, zeilen);
		}

		public bool Hinzufuegen(string deutsch, string englisch, string spanisch)
		{
			if (indexDeutsch.ContainsKey(deutsch))
			{
				return false;
			}

			VokabelEintrag eintrag = new VokabelEintrag(deutsch, englisch, spanisch);
			eintraege.Add(eintrag);
			indexDeutsch[deutsch] = eintrag;
			return true;
		}

		public bool Entfernen(string deutsch)
		{
			if (!indexDeutsch.TryGetValue(deutsch, out VokabelEintrag eintrag))
			{
				return false;
			}

			eintraege.Remove(eintrag);
			indexDeutsch.Remove(deutsch);
			return true;
		}

		public void Ausgeben()
		{
			Console.WriteLine();
			Console.WriteLine("{0,-16} {1,-16} {2,-16} {3,-8}", "Deutsch", "Englisch", "Spanisch", "Fehler");
			Console.WriteLine(new string('-', 64));

			foreach (VokabelEintrag eintrag in eintraege.OrderBy(e => e.Deutsch, StringComparer.OrdinalIgnoreCase))
			{
				Console.WriteLine(
					"{0,-16} {1,-16} {2,-16} {3,-8}",
					eintrag.Deutsch,
					eintrag.Englisch,
					eintrag.Spanisch,
					eintrag.FehlerZaehler);
			}

			Console.WriteLine();
		}

		public AbfrageErgebnis Abfrage(Sprache sprache, AbfrageModus modus, int anzahlFragen, bool nurSchwierige, bool wiederholeFalsche)
		{
			List<VokabelEintrag> kandidaten = nurSchwierige
				? eintraege.Where(e => e.FehlerZaehler > 0).ToList()
				: new List<VokabelEintrag>(eintraege);

			AbfrageErgebnis ergebnis = new AbfrageErgebnis();

			if (kandidaten.Count == 0)
			{
				Console.WriteLine("Keine passenden Vokabeln fuer diese Abfrage vorhanden.");
				return ergebnis;
			}

			Mischen(kandidaten);

			if (anzahlFragen <= 0 || anzahlFragen > kandidaten.Count)
			{
				anzahlFragen = kandidaten.Count;
			}

			Queue<VokabelEintrag> falschQueue = new Queue<VokabelEintrag>();

			Console.WriteLine();
			Console.WriteLine("Abfrage Deutsch-{0} ({1})", sprache, modus);
			Console.WriteLine(new string('-', 50));

			for (int i = 0; i < anzahlFragen; i++)
			{
				VokabelEintrag eintrag = kandidaten[i];
				bool richtig = FrageStellen(eintrag, sprache, modus);

				ergebnis.Fragen++;
				if (richtig)
				{
					ergebnis.Richtig++;
					if (eintrag.FehlerZaehler > 0)
					{
						eintrag.FehlerZaehler--;
					}
				}
				else
				{
					eintrag.FehlerZaehler++;
					if (wiederholeFalsche)
					{
						falschQueue.Enqueue(eintrag);
					}
				}
			}

			while (wiederholeFalsche && falschQueue.Count > 0)
			{
				VokabelEintrag eintrag = falschQueue.Dequeue();
				ergebnis.WiederholteFehler++;

				Console.WriteLine();
				Console.WriteLine("Wiederholung fuer: {0}", eintrag.Deutsch);

				if (FrageStellen(eintrag, sprache, modus))
				{
					ergebnis.Richtig++;
					if (eintrag.FehlerZaehler > 0)
					{
						eintrag.FehlerZaehler--;
					}
				}
				else
				{
					eintrag.FehlerZaehler++;
				}

				ergebnis.Fragen++;
			}

			Console.WriteLine();
			Console.WriteLine("Abfrage beendet: {0}/{1} richtig", ergebnis.Richtig, ergebnis.Fragen);
			Console.WriteLine("Zusatzfragen aus Wiederholungen: {0}", ergebnis.WiederholteFehler);
			Console.WriteLine();

			return ergebnis;
		}

		private bool FrageStellen(VokabelEintrag eintrag, Sprache sprache, AbfrageModus modus)
		{
			string loesung = eintrag.Antwort(sprache);
			Console.WriteLine("Deutsch: {0}", eintrag.Deutsch);

			if (modus == AbfrageModus.Freitext)
			{
				Console.Write("Antwort: ");
				string eingabe = (Console.ReadLine() ?? string.Empty).Trim();

				bool richtig = eingabe.Equals(loesung, StringComparison.OrdinalIgnoreCase);
				if (richtig)
				{
					Console.WriteLine("Richtig.");
				}
				else
				{
					Console.WriteLine("Falsch. Richtig waere: {0}", loesung);
				}

				return richtig;
			}

			List<string> optionen = ErzeugeOptionen(sprache, loesung, 4);
			for (int i = 0; i < optionen.Count; i++)
			{
				Console.WriteLine("({0}) {1}", i + 1, optionen[i]);
			}

			int auswahl = LeseGanzzahl("Auswahl (1-4): ", 1, optionen.Count);
			bool korrekt = optionen[auswahl - 1].Equals(loesung, StringComparison.OrdinalIgnoreCase);

			if (korrekt)
			{
				Console.WriteLine("Richtig.");
			}
			else
			{
				Console.WriteLine("Falsch. Richtig waere: {0}", loesung);
			}

			return korrekt;
		}

		private List<string> ErzeugeOptionen(Sprache sprache, string loesung, int zielAnzahl)
		{
			HashSet<string> optionen = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
			{
				loesung
			};

			List<string> antworten = eintraege
				.Select(e => e.Antwort(sprache))
				.Where(a => !a.Equals(loesung, StringComparison.OrdinalIgnoreCase))
				.ToList();

			Mischen(antworten);

			foreach (string antwort in antworten)
			{
				if (optionen.Count >= zielAnzahl)
				{
					break;
				}

				optionen.Add(antwort);
			}

			List<string> liste = optionen.ToList();
			Mischen(liste);
			return liste;
		}

		private void Mischen<T>(IList<T> liste)
		{
			for (int i = liste.Count - 1; i > 0; i--)
			{
				int j = random.Next(i + 1);
				T temp = liste[i];
				liste[i] = liste[j];
				liste[j] = temp;
			}
		}

		private static int LeseGanzzahl(string prompt, int min, int max)
		{
			while (true)
			{
				Console.Write(prompt);
				string eingabe = Console.ReadLine() ?? string.Empty;

				if (int.TryParse(eingabe, out int wert) && wert >= min && wert <= max)
				{
					return wert;
				}

				Console.WriteLine("Bitte eine Zahl zwischen {0} und {1} eingeben.", min, max);
			}
		}
	}

	internal class Program
	{
		private static void Main()
		{
			const string dateiPfad = "vokabel.txt";
			Vokabel vokabeln = new Vokabel(dateiPfad);
			LernStatistik statistik = new LernStatistik();

			Console.WriteLine("Vokabeltrainer gestartet. Geladene Vokabeln: {0}", vokabeln.Anzahl);

			while (true)
			{
				Console.WriteLine("(1) Alle Vokabeln anzeigen");
				Console.WriteLine("(2) Abfrage Deutsch-Englisch");
				Console.WriteLine("(3) Abfrage Deutsch-Spanisch");
				Console.WriteLine("(4) Vokabel hinzufuegen");
				Console.WriteLine("(5) Vokabel loeschen");
				Console.WriteLine("(6) Datei speichern");
				Console.WriteLine("(7) Statistik anzeigen");
				Console.WriteLine("(8) Ende");
				Console.Write("Auswahl: ");

				string auswahl = (Console.ReadLine() ?? string.Empty).Trim();
				Console.WriteLine();

				switch (auswahl)
				{
					case "1":
						vokabeln.Ausgeben();
						break;
					case "2":
						StarteAbfrage(vokabeln, statistik, Sprache.Englisch);
						break;
					case "3":
						StarteAbfrage(vokabeln, statistik, Sprache.Spanisch);
						break;
					case "4":
						VokabelHinzufuegen(vokabeln);
						break;
					case "5":
						VokabelLoeschen(vokabeln);
						break;
					case "6":
						vokabeln.Speichern();
						Console.WriteLine("Datei gespeichert.\n");
						break;
					case "7":
						statistik.Anzeigen();
						break;
					case "8":
						vokabeln.Speichern();
						Console.WriteLine("Programm beendet. Daten wurden gespeichert.");
						return;
					default:
						Console.WriteLine("Ungueltige Auswahl. Bitte 1 bis 8 eingeben.\n");
						break;
				}
			}
		}

		private static void StarteAbfrage(Vokabel vokabeln, LernStatistik statistik, Sprache sprache)
		{
			if (vokabeln.Anzahl == 0)
			{
				Console.WriteLine("Keine Vokabeln vorhanden. Erst Vokabeln hinzufuegen.\n");
				return;
			}

			AbfrageModus modus = LeseAbfrageModus();
			int maxFragen = vokabeln.Anzahl;
			int anzahl = LeseGanzzahl("Wie viele Fragen? (1-" + maxFragen + "): ", 1, maxFragen);
			bool nurSchwierige = LeseJaNein("Nur schwierige Vokabeln (mit Fehlern) nutzen? (j/n): ");
			bool wiederholen = LeseJaNein("Falsche Antworten wiederholen? (j/n): ");

			AbfrageErgebnis ergebnis = vokabeln.Abfrage(sprache, modus, anzahl, nurSchwierige, wiederholen);
			if (ergebnis.Fragen > 0)
			{
				statistik.ErfasseAbfrage(sprache, ergebnis);
			}
		}

		private static void VokabelHinzufuegen(Vokabel vokabeln)
		{
			Console.Write("Deutsch: ");
			string deutsch = (Console.ReadLine() ?? string.Empty).Trim();

			Console.Write("Englisch: ");
			string englisch = (Console.ReadLine() ?? string.Empty).Trim();

			Console.Write("Spanisch: ");
			string spanisch = (Console.ReadLine() ?? string.Empty).Trim();

			if (deutsch.Length == 0 || englisch.Length == 0 || spanisch.Length == 0)
			{
				Console.WriteLine("Eingabe unvollstaendig.\n");
				return;
			}

			if (vokabeln.Hinzufuegen(deutsch, englisch, spanisch))
			{
				Console.WriteLine("Vokabel hinzugefuegt.\n");
			}
			else
			{
				Console.WriteLine("Diese deutsche Vokabel existiert bereits.\n");
			}
		}

		private static void VokabelLoeschen(Vokabel vokabeln)
		{
			Console.Write("Welche deutsche Vokabel loeschen? ");
			string deutsch = (Console.ReadLine() ?? string.Empty).Trim();

			if (vokabeln.Entfernen(deutsch))
			{
				Console.WriteLine("Vokabel geloescht.\n");
			}
			else
			{
				Console.WriteLine("Vokabel nicht gefunden.\n");
			}
		}

		private static AbfrageModus LeseAbfrageModus()
		{
			Console.WriteLine("Modus: (1) Freitext  (2) Multiple Choice");
			int auswahl = LeseGanzzahl("Auswahl: ", 1, 2);
			return auswahl == 1 ? AbfrageModus.Freitext : AbfrageModus.MultipleChoice;
		}

		private static bool LeseJaNein(string prompt)
		{
			while (true)
			{
				Console.Write(prompt);
				string eingabe = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();

				if (eingabe == "j" || eingabe == "ja")
				{
					return true;
				}
				if (eingabe == "n" || eingabe == "nein")
				{
					return false;
				}

				Console.WriteLine("Bitte mit j oder n antworten.");
			}
		}

		private static int LeseGanzzahl(string prompt, int min, int max)
		{
			while (true)
			{
				Console.Write(prompt);
				string eingabe = Console.ReadLine() ?? string.Empty;

				if (int.TryParse(eingabe, out int wert) && wert >= min && wert <= max)
				{
					return wert;
				}

				Console.WriteLine("Bitte eine Zahl zwischen {0} und {1} eingeben.", min, max);
			}
		}
	}
}