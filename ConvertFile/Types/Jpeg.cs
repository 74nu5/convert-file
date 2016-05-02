namespace ConvertFile.Types
{
    #region Usings

    using System;
    using System.Collections.Generic;
    using System.Drawing;

    using ConvertFile.Properties;

    #endregion

    /// <summary> The jpeg. </summary>
    /// <seealso cref="ConvertFile.Types.Format" />
    public sealed class Jpeg : Format
    {
        #region Propriétés et indexeurs

        /// <summary> Gets the description. </summary>
        /// <value> The description. </value>
        public override string Description => @"Joint Photographic Experts Group";

        /// <summary> Obtient la liste d'extensions. </summary>
        /// <value> The liste extensions. </value>
        public override IEnumerable<string> ListeExtensions => new List<string> { ".jpeg", ".jpg" };

        /// <summary> Obtient l'icone. </summary>
        /// <value> The icone. </value>
        public override Image Icone => Resources.JPG;

        /// <summary> Gets the types disponibles. </summary>
        /// <value> The types disponibles. </value>
        public override IEnumerable<Type> TypesDisponibles => new List<Type> { typeof(Bmp) };

        #endregion
    }
}