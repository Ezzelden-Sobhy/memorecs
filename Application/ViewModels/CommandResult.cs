

namespace Application.ViewModels
{
    public class CommandResult
    {
        public bool Result { get; set; }
        public string Message { get; set; }
    }

    public class CommandResult<T>
    {
        public bool Result { get; set; }
        public string Message { get; set; }

        public T data { get; set; }
    }

    public enum CommandResultType
    {
        CreationSuccess,
        CreationFailed,
        UpdateSuccess,
        UpdateFailed,
        DeleteSuccess,
        DeleteFailed,
        NotFound,
        GenericError,
        LockUserSuccess,
        LockUserFailed,
        UnLockUserSuccess,
        UnLockUserFailed,
        RequestShowQrCode,
        AlreadyExists,
    }
    
}
