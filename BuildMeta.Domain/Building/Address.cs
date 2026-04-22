using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildMeta.Domain.Building
{
    public class Address
    {
        public int Id { get; set; }
        public int StateId  { get; set; }
        public int CityId { get; set; }
        public string Street { get; set; }
        public string Alley { get; set; }
        public string PostalCode { get; set; }

    }
}
