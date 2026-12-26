using System;
using System.Drawing;
using System.IO;

namespace CollegeManagementSystem.Properties
{
    /// <summary>
    /// Loads the UI images shipped in the repository's assests folder.
    /// The original project referenced a generated Resources.Designer.cs file
    /// that was not committed, which prevented clean builds on other machines.
    /// </summary>
    internal static class Resources
    {
        private static Image Load(string fileName)
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assests", fileName);
            if (!File.Exists(path))
                return null;

            using (Image source = Image.FromFile(path))
                return new Bitmap(source);
        }

        private static Image _school2;
        private static Image _departments;
        private static Image _fees;
        private static Image _teachers;
        private static Image _student;
        private static Image _landing;
        private static Image _school;

        internal static Image school2 { get { return _school2 ?? (_school2 = Load("school2.jfif")); } }
        internal static Image Departments { get { return _departments ?? (_departments = Load("Departments.jfif")); } }
        internal static Image fees1 { get { return _fees ?? (_fees = Load("fees.jfif")); } }
        internal static Image Teachers { get { return _teachers ?? (_teachers = Load("Teachers.jfif")); } }
        internal static Image Student { get { return _student ?? (_student = Load("Student.jfif")); } }
        internal static Image landing { get { return _landing ?? (_landing = Load("landing.jfif")); } }
        internal static Image school { get { return _school ?? (_school = Load("school.jfif")); } }
    }
}
