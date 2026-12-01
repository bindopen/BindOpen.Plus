using BindOpen.Data;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Scoping.Entities;
using System;
using System.Collections.Generic;

namespace BindOpen.Messages
{
    /// <summary>
    /// This class represents the message.
    /// </summary>
    public class BdoMessage : BdoEntity, IBdoMessage
    {
        /// <summary>
        /// Subject of this instance.
        /// </summary>
        public ITBdoDictionary<string> Subject { get; set; }

        /// <summary>
        /// Body of this instance.
        /// </summary>
        public ITBdoDictionary<string> Body { get; set; }

        /// <summary>
        /// Indicates whether the content is in html.
        /// </summary>
        public bool IsBodyHtml { get; set; }

        /// <summary>
        /// Attached files.
        /// </summary>
        public List<string> AttachedFiles { get; set; }

        /// <summary>
        /// Priority of this isntance.
        /// </summary>
        public ActionPriorities Priority { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="BdoMessage"/> class.
        /// </summary>
        public BdoMessage() { }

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

        // IDetailed

        /// <summary>
        /// Additional details of this instance.
        /// </summary>
        public IBdoMetaSet Detail { get; set; }
    }
}
