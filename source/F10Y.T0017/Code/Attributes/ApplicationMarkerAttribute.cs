using System;

using F10Y.T0000;


namespace F10Y.T0017
{
    /// <summary>
    /// Attribute indicating a method is the entry-point method of an application.
    /// </summary>
    /// <remarks>
    /// The marker attribute is useful for surveying application methods and building a catalogue of applications.
    /// </remarks>
    [AttributeUsage(AttributeTargets.Method, // Applications are the same as functions (just the Main methods).
        AllowMultiple = false, // No.
        Inherited = false // Make inheritors all use the marker type.
        )]
    [MarkerAttributeMarker]
    public class ApplicationMarkerAttribute : Attribute
    {
        /// <summary>
        /// Allows specifying that a method is *not* an application.
        /// This is useful for marking methods that end up canonical application code file locations, but are not applications.
        /// </summary>
        public bool Is_Application { get; }


        public ApplicationMarkerAttribute(
            bool is_Application = true)
        {
            this.Is_Application = is_Application;
        }
    }
}
