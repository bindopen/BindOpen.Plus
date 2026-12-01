using BindOpen.Data;
using BindOpen.Data.Objects;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Databases.Relational
{

    /// <summary>
    /// This class represents the GroupBy clause of a database data query.
    /// </summary>
    public class DbQueryGroupByClause : BdoObject, IDbQueryGroupByClause
    {
        // ------------------------------------------
        // CONSTRUCTORS
        // ------------------------------------------

        #region Constructors

        /// <summary>
        /// Instantiates a new instance of the DbQueryGroupByClause class.
        /// </summary>
        public DbQueryGroupByClause()
        {
        }

        #endregion

        // ------------------------------------------
        // IDbObject Implementation
        // ------------------------------------------

        #region IDbObject

        /// <summary>
        /// 
        /// </summary>
        public IBdoExpression Expression { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public IDbQueryGroupByClause WithExpression(IBdoExpression expression)
        {
            Expression = expression;
            return this;
        }

        #endregion

        // ------------------------------------------
        // IDbQueryGroupByClause Implementation
        // ------------------------------------------

        #region IDbQueryGroupByClause

        /// <summary>
        /// Fields of this instance.
        /// </summary>
        public List<IDbField> Fields { get; set; }

        /// <summary>Sets the fields.</summary>
        public IDbQueryGroupByClause WithFields(params IDbField[] fields)
        {
            Fields = fields.ToList();
            return this;
        }

        /// <summary>Adds fields.</summary>
        /// <param name="fields">The fields.</param>
        public IDbQueryGroupByClause AddFields(params IDbField[] fields)
        {
            Fields ??= new List<IDbField>();
            Fields.AddRange(fields);
            return this;
        }

        #endregion

        // ------------------------------------------
        // IBdoObject Implementation
        // ------------------------------------------

        #region IBdoObject

        /// <summary>
        /// Clones this instance.
        /// </summary>
        /// <returns>Returns the cloned instance.</returns>
        public override object Clone()
        {
            var clone = base.Clone<IDbQueryGroupByClause>();
            clone.Fields = Fields?.Select(p => p.Clone<IDbField>()).ToList();

            return clone;
        }

        #endregion
    }
}