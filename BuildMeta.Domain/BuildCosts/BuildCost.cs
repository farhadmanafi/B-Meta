using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildMeta.Domain.BuildCosts
{
    internal class BuildCost
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public bool IsPaid { get; set; }
        public PaidType PaidTypeId { get; set; }
    }
}
