using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using ErdapfelDBWinForms.Models;

namespace ErdapfelDBWinForms
{
    public sealed class DBConnection
    {
        private static Dictionary<Type, string> TableForType = new Dictionary<Type, string>
        {
            { typeof(Anecdote), Constants.TAB_DOTES },
            { typeof(Sorte), Constants.TAB_SORTS },
            { typeof(Area), Constants.TAB_AREAS },
            { typeof(Recipe), Constants.TAB_RECIP },
            { typeof(Taste), Constants.TAB_TASTE },
            { typeof(Shop), Constants.TAB_STORE }
        };

        private static Dictionary<string, Type> TypeForTable = new Dictionary<string, Type>
        {
            { Constants.TAB_DOTES, typeof(Anecdote) },
            { Constants.TAB_SORTS, typeof(Sorte) },
            { Constants.TAB_AREAS, typeof(Area) },
            { Constants.TAB_RECIP, typeof(Recipe) },
            { Constants.TAB_TASTE, typeof(Taste) },
            { Constants.TAB_STORE, typeof(Shop) }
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

        static public List<T> GetAllModelsOfType<T>()
        {
            List<BasicModel> models = GetAllModelsOfType(typeof(T));
            return models.Cast<T>().ToList();
        }

        static public List<BasicModel> GetAllModelsOfType(Type i_type)
        {
            List<BasicModel> list = new List<BasicModel>();
            using (SqlConnection conn = new SqlConnection(Constants.ConnectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = Constants.SP_LIST;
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

        static public T GetItemForID<T>(int i_id)
        {
            BasicModel model = GetItemForID(typeof(T), i_id);
            return (T)Convert.ChangeType(model, typeof(T));
        }

        static public BasicModel GetItemForID (Type i_type, int i_id)
        {
            BasicModel model = null;
            using (SqlConnection conn = new SqlConnection(Constants.ConnectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = Constants.SP_DETAIL;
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
                    Dictionary<Type, List<BasicModel>> listForTypes = new Dictionary<Type, List<BasicModel>>
                    {
                        //{ typeof(Anecdote), new List<Anecdote>() }
                        { typeof(Anecdote), new List<BasicModel>() },
                        { typeof(Area), new List<BasicModel>() },
                        { typeof(Recipe), new List<BasicModel>() },
                        { typeof(Shop), new List<BasicModel>() },
                        { typeof(Sorte), new List<BasicModel>() },
                        { typeof(Taste), new List<BasicModel>() }
                    };
                    
                    while (rd.Read()) // read data
                    {
                        model = ((BasicModel)Activator.CreateInstance(i_type, rd, true, 0));
                        while (rd.NextResult())
                        {
                            while (rd.Read())
                            {
                                string tablename = rd.GetString(0);
                                if (TypeForTable.ContainsKey(tablename) == false)
                                {
                                    throw new NotImplementedException("TODO: implement generic GetAllModelsOfType for table: " + tablename);
                                }
                                Type type = TypeForTable[tablename];
                                listForTypes[type].Add((BasicModel)Activator.CreateInstance(type, rd, false, 1));
                            }
                        }
                    }

                    // TODO: use generic method?
                    if (i_type == typeof(Anecdote))
                    {
                        ((Anecdote)model).Sortes = listForTypes[typeof(Sorte)].Cast<Sorte>().ToList();
                    }
                    else if (i_type == typeof(Area))
                    {
                        ((Area)model).Sortes = listForTypes[typeof(Sorte)].Cast<Sorte>().ToList();
                    }
                    else if (i_type == typeof(Recipe))
                    {
                        ((Recipe)model).Anecdotes = listForTypes[typeof(Anecdote)].Cast<Anecdote>().ToList();
                        ((Recipe)model).Sortes = listForTypes[typeof(Sorte)].Cast<Sorte>().ToList();
                    }
                    else if (i_type == typeof(Shop))
                    {
                        ((Shop)model).Sortes = listForTypes[typeof(Sorte)].Cast<Sorte>().ToList();
                    }
                    else if (i_type == typeof(Sorte))
                    {
                        ((Sorte)model).Anecdotes = listForTypes[typeof(Anecdote)].Cast<Anecdote>().ToList();
                        ((Sorte)model).Areas = listForTypes[typeof(Area)].Cast<Area>().ToList();
                        ((Sorte)model).Recipes = listForTypes[typeof(Recipe)].Cast<Recipe>().ToList();
                        ((Sorte)model).Shops = listForTypes[typeof(Shop)].Cast<Shop>().ToList();
                        ((Sorte)model).Tastes = listForTypes[typeof(Taste)].Cast<Taste>().ToList();
                    }
                    else if (i_type == typeof(Taste))
                    {
                        ((Taste)model).Sortes = listForTypes[typeof(Sorte)].Cast<Sorte>().ToList();
                    }
                }
            }
            return model;
        }

        static public void InsertRecipe(Recipe i_recipe)
        {
            using (SqlConnection conn = new SqlConnection(Constants.ConnectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = Constants.SP_INSERT_RECIPE;
                cmd.Parameters.AddWithValue("NAME", i_recipe.Name);
                cmd.Parameters.AddWithValue("DAUER", i_recipe.Duration);
                cmd.Parameters.AddWithValue("SCHWIERIGKEIT", i_recipe.Difficulty);
                cmd.Parameters.AddWithValue("ANLEITUNG", i_recipe.Instructions);

                //cmd.Parameters.AddWithValue("STRING_ANEK", String.Join(",", i_recipe.Anecdotes));
                //cmd.Parameters.AddWithValue("STRING_ERD", String.Join(",", i_recipe.Sortes));
                string idstring = "";
                foreach (Anecdote dote in i_recipe.Anecdotes)
                {
                    idstring += dote.Id + ",";
                }
                if (idstring.Length > 0) idstring = idstring.Substring(0, idstring.Length - 1); // remove last ","
                cmd.Parameters.AddWithValue("STRING_ANEK", idstring);

                idstring = "";
                foreach (Sorte sorte in i_recipe.Sortes)
                {
                    idstring += sorte.Id + ",";
                }
                if (idstring.Length > 0) idstring = idstring.Substring(0, idstring.Length - 1); // remove last ","
                cmd.Parameters.AddWithValue("STRING_ERD", idstring);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine("updated: " + rows + " Rows.");
            }
        }

        static public void UpdateRecipe(Recipe i_recipe)
        {
            using (SqlConnection conn = new SqlConnection(Constants.ConnectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = Constants.SP_UPDATE_RECIPE;
                cmd.Parameters.AddWithValue("ID", i_recipe.Id);
                cmd.Parameters.AddWithValue("NAME", i_recipe.Name);
                cmd.Parameters.AddWithValue("DAUER", i_recipe.Duration);
                cmd.Parameters.AddWithValue("SCHWIERIGKEIT", i_recipe.Difficulty);
                cmd.Parameters.AddWithValue("ANLEITUNG", i_recipe.Instructions);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
            }
        }

        static public List<BasicModel> SearchForTaste(string i_text)
        {
            List<BasicModel> list = new List<BasicModel>();
            using (SqlConnection conn = new SqlConnection(Constants.ConnectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = Constants.SP_SEARCH_TASTE;
                cmd.Parameters.AddWithValue("NAME", i_text);

                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader()) // execute
                {
                    while (rd.Read()) // read data
                    {
                        list.Add((BasicModel)Activator.CreateInstance(typeof(Taste), rd, false, 0));
                    }
                }
            }
            return list;
        }
    }
}