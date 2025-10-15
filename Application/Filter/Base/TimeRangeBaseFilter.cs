using Application.Attribute;
using Microsoft.IdentityModel.Tokens;

namespace Application.Filter.Base
{
    public abstract class TimeRangeBaseFilter : BaseFilter
    {
        DateTime? _fromDate;
        DateTime? _toDate;

        string _fromFormat;
        string _toFormat;

        [StringDateValid(ErrorMessage = "Date must be in a valid format")]
        public string FromDate
        {
            get { return _fromFormat ?? "empty"; }
            set
            {
                _fromFormat = value;
                if (!value.IsNullOrEmpty())
                {
                    DateTime concrete;
                    _fromDate = DateTime.TryParse(value, out concrete) ? concrete : null;
                }


            }
        }

        [StringDateValid(ErrorMessage = "Date must be in a valid format")]
        public string ToDate
        {
            get { return _toFormat ?? "empty"; }
            set
            {
                _toFormat = value;
                if (!value.IsNullOrEmpty())
                {
                    DateTime concrete;
                    _toDate = DateTime.TryParse(value, out concrete) ? concrete : null;

                }
            }
        }

        public DateTime? toDate { get { return _toDate; } }
        public DateTime? fromDate { get { return _fromDate; } }
    }
}
