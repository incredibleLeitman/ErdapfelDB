using System;
using System.Collections.Generic;
using System.Data;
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

        private DBConnection()
        {
            /*if (!System.IO.File.Exists(System.IO.Directory.GetCurrentDirectory() + @"/mydatabase.db")) 
            {
                SQLiteConnection.CreateFile("mydatabase.db");
            }*/
        }

        static public List<BasicModel> GetAllModelsOfType(Type i_type)
        {
            List<BasicModel> list = new List<BasicModel>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                cmd.CommandType = CommandType.StoredProcedure;
                /* either map type to called stopro
                if (i_type == typeof(Anecdote))
                {
                    cmd.CommandText = "STOPRO_LIST_ANEKDOTEN";
                }
                else
                {
                    throw new NotImplementedException("TODO: implement generic GetAllModelsOfType for type: " + i_type);
                }*/
                // or map type to table for generic stopro
                cmd.CommandText = "STOPRO_LIST";
                if (i_type == typeof(Anecdote))
                {
                    cmd.Parameters.AddWithValue("TABLENAME", "ANEKDOTEN");
                }
                else
                {
                    throw new NotImplementedException("TODO: implement generic GetAllModelsOfType for type: " + i_type);
                }

                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader()) // execute
                {
                    while (rd.Read()) // read data
                    {
                        list.Add((BasicModel)Activator.CreateInstance(i_type, rd, false));
                    }
                }
            }
            return list;
        }

        static public List<Anecdote> GetAllAnecdotes () // STOPRO_LIST_ANEKDOTEN
        {
            List<Anecdote> list = new List<Anecdote>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = "STOPRO_LIST_ANEKDOTEN"; //parameterStatement.getQuery();
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.AddWithValue("SeqName", "SeqNameValue");

                //var returnParameter = cmd.Parameters.Add("@ReturnVal", SqlDbType.Int);
                //returnParameter.Direction = ParameterDirection.ReturnValue;

                conn.Open();
                //cmd.ExecuteNonQuery();
                //var result = returnParameter.Value;
                using (SqlDataReader rd = cmd.ExecuteReader()) // execute
                {
                    // read data
                    while (rd.Read())
                    {
                        /*Anecdote r = new Anecdote
                        {
                            Id = rd.GetInt32(0),
                            Title = rd.GetString(1)
                        };
                        list.Add(r);*/
                        list.Add(new Anecdote(rd));
                    }
                }
            }
            Console.WriteLine("Anecdotes:\r\n" + Anecdote.ToString(list));
            return list;
        }

        static public Anecdote GetAnecdoteForID (int i_id) //exec STOPRO_DETAIL @TABLENAME = 'ANEKDOTEN', @ID = 1
        {
            Anecdote dote = null;
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = "STOPRO_DETAIL";
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.AddRange({ }); // TODO: google !
                cmd.Parameters.AddWithValue("TABLENAME", "ANEKDOTEN");
                cmd.Parameters.AddWithValue("ID", i_id);

                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader()) // execute
                {
                    // read data
                    while (rd.Read())
                    {
                        dote = new Anecdote(rd, true);
                    }
                }
            }
            Console.WriteLine("Anecdote:\r\n" + Anecdote.ToString(dote));
            return dote;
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