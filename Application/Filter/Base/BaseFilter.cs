using Application.Helper;

namespace Application.Filter.Base
{
    public abstract class BaseFilter
    {
        int _take;
        int _skip;
        string _search;

        public string? Search
        {
            get
            {
                return FilterHelper.CleanFilterString(_search);
            }
            set { _search = value; }
        }
        public virtual int Take { get { return _take == 0 ? 10 : _take; } set { _take = value; } }
        public virtual int Skip { get { return _skip == 0 ? 0 : _skip; } set { _skip = value; } }
        public bool? inActive { get; set; }

    }
}
