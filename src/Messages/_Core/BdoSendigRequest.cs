using System;
using System.Collections.Generic;

namespace BindOpen.Messages
{
    /// <summary>
    /// This class represents the message send request.
    /// </summary>
    public class BdoSendigRequest : IBdoSendigRequest
    {
        /// <summary>
        /// Message of this instance.
        /// </summary>
        public string UICulture { get; set; }

        /// <summary>
        /// Message of this instance.
        /// </summary>
        public IBdoMessage Message { get; set; }

        /// <summary>
        /// User contact that sends.
        /// </summary>
        public List<IBdoDeliveryRequest> DeliveryRequests { get; set; }

        /// <summary>
        /// Maximum number of sending tries. Unlimited if -1.
        /// </summary>
        public int MaxTryNumber { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="BdoSendigRequest"/> class.
        /// </summary>
        public BdoSendigRequest() { }

        // IIdentified

        /// <summary>
        /// Unique identifier of this instance.
        /// </summary>
        public string Identifier { get; set; }

        // IReferenced

        /// <summary>
        /// Returns the unique key of this instance.
        /// </summary>
        public string Key() => Identifier;

        // IDated

        /// <summary>
        /// Date this instance was created.
        /// </summary>
        public DateTime? CreationDate { get; set; }

        /// <summary>
        /// Date this instance was last modified.
        /// </summary>
        public DateTime? LastModificationDate { get; set; }
    }
}
