using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using ErdapfelDBWinForms.Models;

namespace ErdapfelDBWinForms
{
    public sealed class DBConnection
    {
        //private static string DBString = System.IO.Directory.GetCurrentDirectory() + @"/mydatabase.db";
        private static string ConnectionString = @"Server=.\SQLExpress;Database=ErdapfelDB;Integrated Security=true;Trusted_Connection=true;";

        private static readonly Lazy<DBConnection> lazy = new Lazy<DBConnection>(() => new DBConnection());
        public static DBConnection Instance => lazy.Value;

        private DBConnection ()
        {
            /*if (!System.IO.File.Exists(System.IO.Directory.GetCurrentDirectory() + @"/mydatabase.db")) 
            {
                SQLiteConnection.CreateFile("mydatabase.db");
            }*/
        }

        static public List<Recipe> GetAllRecipes ()
        {
            using (SqlConnection db = new SqlConnection(ConnectionString))
            {
                List<Recipe> list = new List<Recipe>();
                try
                {
                    db.Open();
                    
                    SqlCommand cmd = new SqlCommand(@"select [ID], [NAME] from [REZEPTE]", db); // prepare SQL STMT
                    using (SqlDataReader rd = cmd.ExecuteReader()) // execute
                    {
                        // read data
                        while (rd.Read())
                        {
                            Recipe r = new Recipe
                            {
                                Id = rd.GetInt32(0),
                                Name = rd.GetString(1)
                            };
                            list.Add(r);
                        }
                    }
                }
                catch (Exception e) // TODO: catch specific exception and handle
                {
                    System.Windows.Forms.MessageBox.Show("Exception: " + e.ToString());
                }
                finally // in every case close and dispose db object
                {
                    db.Close();
                    db.Dispose();
                }
                return list;
            }
        }

        static public int Insert (string stuff)
        {
            using (SqlConnection db = new SqlConnection(ConnectionString))
            {
                int rows = 0; // rows contains count of affected rows
                try
                {
                    db.Open();

                    //SqlCommand cmd = new SqlCommand(@"insert into REZEPTE (ID, NAME) Values (@name)", db); // prepare SQL STMT
                    SqlCommand cmd = new SqlCommand(@"insert into REZEPTE (NAME) Values (@name)", db); // prepare SQL STMT
                    cmd.Parameters.AddWithValue("@name", stuff); // set params
                    rows = cmd.ExecuteNonQuery(); // execute
                }
                catch (Exception e) // TODO: catch specific exception and handle
                {
                    System.Windows.Forms.MessageBox.Show("Exception: " + e.ToString());
                }
                finally // in every case close and dispose db object
                {
                    db.Close();
                    db.Dispose();
                }
                return rows;
            }
        }

        static public int Update (string stuff)
        {
            using (SqlConnection db = new SqlConnection(ConnectionString))
            {
                int rows = 0; // rows contains count of affected rows
                try
                {
                    db.Open();

                    //SqlCommand cmd = new SqlCommand(@"SELECT[ID], [NAME] FROM [REZEPTE] WHERE [UnitPrice] > @price", db); // prepare SQL STMT
                    SqlCommand cmd = new SqlCommand(@"SELECT[ID], [NAME] FROM [REZEPTE] WHERE [UnitPrice] > @price", db); // prepare SQL STMT
                    cmd.Parameters.AddWithValue("@price", 100.0); // set params
                    using (SqlDataReader rd = cmd.ExecuteReader()) // execute
                    {
                        // read data
                        while (rd.Read())
                        {
                            Recipe r = new Recipe
                            {
                                Id = rd.GetInt32(0),
                                Name = rd.GetString(1)
                            };
                        }
                    }

                    cmd = new SqlCommand(@"UPDATE[Products] SET[ProductName] = @n WHERE[ProductID] = @ID", db);
                    cmd.Parameters.AddWithValue("@n", "I like Schoggi Schokolade");
                    cmd.Parameters.AddWithValue("@ID", 27);
                    rows = cmd.ExecuteNonQuery(); // execute
                }
                catch (Exception e) // TODO: catch specific exception and handle
                {
                    System.Windows.Forms.MessageBox.Show("Exception: " + e.ToString());
                }
                finally // in every case close and dispose db object
                {
                    db.Close();
                    db.Dispose();
                }
                return rows;
            }
        }
    }
}