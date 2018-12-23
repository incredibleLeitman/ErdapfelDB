using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ErdapfelDBWinForms.Models
{
    class Anecdote
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Lore { get; set; }
        public string Author { get; set; }
        public string Origin { get; set; }

        public override string ToString()
        {
            return Title;
        }
    }
}
