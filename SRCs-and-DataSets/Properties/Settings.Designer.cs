using System.Configuration;

namespace CollegeManagementSystem.Properties
{
    /// <summary>
    /// Runtime accessor for the typed-dataset connection string.
    /// </summary>
    internal sealed class Settings
    {
        private static readonly Settings _default = new Settings();

        internal static Settings Default
        {
            get { return _default; }
        }

        internal string CollegeDBConnectionString
        {
            get
            {
                ConnectionStringSettings setting =
                    ConfigurationManager.ConnectionStrings[
                        "CollegeManagementSystem.Properties.Settings.CollegeDBConnectionString"];

                return setting == null ? string.Empty : setting.ConnectionString;
            }
        }

        private Settings()
        {
        }
    }
}
