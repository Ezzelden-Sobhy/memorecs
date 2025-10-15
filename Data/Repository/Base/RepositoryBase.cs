using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.IRepository.Base;
using Data.Service;
using Data.Specifications.Abstraction;
using Data.Specifications.Extention;
using Domain.Models.Base;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Infrastructure;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.IdentityModel.Tokens;
using System.Linq.Expressions;

namespace Data.Repository.Base
{
    public class RepositoryBase<TEntity, TId> : IRepositoryBase<TEntity, TId>
        where TEntity : EntityBase<TId>
        where TId : struct
    {
        protected DbContext _writeCtx;
        protected DbSet<TEntity> _writeSet;
        protected DbSet<TEntity> _readSet;

        public RepositoryBase(DbContext writeCtx, DbContext readCtx)
        {
            _writeCtx = writeCtx;
            _writeSet = writeCtx.Set<TEntity>();
            _readSet = readCtx.Set<TEntity>();
        }

        public virtual EntityEntry<TEntity> Add(TEntity entity)
        {
            return _writeSet.Add(entity);
        }

        public async Task<EntityEntry<TEntity>> AddAsync(TEntity entity)
        {
            return await _writeSet.AddAsync(entity);
        }

        public virtual void AddRange(IEnumerable<TEntity> entity)
        {
            _writeSet.AddRange(entity);
        }

        public virtual async Task AddRangeAsync(IEnumerable<TEntity> entity)
        {
            await _writeSet.AddRangeAsync(entity);
        }


        public virtual async Task DeleteAsync(TId id)
        {
            var entity = await _writeSet.FindAsync(id);
            _writeSet.Remove(entity);
        }

        public virtual void DetachEntity(TEntity entity)
        {
            _writeCtx.Entry(entity).State = EntityState.Detached;
        }

        public virtual void Delete(TEntity entity)
        {
            if (_writeCtx.Entry(entity).State == EntityState.Detached)
                _writeCtx.Attach(entity);
            _writeCtx.Remove(entity);
        }

        public virtual async Task<IEnumerable<TEntity>> GetAll(bool? isTracked = false)
        {
            return await _readSet.ToListAsync();
        }

        public virtual async Task<IEnumerable<TEntity>> GetAsync(Expression<Func<TEntity, bool>> Predicate, bool? isTracked = false)
        {
            var query = _readSet.Where(Predicate);
            if (isTracked == false)
                query = query.AsNoTracking();
            return await query.ToListAsync();
        }

        public virtual async Task<IEnumerable<TEntity>> GetAsync(Expression<Func<TEntity, bool>> predicate, string includeString = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null, bool? isTracked = false)
        {
            IQueryable<TEntity> query = _readSet;

            if (isTracked == false)
                query = query.AsNoTracking();

            if (predicate != null)
                query = query.Where(predicate);

            if (!string.IsNullOrWhiteSpace(includeString))
            {
                var commaString = splitCommaString(includeString);
                commaString.ForEach(e => query.Include(e));
            }

            if (orderBy != null)
                return await orderBy(query).ToListAsync();
            return await query.ToListAsync();
        }

        public virtual async Task<TEntity?> GetFirstWithIncludeAsync(Expression<Func<TEntity, bool>> predicate, string includeString = null, bool? isTracked = false)
        {
            IQueryable<TEntity> query = _readSet;

            if (isTracked == false)
                query = query.AsNoTracking();

            if (predicate != null)
                query = query.Where(predicate);

            if (!string.IsNullOrWhiteSpace(includeString))
            {
                var commaString = splitCommaString(includeString);
                commaString.ForEach(e => query.Include(e));
            }

            return await query.FirstOrDefaultAsync();
        }

        public virtual async Task<IEnumerable<TEntity>> GetAsync(Expression<Func<TEntity, bool>> predicate = null, List<Expression<Func<TEntity, object>>> includesList = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null, bool? isTracked = false)
        {
            IQueryable<TEntity> query = _readSet;

            if (isTracked == false)
                query = query.AsNoTracking();

            if (predicate != null)
                query = query.Where(predicate);

            if (!includesList.IsNullOrEmpty())
            {
                query = includesList.Aggregate(query, (current, include) => current.Include(include));
            }

            if (orderBy != null)
                return await orderBy(query).ToListAsync();
            return await query.ToListAsync();
        }

        public async Task<IEnumerable<R>> GetProjectionAsync<R>(AutoMapper.IConfigurationProvider config, Expression<Func<TEntity, bool>> predicate = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null, List<Expression<Func<TEntity, object>>> includesList = null, bool? isTracked = false, string? language = null)
        {
            IQueryable<TEntity> query = _readSet;

            if (isTracked == false)
                query = query.AsNoTracking();

            if (predicate != null)
                query = query.Where(predicate);

            if (!includesList.IsNullOrEmpty())
            {
                query = includesList.Aggregate(query, (current, include) => current.Include(include));
            }

            if (orderBy != null)
                query = orderBy(query);

            return await query.ProjectTo<R>(config, new { language }).ToListAsync();
        }

        public async Task<R?> GetFirstProjectionAsync<R>(AutoMapper.IConfigurationProvider config, Expression<Func<TEntity, bool>> predicate = null, object? ProjectionParameters = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null, List<Expression<Func<TEntity, object>>> includesList = null, bool? isTracked = false)
        {
            IQueryable<TEntity> query = _readSet;

            if (isTracked == false)
                query = query.AsNoTracking();

            if (predicate != null)
                query = query.Where(predicate);

            if (!includesList.IsNullOrEmpty())
            {
                query = includesList.Aggregate(query, (current, include) => current.Include(include));
            }

            if (orderBy != null)
                query = orderBy(query);

            return await query.ProjectTo<R>(config, ProjectionParameters).FirstOrDefaultAsync();
        }

        public async Task<TEntity> GetFirstSpecificationAsync(BaseSpecifications<TEntity> specifications)
        {
            return await _readSet.ApplySpecification(specifications).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<TEntity>> GetSpecificationAsync(BaseSpecifications<TEntity> specifications)
        {
            return await _readSet.ApplySpecification(specifications).ToListAsync();
        }

        public async Task<IEnumerable<R>> GetSpecificationProjectionAsync<R>(BaseSpecifications<TEntity> specifications, AutoMapper.IConfigurationProvider config)
        {
            return await _readSet.ApplySpecification(specifications)
                             .ProjectTo<R>(config)
                             .ToListAsync();
        }

        public async Task<IEnumerable<R>> GetSpecificationProjectionAsync<R>(BaseSpecifications<TEntity> specifications, AutoMapper.IConfigurationProvider config, object projectionParameters)
        {
            return await _readSet.ApplySpecification(specifications)
                             .ProjectTo<R>(config, projectionParameters)
                             .ToListAsync();
        }

        public async virtual Task<TEntity?> GetByIdAsync(TId Id)
        {
            return await _readSet.FindAsync(Id);
        }

        public async virtual Task<bool> SaveChanges()
        {
            try
            {
                await _writeCtx.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public virtual void Update(TEntity entity)
        {
            if (_writeCtx.Entry(entity).State == EntityState.Detached)
            {
                _writeCtx.Attach(entity);
            }
            _writeCtx.Entry(entity).State = EntityState.Modified;
        }


        public virtual void UpdateV2(TEntity entity, params Expression<Func<TEntity, object?>>?[]? properties)
        {
            if (_writeCtx.Entry(entity).State == EntityState.Detached)
            {
                _writeCtx.Attach(entity);

            }
            _writeCtx.Entry(entity).State = EntityState.Modified;

            if (properties != null)
            {
                foreach (var property in properties)
                {
                    if (property != null && property.Body != null)
                    {
                        var propertyName = UtilityMethods.GetPropertyName(property.Body);

                        if (propertyName != null)
                        {
                            _writeCtx.Entry(entity).Property(propertyName).IsModified = false;
                        }
                    }
                }
            }
        }


        public virtual void UpdateRange(IEnumerable<TEntity> entities)
        {
            foreach (var entity in entities)
            {
                if (_writeCtx.Entry(entity).State == EntityState.Detached)
                {
                    _writeCtx.Attach(entity);
                }
                _writeCtx.Entry(entity).State = EntityState.Modified;
            }
        }

        public Task<bool> Any(Expression<Func<TEntity, bool>> Predicate)
        {
            return _readSet.AnyAsync(Predicate);
        }

        public void DeleteRange(IEnumerable<TEntity> entities)
        {
            _writeCtx.RemoveRange(entities);
        }

        public Task<TEntity> GetFirstAsync(Expression<Func<TEntity, bool>> Predicate, bool? isTracked = false)
        {
            return _readSet.Where(Predicate).FirstOrDefaultAsync();
        }

        public IQueryable<TEntity> GetQuery(bool WriteContext = false) => WriteContext ? _writeCtx.Set<TEntity>() : _readSet;


        public async Task<JqueryDataTablesPagedResults<TReturn>> GetDataTableProjectionAsync<TReturn>(Func<IQueryable<TEntity>, IQueryable<TEntity>> query,
            JqueryDataTablesParameters table,
            IConfigurationProvider config)
        where TReturn : class
        {
            try
            {

                var dbQuery = query(_readSet).AsNoTracking();


                dbQuery = SearchOptionsProcessor<TReturn, TEntity>.Apply(dbQuery, table.Columns);
                dbQuery = SortOptionsProcessor<TReturn, TEntity>.Apply(dbQuery, table);
                var size = await dbQuery.CountAsync();


                var items = await dbQuery
                    .OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id)
                    .Skip(table.Start / table.Length * table.Length)
                    .Take(table.Length)
                    .ProjectTo<TReturn>(config)
                    .ToArrayAsync();


                return new JqueryDataTablesPagedResults<TReturn>
                {
                    Items = items,
                    TotalSize = size
                };
            }
            catch (Exception ex)
            {

            }
            return new JqueryDataTablesPagedResults<TReturn>
            {
                TotalSize = 0
            };
        }




        #region Helpers
        public List<string> splitCommaString(string obj)
        {
            return new List<string>(obj.Split(',', StringSplitOptions.RemoveEmptyEntries));
        }



        #endregion
    }
}
