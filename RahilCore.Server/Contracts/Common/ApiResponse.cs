namespace RahilCore.Server.Contracts.Common
{
    public sealed record ApiResponse<T>(bool Success,string Message,T? Data);

    public sealed record ApiResponse(bool Success,string Message)
    {
        public static ApiResponse SuccessResponse(string message)
            => new(true, message);

        public static ApiResponse FailureResponse(string message)
            => new(false, message);
    }
}
