using System;
using System.Collections.Generic;

namespace ErdapfelDBWinForms.Models
{
    public class Anecdote : BasicModel
    {
        public string Title { get; set; }
        public string Lore { get; set; }
        public string Author { get; set; }
        public string Origin { get; set; }
        public List<Sorte> Sortes { get; set; }

        public Anecdote (System.Data.SqlClient.SqlDataReader i_rd, bool i_readDetails = false, int i_idx = 0)
        {
            Id = i_rd.GetInt32(i_idx++);
            Title = i_rd.GetString(i_idx++);
            if (i_readDetails)
            {
                Lore = i_rd.GetString(i_idx++);
                Author = i_rd.GetString(i_idx++);
                Origin = i_rd.GetString(i_idx++);
            }

            Sortes = new List<Sorte>();
        }

        public override string ToString()
        {
            return Title;
        }

        public static string ToString (Anecdote i_dote)
        {
            string retVal = "ID: " + i_dote.Id + Environment.NewLine;
            retVal += "Title: " + i_dote.Title + Environment.NewLine;
            retVal += "Lore: " + i_dote.Lore + Environment.NewLine;
            retVal += "Author: " + i_dote.Author + Environment.NewLine;
            retVal += "Origin: " + i_dote.Origin + Environment.NewLine;
            retVal += "Sortes:\r\n" + Sorte.ToString(i_dote.Sortes) + Environment.NewLine;
            return retVal;
        }

        public static string ToString(List<Anecdote> i_list)
        {
            string retVal = "";
            foreach (Anecdote dote in i_list)
            {
                retVal += Anecdote.ToString(dote) + Environment.NewLine;
            }
            return retVal;
        }
    }
}
