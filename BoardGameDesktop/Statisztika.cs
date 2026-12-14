using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoardGameDesktop
{
    internal class Statisztika
    {

        private string connectionString;

        private List<BoardGame> boardgames;

		public List<BoardGame> Boardgames { get => boardgames; }

		public Statisztika()
        {
            this.connectionString = "server=localhost;database=boardgamedb;user=root;password='';";
            boardgames = boardgame();
        }

		public static void indit()
		{
			try
			{
				Statisztika stat = new Statisztika();
				stat.kiir();
			}
			catch (Exception ex)
			{
				Console.WriteLine("Nem sikerült betölteni az adatokat. " + ex.Message);
				Environment.ExitCode = 1;
			}
		}

		public List<BoardGame> boardgame()
        {
            List<BoardGame> boardGame = new List<BoardGame>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    Console.WriteLine("Adatbázis kapcsolat felépítve");
                    string query = "SELECT * FROM boardgames";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = reader.GetInt32("id");
                                string name = reader.GetString("name");
                                string category = reader.GetString("category");
                                int players = reader.GetInt32("players");

                                BoardGame boardGame1 = new BoardGame(id, name, category, players);
                                boardGame.Add(boardGame1);
                            }
                        }
                    }

                }
            } catch (Exception ex)
            {
                Console.WriteLine("Hiba történt az adatok betöltése közben: " + ex.Message);
            }

            return boardGame;
        }

        private BoardGame legtobbJatekos()
        {
            BoardGame max = boardgames[0];
            foreach (BoardGame item in boardgames)
            {
                if (item.Players > max.Players)
				{
					max = item;
				}
            }
			return max;
		}

        private int legalabbNegy(){
            int db = 0;
            foreach (BoardGame item in boardgames)
			{
				if (item.Players >= 4)
				{
					db++;
				}
			}
			return db;
		}

        private void KategoriaKereses() {
			Console.WriteLine("Adj meg egy kategóriát");
            string kategoria = Console.ReadLine();
            if (kategoria == null){
                return;
            }

            bool van = false;
			foreach (BoardGame item in boardgames)
			{
                if (item.Category.Trim().ToLower() == kategoria.Trim().ToLower()){ 
					Console.WriteLine(item.Name + " (" + item.Players + " fő)");
                    van = true;
                }


			}
            if (!van)
            {
                Console.WriteLine("Nincs ilyen kategóriájú játék.");
            }

            
		}
        public void kiir()
		{
			Console.WriteLine("A társasjátékok száma: " + boardgames.Count);
            if (boardgames.Count > 0){
                BoardGame max = legtobbJatekos();
				Console.WriteLine("A legtöbb játékossal játszó társasjáték:");
				Console.WriteLine("Azonosító: " + max.Id);
				Console.WriteLine("Név: " + max.Name);
				Console.WriteLine("Kategória: " + max.Category);
				Console.WriteLine("Játékosok száma: " + max.Players);
			}

			Console.WriteLine("A legalább 4 játékossal játszható játékok száma: " + legalabbNegy());
            KategoriaKereses();
		}

        public void felvetel(string name, string category, int players)
		{
			try
			{
				using (MySqlConnection connection = new MySqlConnection(connectionString))
				{
					connection.Open();
					Console.WriteLine("Adatbázis kapcsolat felépítve");
					string query = "INSERT INTO boardgames (name, category, players) VALUES (@name, @category, @players)";
					using (MySqlCommand command = new MySqlCommand(query, connection))
					{
						command.Parameters.AddWithValue("@name", name);
						command.Parameters.AddWithValue("@category", category);
						command.Parameters.AddWithValue("@players", players);
						command.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("Hiba történt az adatok felvétele közben: " + ex.Message);
			}
		}

        public void frissit() {
         boardgames = boardgame();
		}
	}
}
