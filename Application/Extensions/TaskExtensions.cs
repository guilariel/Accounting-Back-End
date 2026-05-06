namespace Accounting.Application.Extensions
{
    public static class TaskExtensions
    {
        public static async Task<T> GetOrThrowAsync<T>(this Task<T?> task, string message) where T : class
        {
            var result = await task;
            if (result is null)
                throw new Exception(message);

            return result;
        }
    }
}
