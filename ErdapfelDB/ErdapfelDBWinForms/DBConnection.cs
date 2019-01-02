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
        private static Dictionary<Type, string> TableForType = new Dictionary<Type, string>
        {
            { typeof(Anecdote), "ANEKDOTEN" },
            { typeof(Sorte), "ERDAEPFELSORTEN" },
            { typeof(Area), "GEBIETE" },
            { typeof(Recipe), "GERICHTE" },
            { typeof(Taste), "GESCHMAECKER" },
            { typeof(Shop), "GESCHAEFTE" }
        };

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
                cmd.CommandText = "ANT_MECH_LIST_TABLE_ENTRIES";
                if (TableForType.ContainsKey(i_type) == false)
                {
                    throw new NotImplementedException("TODO: implement generic GetAllModelsOfType for type: " + i_type);
                }
                cmd.Parameters.AddWithValue("TABLENAME", TableForType[i_type]);

                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader()) // execute
                {
                    while (rd.Read()) // read data
                    {
                        list.Add((BasicModel)Activator.CreateInstance(i_type, rd, false, 0));
                    }
                }
            }
            return list;
        }

        static public BasicModel GetItemForID (Type i_type, int i_id)
        {
            BasicModel model = null;
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = "ANT_MECH_GET_ALL_INFO_FOR_ITEM";
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.AddRange({ }); // TODO: google !
                if (TableForType.ContainsKey(i_type) == false)
                {
                    throw new NotImplementedException("TODO: implement generic GetAllModelsOfType for type: " + i_type);
                }
                cmd.Parameters.AddWithValue("TABLENAME", TableForType[i_type]);
                cmd.Parameters.AddWithValue("ID", i_id);

                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader()) // execute
                {
                    List<Sorte> sortes = new List<Sorte>();
                    while (rd.Read()) // read data
                    {
                        model = ((BasicModel)Activator.CreateInstance(i_type, rd, false, 0));
                        while (rd.NextResult())
                        {
                            while (rd.Read())
                            {
                                if (rd.GetString(0) == "ERDAEPFELSORTEN")
                                {
                                    Sorte sorte = new Sorte(rd, false, 1);
                                    sortes.Add(sorte);
                                }
                            }
                        }
                    }

                    if (i_type == typeof(Anecdote))
                    {
                        ((Anecdote)model).Sortes = sortes;
                    }
                }
            }
            Console.WriteLine("Item:\r\n" + model.ToString());
            return model;
        }
    }
}