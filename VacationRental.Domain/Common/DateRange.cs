using System;
using System.Collections.Generic;
using System.Text;

namespace VacationRental.Domain.Common
{
    public sealed record DateRange(DateOnly From, DateOnly To)
    {
        public int Nights => To.DayNumber - From.DayNumber;

        public bool Overlaps(DateRange other) =>
            From < other.To && To > other.From;
    }
}
