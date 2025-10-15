using Application.Filter.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Filter
{
    public class FeedbackFilter : TimeRangeBaseFilter
    {
        public string? Reason { get; set; }
        public int? Id { get; set; }

    }
}
