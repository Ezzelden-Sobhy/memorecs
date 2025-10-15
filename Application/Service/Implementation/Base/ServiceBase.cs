using Application.Helper;
using Application.Service.Interface.Base;
using Application.ViewModels;

namespace Application.Service.Implementation.Base
{

    public abstract class ServiceBase : IService

    {
        public event ServiceLoggerEventHandler ServiceLogger;

        protected void PushLog(string message)
        {
            //invokes the event handler and fires the queued events
            ServiceLogger?.Invoke(this, message);
        }
    }

    public abstract class ServiceBase<TEntity> : IService

    {
        public event ServiceLoggerEventHandler ServiceLogger;

        protected void PushLog(string message)
        {
            ServiceLogger?.Invoke(this, message);
        }

        protected string Message(CommandResultType? type = null) => type switch
        {
            CommandResultType.CreationSuccess => new GenericResponseMessages(typeof(TEntity).Name).SuccessfullyCreated,
            CommandResultType.CreationFailed => new GenericResponseMessages(typeof(TEntity).Name).CreateFailed,
            CommandResultType.UpdateSuccess => new GenericResponseMessages(typeof(TEntity).Name).UpdateSuccess,
            CommandResultType.UpdateFailed => new GenericResponseMessages(typeof(TEntity).Name).UpdateFailed,
            CommandResultType.DeleteSuccess => new GenericResponseMessages(typeof(TEntity).Name).DeleteSuccess,
            CommandResultType.DeleteFailed => new GenericResponseMessages(typeof(TEntity).Name).DeleteFailed,
            CommandResultType.NotFound => new GenericResponseMessages(typeof(TEntity).Name).NotFound,
            CommandResultType.LockUserSuccess => new GenericResponseMessages(typeof(TEntity).Name).LockUserSuccess,
            CommandResultType.LockUserFailed => new GenericResponseMessages(typeof(TEntity).Name).LockUserFailed,
            CommandResultType.UnLockUserSuccess => new GenericResponseMessages(typeof(TEntity).Name).UnLockUserSuccess,
            CommandResultType.UnLockUserFailed => new GenericResponseMessages(typeof(TEntity).Name).UnLockUserFailed,
            CommandResultType.RequestShowQrCode => new GenericResponseMessages(typeof(TEntity).Name).RequestShowQrCode,
            CommandResultType.AlreadyExists => new GenericResponseMessages(typeof(TEntity).Name).AlreadyExists,
            _ => "An Error Has Occured"
        };
    }
}
