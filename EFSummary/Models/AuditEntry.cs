using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFSummary.Models
{
    [NotMapped]
    public class AuditEntry
    {
        public int Id { get; set; }

        public string UserName { get; set; }

        public string Action { get; set; }
    }
}
