using BindOpen.Data;
using BindOpen.Data.Conditions;
using BindOpen.Data.Meta;
using BindOpen.Logging;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BindOpen.Bpm.Processing
{
    /// <summary>
    /// This class represents a job.
    /// </summary>
    public class ProcessExecutionDto : IBdoDto
    {
        // ------------------------------------------
        // PROPERTIES
        // ------------------------------------------

        #region Properties

        /// <summary>
        /// The custom status of this instance.
        /// </summary>
        [JsonPropertyName("custom.status")]
        [XmlElement("custom.status")]
        public string CustomStatus { get; set; }

        /// <summary>
        /// The end date of this instance.
        /// </summary>
        [JsonPropertyName("end.date")]
        [XmlElement("end.date")]
        public string EndDate { get; set; }

        /// <summary>
        /// The location of this instance.
        /// </summary>
        [JsonPropertyName("location")]
        [XmlElement("location")]
        public string Location { get; set; }

        /// <summary>
        /// The progress index of this instance.
        /// </summary>
        [JsonPropertyName("progressIndex")]
        [XmlElement("progressIndex")]
        public float ProgressIndex { get; set; }

        /// <summary>
        /// The maximum progress of this instance.
        /// </summary>
        [JsonPropertyName("progressMax")]
        [XmlElement("progressMax")]
        public float ProgressMax { get; set; }

        /// <summary>
        /// The restart date of this instance.
        /// </summary>
        [JsonPropertyName("restartDate")]
        [XmlElement("restartDate")]
        public string RestartDate { get; set; }

        /// <summary>
        /// The result level of this instance.
        /// </summary>
        [JsonPropertyName("resultLevel")]
        [XmlElement("resultLevel")]
        public int ResultLevel { get; set; }

        /// <summary>
        /// The start date of this instance.
        /// </summary>
        [JsonPropertyName("startDate")]
        [XmlElement("startDate")]
        public string StartDate { get; set; }

        /// <summary>
        /// The state of this instance.
        /// </summary>
        [JsonPropertyName("date")]
        [XmlElement("date")]
        public ProcessExecutionState State { get; set; }

        /// <summary>
        /// The status of this instance.
        /// </summary>
        [JsonPropertyName("status")]
        [XmlElement("status")]
        public ProcessExecutionStatus Status { get; set; }

        /// <summary>
        /// The identifier of this instance.
        /// </summary>
        [JsonPropertyName("id")]
        [XmlAttribute("id")]
        public string Id { get; set; }

        /// <summary>
        /// The condition of this instance.
        /// </summary>
        [JsonPropertyName("conditiion")]
        [XmlElement("conditiion")]
        public ConditionDto Condition { get; set; }

        /// <summary>
        /// The detail of this instance.
        /// </summary>
        [JsonPropertyName("detail")]
        [XmlElement("detail")]
        public MetaSetDto Detail { get; set; }

        #endregion

        // ------------------------------------------
        // CONSTRUCTORS
        // ------------------------------------------

        #region Constructors

        /// <summary>
        /// Instantiates a new instance of the ProcessExecutionDto class.
        /// </summary>
        public ProcessExecutionDto()
        {
        }

        #endregion
    }
}
