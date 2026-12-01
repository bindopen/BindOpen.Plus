namespace BindOpen.Databases.Relational
{
    /// <summary>
    /// This class contains database field extensions.
    /// </summary>
    public static class DbFieldExtensions
    {
        /// <summary>Converts the field as null.</summary>
        /// <param name="field">The field.</param>
        public static IDbField AsNull(this IDbField field)
        {
            field?.SetValue(BdoDb.Null());

            return field;
        }
    }
}