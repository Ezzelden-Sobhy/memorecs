using AngleSharp.Dom;
using Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;


namespace Data.UnitOfWork
{
    public abstract class UnitOfWorkBase : IUnitOfWork, IDisposable

    {
        protected WriteDbContext _writeCtx;
        public UnitOfWorkBase(WriteDbContext writeCtx)
        {
            _writeCtx = writeCtx;
        }
        public IDbContextTransaction BeginTransaction()
        {
            return _writeCtx.Database.BeginTransaction();
        }  
        public IExecutionStrategy StartExecutionStrategy()
        {
            return _writeCtx.Database.CreateExecutionStrategy();
        }

        public int SaveChanges(bool isTransaction)
        {
            //save changes was called on a non transaction query
            int state = -1;
            if (!isTransaction)
            {
                return SaveChanges();
            }
            else
            {
                try
                {
                    _writeCtx.Database.CommitTransaction();
                    return 1;
                }
                catch
                {
                    _writeCtx.Database.RollbackTransaction();
                    return state;
                }
            }
        }

        public async Task<int> SaveChangesAsync(bool isTransaction)
        {
            //save changes was called on a non transaction query
            int state = -1;
            if (!isTransaction)
            {
                var result = await SaveChangesAsync();
                return result ;
            }
            else
            {
                try
                {
                    await _writeCtx.Database.CommitTransactionAsync();
                    return 1;
                }
                catch
                {
                    await _writeCtx.Database.RollbackTransactionAsync();
                    return state;
                }
            }
        }
        

        public int DetachEntity(EntityEntry item)
        {
            try
            {
                _writeCtx.Entry(item).State = EntityState.Detached;
                return 1;
            }
            catch
            {
                return -1;
            }
        }
        private int SaveChanges()
        {
            int state = -1;
            try
            {
                return _writeCtx.SaveChanges();
            }
            catch
            {
                return state;
            }
        }

        private async Task<int> SaveChangesAsync()
        {
            int state = -1;
            try
            {
                return await _writeCtx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return state;
            }
        }

        private bool isDisposed { get; set; } = false;
        public void Dispose()
        {
            if (isDisposed == false)
            {
                isDisposed = true;
                //_context.Dispose();
            }
            GC.SuppressFinalize(this);
        }
    }
}
