using BindOpen.Data;
using BindOpen.Data.Objects;

namespace BindOpen.Messages.Contacts
{
    /// <summary>
    /// Defines the contract for a message contact (recipient).
    /// </summary>
    public interface IBdoContact : IBdoObject, IIdentified, IReferenced, INamed
    {
        /// <summary>
        /// The recipient's family name.
        /// </summary>
        string LastName { get; set; }

        /// <summary>
        /// The recipient's given name.
        /// </summary>
        string FirstName { get; set; }

        /// <summary>
        /// The recipient's email address.
        /// </summary>
        string Email { get; set; }
    }
}
