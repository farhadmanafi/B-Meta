using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildMeta.Domain.CostModals
{
    internal class CostModal
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public CostModalType CostModalTypeId { get; set; }
        public CostModalPeriodical CostModalPeriodicalId { get; set; }

    }
}
