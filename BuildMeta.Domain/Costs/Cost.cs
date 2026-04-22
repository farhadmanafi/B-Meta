using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildMeta.Domain.Costs
{
    internal class Cost
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public decimal CostAmount { get; set; }
        public CostOwnerType CostOwnerTypeId { get; set; }
        public CostType CostTypeId { get; set; }

    }
}
