using System;
using System.Linq;

namespace BindOpen.Databases.Relational;
    /// <summary>
    /// This class represents an extension of the IDbFieldExtension enumeration.
    /// </summary>
    public static class IDbTupleExtension
    {
        /// <summary>
        /// Sets the fields of the specified tuple.
        /// </summary>
        /// <param name="tuple">The tuple to consider.</param>
        /// <param name="fields">The fields to consider.</param>
        /// <returns>Returns the tuple.</returns>
        public static T WithFields<T>(this T tuple, params IDbField[] fields)
            where T : IDbTuple
        {
            if (tuple != null)
            {
                tuple.Fields = fields?.ToList();
            }

            return tuple;
        }

        /// <summary>
        /// Adds the specified fields to the tuple.
        /// </summary>
        /// <param name="tuple">The tuple to consider.</param>
        /// <param name="fields">The fields to consider.</param>
        /// <returns>Returns the tuple.</returns>
        public static T AddFields<T>(this T tuple, params IDbField[] fields)
            where T : IDbTuple
        {
            if (tuple != null)
            {
                // first we remove common fields
                tuple.Fields.RemoveAll(q =>
                    fields.Any(
                        p => (q.Alias ?? q.Name).Equals(p.Alias ?? p.Name, StringComparison.OrdinalIgnoreCase)));

                tuple.Fields.AddRange(fields);
            }

            return tuple;
        }
    }
