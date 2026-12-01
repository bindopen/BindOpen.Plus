using BindOpen.Data;
using BindOpen.Messages.Contacts;

namespace BindOpen.Messages
{
    /// <summary>
    /// This class extends BindOpenHost.
    /// </summary>
    public static class BdoMessages
    {
        /// <summary>
        /// Creates a new contact of the given type.
        /// </summary>
        /// <param name="name">The name to consider.</param>
        /// <returns>Returns the created contact.</returns>
        public static T NewContact<T>(string name = null)
            where T : IBdoContact, new()
        {
            return BdoData.New<T>();
        }

        /// <summary>
        /// Creates a new contact.
        /// </summary>
        /// <param name="name">The name to consider.</param>
        /// <returns>Returns the created contact.</returns>
        public static BdoContact NewContact(string name = null)
        {
            return BdoData.New<BdoContact>()
                .WithName(name);
        }

        /// <summary>
        /// Creates a new message of the given type.
        /// </summary>
        /// <param name="subject">The subject to consider.</param>
        /// <param name="body">The body to consider.</param>
        /// <returns>Returns the created message.</returns>
        public static T NewMessage<T>(string subject = null, string body = null)
            where T : IBdoMessage, new()
        {
            var obj = BdoData.New<T>()
                .WithSubject(BdoData.NewDictionary(subject))
                .WithBody(BdoData.NewDictionary(body));

            return obj;
        }

        /// <summary>
        /// Creates a new message.
        /// </summary>
        /// <param name="subject">The subject to consider.</param>
        /// <param name="body">The body to consider.</param>
        /// <returns>Returns the created message.</returns>
        public static BdoMessage NewMessage(string subject = null, string body = null)
        {
            return NewMessage<BdoMessage>(subject, body);
        }

        /// <summary>
        /// Creates a new sending message.
        /// </summary>
        /// <param name="subject">The subject to consider.</param>
        /// <param name="body">The body to consider.</param>
        /// <returns>Returns the created sending message.</returns>
        public static BdoSendingMessage NewSendingMessage(string subject = null, string body = null)
        {
            return NewMessage<BdoSendingMessage>(subject, body);
        }

        /// <summary>
        /// Creates a new sending request.
        /// </summary>
        /// <returns>Returns the created sending request.</returns>
        public static BdoMessage NewSendingRequest()
        {
            return BdoData.New<BdoMessage>();
        }
    }
}
