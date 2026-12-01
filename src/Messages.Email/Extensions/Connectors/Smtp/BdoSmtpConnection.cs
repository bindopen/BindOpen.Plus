using BindOpen.Data;
using BindOpen.Data.Meta;
using BindOpen.Logging;
using BindOpen.Scoping.Connectors;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace BindOpen.Messages.Email;


/// <summary>
/// This class defines a email connector.
/// </summary>
public class BdoSmtpConnection : BdoConnection, ITBdoConnection<IBdoSendingMessage>
{
    private SmtpClient _client;

    // ------------------------------------------
    // CONSTRUCTORS
    // ------------------------------------------

    #region Constructors

    /// <summary>
    /// Instantiates a new instance of the BdoSmtpConnection class.
    /// </summary>
    public BdoSmtpConnection(BdoSmtpConnector connector) : base()
    {
        Connector = connector;

        if (connector != null)
        {
            _client = new SmtpClient
            {
                DeliveryMethod = SmtpDeliveryMethod.Network,
                EnableSsl = connector.IsSslEnabled == true,
                Host = connector.Host,
                Port = connector.Port ?? 0,
                Timeout = connector.Timeout ?? 0,
                UseDefaultCredentials = connector.IsDefaultCredentialsUsed == true
            };
            if (!string.IsNullOrEmpty(connector.Login) && !string.IsNullOrEmpty(connector.Password))
            {
                _client.Credentials = new NetworkCredential(
                    connector.Login,
                    connector.Password);
            }
        }
    }

    #endregion

    /// <summary>
    /// Connects this instance.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    public override void Connect(IBdoLog log = null)
    {
    }

    /// <summary>
    /// Disconnects this instance.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    public override void Disconnect(IBdoLog log = null)
    {
    }

    // Pull

    IEnumerable<IBdoSendingMessage> ITBdoConnection<IBdoSendingMessage>.Pull(IBdoMetaSet paramSet, IBdoLog log)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Pulls the messages asynchronously.
    /// </summary>
    /// <param name="paramSet">The parameter set to consider.</param>
    /// <param name="log">The log to consider.</param>
    /// <returns>Returns the pulled messages.</returns>
    public Task<IEnumerable<IBdoSendingMessage>> PullAsync(IBdoMetaSet paramSet = null, IBdoLog log = null)
    {
        throw new System.NotImplementedException();
    }

    // Push

    /// <summary>
    /// Pushes the given messages.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="messages">The messages to push.</param>
    /// <returns>Returns the push results.</returns>
    public IEnumerable<IResultItem> Push(IBdoLog log, params IBdoSendingMessage[] messages)
    {
        var results = new List<IResultItem>();

        foreach (var message in messages)
        {
            var mailMessage = message.ToMail(log);

            var status = ResourceStatus.None;

            if (mailMessage != null)
            {
                try
                {
                    _client?.Send(mailMessage);
                    status = ResourceStatus.Created;
                }
                catch (Exception ex)
                {
                    log?.AddEvent(BdoEventKinds.Exception, "Could not send email", ex.ToString());
                }
            }

            results.Add(BdoData.NewResultItem(message.Identifier, status));
        }

        return results;
    }

    /// <summary>
    /// Pushes the given messages asynchronously.
    /// </summary>
    /// <param name="log">The log to consider.</param>
    /// <param name="messages">The messages to push.</param>
    /// <returns>Returns the push results.</returns>
    public async Task<IEnumerable<IResultItem>> PushAsync(IBdoLog log = null, params IBdoSendingMessage[] messages)
    {
        var results = new List<IResultItem>();

        foreach (var message in messages)
        {
            var mailMessage = message.ToMail(log);

            var status = ResourceStatus.None;

            if (mailMessage != null)
            {
                try
                {
                    await _client?.SendMailAsync(mailMessage);
                    status = ResourceStatus.Created;
                }
                catch (Exception ex)
                {
                    log?.AddException(ex);
                }
            }

            results.Add(BdoData.NewResultItem(message.Identifier, status));
        }

        return results;
    }
}
