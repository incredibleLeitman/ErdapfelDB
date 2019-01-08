using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ErdapfelDBWinForms
{
    public static class Constants
    {
        public const string ARR_DOWN = "\U00002BC6";
        public const string ARR_UP = "\U00002BC5";
        public const string ARR_RIGHT = "\U00002BC8";
        public const string ARR_LEFT = "\U00002BC7";

        // DB constants
        public const string ConnectionString = @"Server=.\SQLExpress;Database=ErdapfelDB;Integrated Security=true;Trusted_Connection=true;";

        public const string TAB_DOTES = "TAB_ANEKDOTEN";
        public const string TAB_SORTS = "TAB_ERDAEPFELSORTEN";
        public const string TAB_AREAS = "TAB_GEBIETE";
        public const string TAB_RECIP = "TAB_GERICHTE";
        public const string TAB_TASTE = "TAB_GESCHMAECKER";
        public const string TAB_STORE = "TAB_GESCHAEFTE";

        public const string SP_LIST = "ANT_MECH_LIST_TABLE_ENTRIES";
        public const string SP_DETAIL = "ANT_MECH_GET_ALL_INFO_FOR_ITEM";
        public const string SP_INSERT_RECIPE = "ANT_MECH_INSERT_GERICHTE";
        public const string SP_UPDATE_RECIPE = "ANT_MECH_UPDATE_GERICHTE";
        public const string SP_SEARCH_TASTE = "ANT_MECH_SEARCH_GESCHMACKER";
    }
}
