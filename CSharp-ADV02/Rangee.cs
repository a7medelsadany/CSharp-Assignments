using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__ADV02
{
    internal class Rangee
    {
        public class Range<T> where T : IComparable<T>
        {
            public T Min { get; set; }
            public T Max { get; set; }


            public Range(T _min, T _max)
            {
                Min = _min;
                Max = _max;
            }

            public bool IsInRange(T value)
            {
                return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
            }

            public dynamic Length()
            {
                return (dynamic)Max - (dynamic)Min;
            }
        }
    }
}
