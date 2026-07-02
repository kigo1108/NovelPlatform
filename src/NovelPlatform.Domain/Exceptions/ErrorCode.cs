namespace NovelPlatform.Domain.Exceptions
{
    public static class ErrorCode
    {
        public const string NotFound = "NOT_FOUND";
        public const string InvalidInput = "INVALID_INPUT";
        public const string UnAuthorized = "UNAUTHORIZED";
        public const string BalanceNotEnough = "BALANCE_NOT_ENOUGH";
        public const string ConcurrencyError = "CONCURRENCY_ERROR";
        public const string InternalServerError = "INTERNAL_SERVER_ERROR";
        public const string IdempotencyConflict = "IDEMPOTENCY_CONFLICT";
    }
}
