using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskStatusCounter.Entities.Enums;

namespace TaskStatusCounter.Entities
{
    internal class Activity
    {
        public string Name { get; set; }
        public StatusActivity Status { get; set; }
        public Priority Priority { get; set; }
        public DateTime DueDate { get; set; }
    }
}
