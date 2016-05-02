namespace ConvertFile.Types
{
    #region Usings

    using System;
    using System.Collections.Generic;
    using System.Drawing;

    #endregion

    /// <summary> Interface de définition des types convertibles. </summary>
    public interface IType
    {
        #region Propriétés et indexeurs

        /// <summary> Gets the description. </summary>
        /// <value> The description. </value>
        string Description { get; }

        /// <summary> Gets the full description. </summary>
        /// <value> The full description. </value>
        string FullDescription { get; }

        /// <summary> Gets the liste extensions. </summary>
        /// <value> The liste extensions. </value>
        IEnumerable<string> ListeExtensions { get; }

        /// <summary> Gets the icone. </summary>
        /// <value> The icone. </value>
        Image Icone { get; }

        /// <summary> Gets the types disponibles. </summary>
        /// <value> The types disponibles. </value>
        IEnumerable<Type> TypesDisponibles { get; }

        #endregion
    }
}