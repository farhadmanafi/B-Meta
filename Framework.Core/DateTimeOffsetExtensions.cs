using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Core
{
    public static class DateTimeOffsetExtensions
    {
        public static byte[] GetBytes(this DateTimeOffset dateTimeOffset)
        {
            return BitConverter.GetBytes(dateTimeOffset.UtcTicks).Concat(BitConverter.GetBytes((short)dateTimeOffset.Offset.Minutes)).ToArray();
        }
    }
}
