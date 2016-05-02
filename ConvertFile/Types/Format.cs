namespace ConvertFile.Types
{
    #region Usings

    using System;
    using System.Collections.Generic;
    using System.Drawing;

    #endregion

    /// <summary> The Format interface. </summary>
    /// <seealso cref="ConvertFile.Types.IType" />
    public abstract class Format : IType
    {
        #region Propriétés et indexeurs

        /// <summary> Gets the description. </summary>
        /// <value> The description. </value>
        public abstract string Description { get; }

        /// <summary> Gets the full description. </summary>
        /// <value> The full description. </value>
        public string FullDescription => $"({string.Join(", ", this.ListeExtensions)}) {this.Description}";

        /// <summary> Obtient la liste d'extensions. </summary>
        /// <value> The liste extensions. </value>
        public abstract IEnumerable<string> ListeExtensions { get; }

        /// <summary> Obtient l'icone. </summary>
        /// <value> The icone. </value>
        public abstract Image Icone { get; }

        /// <summary> Gets the types disponibles. </summary>
        /// <value> The types disponibles. </value>
        public abstract IEnumerable<Type> TypesDisponibles { get; }

        #endregion
    }
}