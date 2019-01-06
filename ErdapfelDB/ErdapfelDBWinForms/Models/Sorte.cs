using System;
using System.Collections.Generic;

namespace ErdapfelDBWinForms.Models
{
    public class Sorte : BasicModel
    {
        public string Name { get; set; }
        public string Attribute { get; set; }
        public int Weight { get; set; }
        public int Size { get; set; }
        public List<Area> Areas { get; set; }
        public List<Anecdote> Anecdotes { get; set; }
        public List<Recipe> Recipes { get; set; }
        public List<Shop> Shops { get; set; }
        public List<Taste> Tastes { get; set; }

        public Sorte (System.Data.SqlClient.SqlDataReader i_rd, bool i_readDetails = false, int i_idx = 0)
        {
            Id = i_rd.GetInt32(i_idx++);
            Name = i_rd.GetString(i_idx++);
            if (i_readDetails)
            {
                Attribute = i_rd.GetString(i_idx++);
                Weight = i_rd.GetInt32(i_idx++);
                Size = i_rd.GetInt32(i_idx++);
            }

            Areas = new List<Area>();
            Anecdotes = new List<Anecdote>();
            Recipes = new List<Recipe>();
            Shops = new List<Shop>();
            Tastes = new List<Taste>();
        }

        public override string ToString()
        {
            return Name;
        }

        public static string ToString(Sorte i_sorte)
        {
            string retVal = "ID: " + i_sorte.Id + Environment.NewLine;
            retVal += "Name: " + i_sorte.Name + Environment.NewLine;
            retVal += "Attribute: " + i_sorte.Attribute + Environment.NewLine;
            retVal += "Weight: " + i_sorte.Weight + Environment.NewLine;
            retVal += "Size: " + i_sorte.Size + Environment.NewLine;
            retVal += "Gebiete:\r\n" + Area.ToString(i_sorte.Areas) + Environment.NewLine;
            retVal += "Anekdoten:\r\n" + Anecdote.ToString(i_sorte.Anecdotes) + Environment.NewLine;
            retVal += "Gerichte:\r\n" + Recipe.ToString(i_sorte.Recipes) + Environment.NewLine;
            retVal += "Geschäfte:\r\n" + Shop.ToString(i_sorte.Shops) + Environment.NewLine;
            retVal += "Geschmäcker:\r\n" + Taste.ToString(i_sorte.Tastes) + Environment.NewLine;
            return retVal;
        }

        public static string ToString(List<Sorte> i_list)
        {
            string retVal = "";
            foreach (Sorte sort in i_list)
            {
                retVal += Sorte.ToString(sort) + Environment.NewLine;
            }
            return retVal;
        }
    }
}
