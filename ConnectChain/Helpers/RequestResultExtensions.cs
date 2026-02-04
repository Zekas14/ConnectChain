using ConnectChain.ViewModel;

namespace ConnectChain.Helpers
{
    public static class RequestResultExtensions
    {
        public static ResponseViewModel<T> ToResponse<T>(this RequestResult<T> result)
        {
            return result.isSuccess
                ? new SuccessResponseViewModel<T>(result.data, result.message)
                : new FailureResponseViewModel<T>(result.errorCode, result.message);
        }
    }
}
