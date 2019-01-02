using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ErdapfelDBWinForms.Models
{
    public class Shop : BasicModel
    {
        public string Name { get; set; }
        public int Tolerance { get; set; }
        public List<Sorte> Sortes { get; set; }

        public Shop (System.Data.SqlClient.SqlDataReader i_rd, bool i_readDetails = false, int i_idx = 0)
        {
            Id = i_rd.GetInt32(i_idx++);
            Name = i_rd.GetString(i_idx++);
            if (i_readDetails)
            {
                Tolerance = i_rd.GetInt32(i_idx++);
            }

            Sortes = new List<Sorte>();
        }

        public override string ToString()
        {
            return Name;
        }

        public static string ToString(Shop i_shop)
        {
            string retVal = "ID: " + i_shop.Id + Environment.NewLine;
            retVal += "Name: " + i_shop.Name + Environment.NewLine;
            retVal += "Erträglichkeit: " + i_shop.Tolerance + Environment.NewLine;
            return retVal;
        }

        public static string ToString(List<Shop> i_list)
        {
            string retVal = "";
            foreach (Shop shop in i_list)
            {
                retVal += Shop.ToString(shop) + Environment.NewLine;
            }
            return retVal;
        }
    }
}
