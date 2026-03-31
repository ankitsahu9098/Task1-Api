

namespace StateApi.Services
{
    public sealed class ConflictException(string message) : Exception(message);
}
