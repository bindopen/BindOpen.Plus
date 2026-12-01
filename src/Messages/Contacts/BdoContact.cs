using BindOpen.Data;

namespace BindOpen.Messages.Contacts
{
    /// <summary>
    /// Represents a contact (recipient) for a message.
    /// </summary>
    public class BdoContact : BdoObject, IBdoContact
    {
        /// <summary>
        /// The recipient's family name.
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// The recipient's given name.
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// The recipient's full display name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The recipient's email address.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="BdoContact"/> class.
        /// </summary>
        public BdoContact()
        {
        }

        // IIdentified Implementation

        /// <summary>
        /// Unique identifier of this instance.
        /// </summary>
        public string Identifier { get; set; }

        // IReferenced Implementation

        /// <summary>
        /// Returns the unique key of this instance.
        /// </summary>
        public string Key() => Identifier;
    }
}
