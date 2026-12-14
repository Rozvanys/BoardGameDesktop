using System;
using System.Collections.Generic;
using System.Windows;

namespace BoardGameDesktop
{
	public partial class MainWindow : Window
	{
		private Statisztika stat;

		public MainWindow()
		{
			InitializeComponent();
		}

		private void Window_Loaded(object sender, RoutedEventArgs e)
		{
			try
			{
				stat = new Statisztika();
				tabla.ItemsSource = stat.Boardgames;
				kategoriakFeltoltese();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Nem sikerült betölteni az adatokat. " + ex.Message);
				Close();
			}
		}

		private void kategoriakFeltoltese()
		{
			List<string> kategoriak = new List<string>();
			foreach (BoardGame item in stat.Boardgames)
			{
				string kat = item.Category.Trim();
				if (kat != "" && !kategoriak.Contains(kat))
				{
					kategoriak.Add(kat);
				}
			}

			kategoriak.Sort();
			kategoria.ItemsSource = kategoriak;
		}

		private void felvetel_Click(object sender, RoutedEventArgs e)
		{
			if (nev.Text.Trim() == "" || kategoria.SelectedIndex == -1 || jatekosok.Text.Trim() == "")
			{
				MessageBox.Show("Minden mezőt ki kell tölteni!");
				return;
			}

			int szam;
			if (!int.TryParse(jatekosok.Text, out szam) || szam <= 0)
			{
				MessageBox.Show("A játékosok száma pozitív egész szám legyen!");
				return;
			}

			try
			{
				stat.felvetel(nev.Text.Trim(), kategoria.SelectedItem.ToString(), szam);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Nem sikerült a felvétel. " + ex.Message);
				return;
			}

			nev.Clear();
			kategoria.SelectedIndex = -1;
			jatekosok.Clear();

			try
			{
				stat.frissit();
				tabla.ItemsSource = stat.Boardgames;
				kategoriakFeltoltese();
				MessageBox.Show("A társasjáték felvétele sikerült!");
			}
			catch (Exception ex)
			{
				MessageBox.Show("A játékot elmentettük, de a táblázat frissítése nem sikerült. " + ex.Message);
			}
		}
	}
}