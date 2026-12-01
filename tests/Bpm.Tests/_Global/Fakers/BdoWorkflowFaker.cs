using BindOpen.Bpm.Activities;
using BindOpen.Data;
using BindOpen.Data.Meta;
using BindOpen.Data.Schema;
using BindOpen.Scoping.Script;
using DeepEqual.Syntax;
using NUnit.Framework;

namespace BindOpen.Bpm.Tests
{
    /// <summary>
    /// This class provides a fake workflow for tests.
    /// </summary>
    public static class BdoWorkflowFaker
    {
        /// <summary>
        /// The path of the fake workflow XML file.
        /// </summary>
        public static readonly string XmlFilePath = SystemData.WorkingFolder + "Workflow.xml";

        /// <summary>
        /// The path of the fake workflow JSON file.
        /// </summary>
        public static readonly string JsonFilePath = SystemData.WorkingFolder + "Workflow.json";

        /// <summary>
        /// Creates a new fake workflow.
        /// </summary>
        /// <returns>The created fake workflow.</returns>
        public static IBdoWorkflow Fake()
        {
            var workflow =
                BdoBpm.NewWorkflow(
                    BdoBpm.NewTaskActivity("task").WithDataType("bindopen.labs.bpm$sendEmail"),
                    BdoBpm.NewSequence(
                        //SequenceKinds.Parallel
                        BdoBpm.NewSequence(
                            BdoBpm.NewTaskActivity()
                                .WithInputs(
                                    ("host", DataValueTypes.Text, BdoData.NewRef(BdoBpm.Workflow("this").Activity("sendmail").Output("host")._Value()))
                                )
                        ),
                        BdoBpm.NewSequence(
                        ),
                        BdoBpm.NewSequence(
                        )
                    )
                )
                .WithInputs(
                    ("input1", DataValueTypes.Text, 3),
                    ("input2", DataValueTypes.Text, "value2"))
                .WithDescription(("en", "This is a workflow"));

            return workflow;
        }

        /// <summary>
        /// Asserts that the given workflow is equal to the given reference.
        /// </summary>
        /// <param name="task">The workflow to consider.</param>
        /// <param name="reference">The reference to consider.</param>
        public static void AssertFake(IBdoWorkflow task, IBdoWorkflow reference)
        {
            Assert.That(task?.IsDeepEqual(reference) == true, "Bad workflow");
        }
    }
}
