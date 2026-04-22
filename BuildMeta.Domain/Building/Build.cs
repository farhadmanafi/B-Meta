using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildMeta.Domain.Building
{
    public class Build
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string BuildCode { get; set; }

    }
}
