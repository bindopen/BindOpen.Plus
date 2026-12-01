using BindOpen.Data;
using Bogus;
using NUnit.Framework;

namespace BindOpen.Bpm.Tests
{
    /// <summary>
    /// This class provides a fake task for tests.
    /// </summary>
    public static class BdoTaskFaker
    {
        /// <summary>
        /// The path of the fake task XML file.
        /// </summary>
        public static readonly string XmlFilePath = SystemData.WorkingFolder + "Task.xml";

        /// <summary>
        /// The path of the fake task JSON file.
        /// </summary>
        public static readonly string JsonFilePath = SystemData.WorkingFolder + "Task.json";

        /// <summary>
        /// Creates a new fake task.
        /// </summary>
        /// <returns>The created fake task.</returns>
        public static dynamic Fake()
        {
            var f = new Faker();
            return new
            {
                boolValue = f.Random.Bool(),
                intValue = f.Random.Int(800),
                enumValue = ActionPriorities.High,
                stringValue = f.Lorem.Word()
            };
        }

        /// <summary>
        /// Asserts that the given task is equal to the given reference.
        /// </summary>
        /// <param name="task">The task to consider.</param>
        /// <param name="reference">The reference to consider.</param>
        public static void AssertFake(TaskFake task, dynamic reference)
        {
            Assert.That(task != null, "Task missing");

            Assert.That(task.BoolValue == reference.boolValue, "Bad task - Boolean value");
            Assert.That(task.EnumValue.ToString() == reference.enumValue.ToString(), "Bad task - Enumeration value");
            Assert.That(task.IntValue == reference.intValue, "Bad task - Integer value");
            Assert.That(task.StringValue == reference.stringValue, "Bad task - String value");
        }
    }
}
