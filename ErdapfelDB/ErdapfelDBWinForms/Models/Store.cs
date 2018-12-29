using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ErdapfelDBWinForms.Models
{
    class Store
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Tolerance { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}
