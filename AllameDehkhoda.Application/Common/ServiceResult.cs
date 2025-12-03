namespace AllameDehkhoda.Application.Common
{
    public class ServiceResult
    {
        public bool IsSuccess { get; }
        public string Message { get; }
        public ServiceResult(bool issuccess, string message)
        {
            IsSuccess = issuccess;
            Message = message;
        }
        public static ServiceResult Success(string msg) => new(true, msg);
        public static ServiceResult Failure(string msg) => new(false, msg);
    }
}
