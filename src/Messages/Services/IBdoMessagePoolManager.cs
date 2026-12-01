using BindOpen.Logging;

namespace BindOpen.Messages.Services;

/// <summary>
/// Defines the contract for managing a pool of pending message send requests.
/// </summary>
public interface IBdoMessagePoolManager
{
    /// <summary>
    /// Pushes a message send request into the pool.
    /// </summary>
    /// <param name="request">The message send request to queue.</param>
    /// <param name="log">The log to record operations into.</param>
    void Push(IBdoSendigRequest request, IBdoLog log = null);

    /// <summary>
    /// Pops the next message send request from the pool.
    /// </summary>
    /// <param name="log">The log to record operations into.</param>
    /// <returns>The next pending send request, or <c>null</c> if the pool is empty.</returns>
    IBdoSendigRequest Pop(IBdoLog log = null);
}
