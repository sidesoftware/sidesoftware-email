using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Graph.Users.Item.SendMail;

namespace SideSoftware.Email.Services;

internal sealed class GraphMailSender(GraphServiceClient client) : IGraphMailSender
{
    public async Task SendAsync(string senderAddress, Message message, bool saveToSentItems, CancellationToken cancellationToken)
    {
        var requestBody = new SendMailPostRequestBody
        {
            Message = message,
            SaveToSentItems = saveToSentItems
        };

        await client.Users[senderAddress]
            .SendMail
            .PostAsync(requestBody, cancellationToken: cancellationToken);
    }
}
