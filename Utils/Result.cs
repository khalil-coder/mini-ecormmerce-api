namespace mini_ecormmerce_api.Utils
{
    public class Result<T>
    {
        public bool Success { get; }
        public T? Value { get; }
        public Error? Error { get; }
        protected Result(bool success, T? value, Error? error)
        {
            Success = success;
            Error = error;
            Value = value;
        }
        public static Result<T> Ok(T value) => new(true, value, null);
        public static Result<T> Fail(Error error) => new(false, default, error);

    }

#pragma warning disable CS8618
    public class Error
    {

        public string Message { get; set; }
        public string Code { get; set; }

        public Error(string message, string code) { Message = message; Code = code; }



    }
}


