using Microsoft.Graph.Models;

namespace SideSoftware.Email.Services;

internal interface IGraphMailSender
{
    Task SendAsync(string senderAddress, Message message, bool saveToSentItems, CancellationToken cancellationToken);
}
