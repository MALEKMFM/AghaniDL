using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AghaniDL.Models
{
    public class Playlist
    {
        [PrimaryKey, AutoIncrement] public int Id { get; set; }
        public string name { get; set; }
        public DateTime Createdutc { get; set; }
    }
}
