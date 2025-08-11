using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlarmFormsApp
{
    public class Alarm
    {
        public Guid id { get; set; }
        public string time { get; set; } = string.Empty; // "HH:mm:ss"
        public bool active { get; set; }
    }
}
