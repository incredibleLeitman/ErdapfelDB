using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ErdapfelDBWinForms.Models
{
    public class Recipe : BasicModel
    {
        public string Name { get; set; }
        public int Duration { get; set; }
        public int Difficulty { get; set; }
        public string Instructions { get; set; }
        public List<Anecdote> Anecdotes { get; set; }
        public List<Sorte> Sortes { get; set; }

        public Recipe()
        {
            Anecdotes = new List<Anecdote>();
            Sortes = new List<Sorte>();
        }

        public Recipe (System.Data.SqlClient.SqlDataReader i_rd, bool i_readDetails = false, int i_idx = 0)
            :this()
        {
            Id = i_rd.GetInt32(i_idx++);
            Name = i_rd.GetString(i_idx++);
            if (i_readDetails)
            {
                Duration = i_rd.GetInt32(i_idx++);
                Difficulty = i_rd.GetInt32(i_idx++);
                Instructions = i_rd.GetString(i_idx++);
            }

            Anecdotes = new List<Anecdote>();
            Sortes = new List<Sorte>();
        }

        public override string ToString ()
        {
            return Name;
        }

        public static string ToString(Recipe i_recipe)
        {
            string retVal = "ID: " + i_recipe.Id + Environment.NewLine;
            retVal += "Name: " + i_recipe.Name + Environment.NewLine;
            retVal += "Dauer: " + i_recipe.Duration + Environment.NewLine;
            retVal += "Schwierigkeit: " + i_recipe.Difficulty + Environment.NewLine;
            retVal += "Anleitung: " + i_recipe.Instructions + Environment.NewLine;
            retVal += "Anekdoten:\r\n" + Anecdote.ToString(i_recipe.Anecdotes) + Environment.NewLine;
            retVal += "Sortes:\r\n" + Sorte.ToString(i_recipe.Sortes) + Environment.NewLine;
            return retVal;
        }

        public static string ToString(List<Recipe> i_list)
        {
            string retVal = "";
            foreach (Recipe recipe in i_list)
            {
                retVal += Recipe.ToString(recipe) + Environment.NewLine;
            }
            return retVal;
        }
    }
}
