using BindOpen.Data;
using BindOpen.Data.Objects;

namespace BindOpen.Databases.Relational;
    /// <summary>
    /// Defines fluent extension methods used to configure an <see cref="IDbField"/> instance.
    /// </summary>
    public static partial class IDbFieldExtension
    {
        /// <summary>
        /// Sets the value expression of the given field and returns the same field.
        /// </summary>
        /// <typeparam name="T">The type of the field.</typeparam>
        /// <param name="field">The field on which the value is set.</param>
        /// <param name="value">The value expression to set on the field.</param>
        /// <returns>The same field instance.</returns>
        public static T SetValue<T>(this T field, IBdoExpression value)
            where T : IDbField
        {
            if (field != null)
            {
                field.Value = value;
            }

            return field;
        }

        /// <summary>
        /// Sets the alias of the given field and returns the same field.
        /// </summary>
        /// <typeparam name="T">The type of the field.</typeparam>
        /// <param name="field">The field on which the alias is set.</param>
        /// <param name="alias">The alias to set on the field.</param>
        /// <returns>The same field instance.</returns>
        public static T WithAlias<T>(this T field, string alias)
            where T : IDbField
        {
            if (field != null)
            {
                field.Alias = alias;
            }

            return field;
        }


        /// <summary>
        /// Sets the data module of the given field and returns the same field.
        /// </summary>
        /// <typeparam name="T">The type of the field.</typeparam>
        /// <param name="field">The field on which the data module is set.</param>
        /// <param name="dataModule">The name of the data module to set on the field.</param>
        /// <returns>The same field instance.</returns>
        public static T WithDataModule<T>(this T field, string dataModule)
            where T : IDbField
        {
            if (field != null)
            {
                field.DataModule = dataModule;
            }

            return field;
        }

        /// <summary>
        /// Sets the table of the given field and returns the same field.
        /// </summary>
        /// <typeparam name="T">The type of the field.</typeparam>
        /// <param name="field">The field on which the table is set.</param>
        /// <param name="dataTable">The name of the table to set on the field.</param>
        /// <returns>The same field instance.</returns>
        public static T WithDataTable<T>(this T field, string dataTable)
            where T : IDbField
        {
            if (field != null)
            {
                field.DataTable = dataTable;
            }

            return field;
        }

        /// <summary>
        /// Sets the table alias of the given field and returns the same field.
        /// </summary>
        /// <typeparam name="T">The type of the field.</typeparam>
        /// <param name="field">The field on which the table alias is set.</param>
        /// <param name="dataTableAlias">The table alias to set on the field.</param>
        /// <returns>The same field instance.</returns>
        public static T WithDataTableAlias<T>(this T field, string dataTableAlias)
            where T : IDbField
        {
            if (field != null)
            {
                field.DataTableAlias = dataTableAlias;
            }

            return field;
        }

        /// <summary>
        /// Sets the schema of the given field and returns the same field.
        /// </summary>
        /// <typeparam name="T">The type of the field.</typeparam>
        /// <param name="field">The field on which the schema is set.</param>
        /// <param name="schema">The name of the schema to set on the field.</param>
        /// <returns>The same field instance.</returns>
        public static T WithSchema<T>(this T field, string schema)
            where T : IDbField
        {
            if (field != null)
            {
                field.Schema = schema;
            }

            return field;
        }

        /// <summary>
        /// Marks the given field as a wildcard (<c>*</c>) and returns the same field.
        /// </summary>
        /// <typeparam name="T">The type of the field.</typeparam>
        /// <param name="field">The field to mark.</param>
        /// <param name="isAll">A value indicating whether the field represents all columns.</param>
        /// <returns>The same field instance.</returns>
        public static T AsAll<T>(this T field, bool isAll = false)
            where T : IDbField
        {
            if (field != null)
            {
                field.IsAll = isAll;
            }

            return field;
        }

        /// <summary>
        /// Marks the given field as a primary key and returns the same field.
        /// </summary>
        /// <typeparam name="T">The type of the field.</typeparam>
        /// <param name="field">The field to mark.</param>
        /// <param name="isKey">A value indicating whether the field is a primary key.</param>
        /// <returns>The same field instance.</returns>
        public static T AsKey<T>(this T field, bool isKey = false)
            where T : IDbField
        {
            if (field != null)
            {
                field.IsKey = isKey;
            }

            return field;
        }

        /// <summary>
        /// Marks the given field as a foreign key and returns the same field.
        /// </summary>
        /// <typeparam name="T">The type of the field.</typeparam>
        /// <param name="field">The field to mark.</param>
        /// <param name="isForeignKey">A value indicating whether the field is a foreign key.</param>
        /// <returns>The same field instance.</returns>
        public static T AsForeignKey<T>(this T field, bool isForeignKey = false)
            where T : IDbField
        {
            if (field != null)
            {
                field.IsForeignKey = isForeignKey;
            }

            return field;
        }

        /// <summary>
        /// Sets the query of the given field and returns the same field.
        /// </summary>
        /// <typeparam name="T">The type of the field.</typeparam>
        /// <param name="field">The field on which the query is set.</param>
        /// <param name="query">The query to set on the field.</param>
        /// <returns>The same field instance.</returns>
        public static T WithQuery<T>(this T field, IDbQuery query)
            where T : IDbField
        {
            if (field != null)
            {
                field.Query = query;
            }

            return field;
        }

        /// <summary>
        /// Sets the size of the given field and returns the same field.
        /// </summary>
        /// <typeparam name="T">The type of the field.</typeparam>
        /// <param name="field">The field on which the size is set.</param>
        /// <param name="size">The size to set on the field.</param>
        /// <returns>The same field instance.</returns>
        public static T WithSize<T>(this T field, int? size)
            where T : IDbField
        {
            if (field != null)
            {
                field.Size = size;
            }

            return field;
        }

        /// <summary>
        /// Sets the value type of the given field and returns the same field.
        /// </summary>
        /// <typeparam name="T">The type of the field.</typeparam>
        /// <param name="field">The field on which the value type is set.</param>
        /// <param name="valueType">The value type to set on the field.</param>
        /// <returns>The same field instance.</returns>
        public static T WithValueType<T>(this T field, DataValueTypes valueType)
            where T : IDbField
        {
            if (field != null)
            {
                field.ValueType = valueType;
            }

            return field;
        }
    }
