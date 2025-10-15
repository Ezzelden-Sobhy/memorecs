using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Models.BaseEntity;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Data.Service
{
    public class ListHelper
    {
        private readonly DbContext read;
        private readonly IMapper mapper;

        public ListHelper(DbContext _read, IMapper mapper)
        {
            read = _read;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<output>> GetCombinedProjectedLists<T, R, output>(Expression<Func<T, bool>> predicate1, Expression<Func<R, bool>> predicate2, string? Include = "", string? language = "en", string userId = "")
            where T : BaseEntity
            where R : BaseEntity
            where output : class
        {
            var List1 = await read.Set<T>().Where(predicate1)
                                                 .Include(Include)
                                                 .ProjectTo<output>(mapper.ConfigurationProvider, new { language, userId })
                                                 .ToListAsync();

            var List2 = await read.Set<R>().Where(predicate2)
                                                .Include(Include)
                                                .ProjectTo<output>(mapper.ConfigurationProvider, new { language, userId })
                                                .ToListAsync();

            var combined = new List<output>().Concat(List1)
                                             .Concat(List2)
                                             ;

            return combined;
        }

        public async Task<IEnumerable<output>> GetCombinedProjectedLists<T, R,L, output>(Expression<Func<T, bool>> predicate1, Expression<Func<R, bool>> predicate2, Expression<Func<L, bool>> predicate3, string? Include = "", string? language = "en", string userId = "")
            where T : BaseEntity
            where R : BaseEntity
            where L : BaseEntity
            where output : class
        {
            var List1 = await read.Set<T>().Where(predicate1)
                                                 .Include(Include)
                                                 .ProjectTo<output>(mapper.ConfigurationProvider, new { language, userId })
                                                 .ToListAsync();

            var List2 = await read.Set<R>().Where(predicate2)
                                                .Include(Include)
                                                .ProjectTo<output>(mapper.ConfigurationProvider, new { language, userId })
                                                .ToListAsync();

            var List3 = await read.Set<L>().Where(predicate3)
                                                .Include(Include)
                                                .ProjectTo<output>(mapper.ConfigurationProvider, new { language, userId })
                                                .ToListAsync();


            var combined = new List<output>().Concat(List1)
                                             .Concat(List2)
                                             .Concat(List3)
                                             ;

            return combined;
        }

      
    }
}
