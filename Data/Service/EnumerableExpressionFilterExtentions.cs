using Amazon.Auth.AccessControlPolicy;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Data.Service
{
    public static class EnumerableExpressionFilter
    {

        /// <summary>
        /// returns a set sequence of elements that corresponds with <paramref name="expression"/> predicate
        /// </summary>
        /// <param name="filter">A nullable variable, if the  <param name="filter"> was null the expression won't get appeneded</param>
        /// <returns></returns>
        public static IEnumerable<QueryableType> ItterableExpressionFilter<QueryableType,FilterType>(this IEnumerable<QueryableType> query, Func<QueryableType, bool> expression, Nullable<FilterType> filter)
            where FilterType : struct
        {
            if (filter.HasValue)
            {
                query =  query.Where(expression);
            }
            return query;
        }

        /// <summary>
        /// returns a set sequence of elements that corresponds with <paramref name="expression"/> predicate
        /// </summary>
        /// <param name="filter">A nullable variable, if the  <param name="filter"> was null the expression won't get appeneded</param>
        /// <returns></returns>
        public static IEnumerable<QueryableType> ItterableExpressionFilter<QueryableType, FilterType>(this IEnumerable<QueryableType> query, Func<QueryableType, bool> expression, IEnumerable<Nullable<FilterType>> filters)
            where FilterType : struct
        {
            if (filters.All(f => f.HasValue))
            {
                query = query.Where(expression);
            }
            return query;
        }

        /// <summary>
        /// returns a set sequence of elements that corresponds with <paramref name="expression"/> predicate
        /// 
        /// </summary>
        /// <returns></returns>
        public static IEnumerable<QueryableType> ItterableExpressionFilter<QueryableType>(this IEnumerable<QueryableType> query, Func<QueryableType, bool> expression, string? filter)
        {
            if (!filter.IsNullOrEmpty())
            {
                query = query.Where(expression);
            }
            return query;
        }
        /// <summary>
        /// returns a set sequence of elements reduced by the size of <paramref name="take"/>, 
        /// in case the <paramref name="take"/> varible was null, the expression doesn't get appended to the <paramref name="query"/> expression tree.
        /// </summary>
        /// <returns></returns>
        public static IEnumerable<QueryableType> EnumerableConditionalTake<QueryableType>(this IEnumerable<QueryableType> query, int? take)
        {
            if (take.HasValue)
            {
                query = query.Take(take.Value);
            }
            return query;
        }

        public static IEnumerable<QueryableType> EnumerableConditionalSkip<QueryableType>(this IEnumerable<QueryableType> query, int? skip)
        {
            if (skip.HasValue)
            {
                query = query.Skip(skip.Value);
            }
            return query;
        }

      
    }
}
