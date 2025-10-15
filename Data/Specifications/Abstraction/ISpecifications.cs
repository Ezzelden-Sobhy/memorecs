using System.Linq.Expressions;
using Data.Specifications.Abstraction;

namespace Data.Interfaces;

public interface ISpecifications<T>
{
    Expression<Func<T, bool>> Criterial { get; }
    public IEnumerable<ISpecificationIncludes> Includes { get; }
    Expression<Func<T, object>> OrderBy { get; }
    Expression<Func<T, object>> OrderByDescending { get; }
    List<string> IncludeStrings { get; }
    int Take { get; }
    int Skip { get; }
    bool IsPagingEnabled { get; }
}
