
using Application.ViewModels;

namespace Application.Helper
{

    public class GenericResponseMessages
    {
        private string _subject;
        public GenericResponseMessages(string subject)
        {
            _subject = subject;
        }

        public string SuccessfullyCreated
        {
            get
            {
                return $"The {_subject} Was Created Successfully";
            }
        }

        public string CreateFailed
        {
            get
            {
                return $"The {_subject} Creation Process Failed";
            }
        }

        public string UpdateSuccess
        {
            get
            {
                return $"The {_subject} Was Updated Successfully";
            }
        }

        public string UpdateFailed
        {
            get
            {
                return $"The {_subject} Update Process Failed";
            }
        }

        public string DeleteSuccess
        {
            get
            {
                return $"The {_subject} Was Deleted Successfully";
            }
        }

        public string DeleteFailed
        {
            get
            {
                return $"The {_subject} Delete Process Failed";
            }
        }

        public string NotFound
        {
            get
            {
                return $"The requested {_subject} was not found";
            }
        }
        
        public string RequestShowQrCode
        {
            get
            {
                return $"Request Show Qr Code {_subject}";
            }
        }
        
        public string LockUserSuccess
        {
            get
            {
                return $"{_subject} Succeeded to lock user";
            }
        }
        public string LockUserFailed
        {
            get
            {
                return $"{_subject} Failed to lock user";
            }
        }
        public string UnLockUserSuccess
        {
            get
            {
                return $"{_subject} Succeeded to unlock user";
            }
        }
        public string UnLockUserFailed
        {
            get
            {
                return $"{_subject} Failed to unlock user";
            }
        }
        
        public string AlreadyExists
        {
            get
            {
                return $"{_subject} Failed name already exists";
            }
        }
    }

    public class GenericResponse
    {
        public static string Message<T>(T CreatedType, CommandResultType? type = null) => type switch
        {
            CommandResultType.CreationSuccess => new GenericResponseMessages(nameof(T)).SuccessfullyCreated,
            CommandResultType.CreationFailed => new GenericResponseMessages(nameof(T)).CreateFailed,
            CommandResultType.UpdateSuccess => new GenericResponseMessages(nameof(T)).UpdateSuccess,
            CommandResultType.UpdateFailed => new GenericResponseMessages(nameof(T)).UpdateFailed,
            CommandResultType.DeleteSuccess => new GenericResponseMessages(nameof(T)).DeleteSuccess,
            CommandResultType.DeleteFailed => new GenericResponseMessages(nameof(T)).DeleteFailed,
            CommandResultType.NotFound => new GenericResponseMessages(nameof(T)).NotFound,
            CommandResultType.RequestShowQrCode => new GenericResponseMessages(nameof(T)).RequestShowQrCode,
            _ => "An Error Has Occured"
        };


    }
}
