using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPFLab2
{
    public class RepairRequest
    {
        public DateTime? CompletionDate { get; set; }
        public string Id { get; set; }
        public string Date { get; set; }
        public string Type { get; set; }
        public string Model { get; set; }
        public string Problem { get; set; }
        public string Client { get; set; }
        public string Phone { get; set; }
        public string Status { get; set; }

        // Поля, редактируемые по ТЗ
        public string Stage { get; set; }
        public string Responsible { get; set; }
    }
}
