namespace ConvertFile.Types
{
    #region Usings

    using System;
    using System.Collections.Generic;
    using System.Drawing;

    using ConvertFile.Properties;

    #endregion

    /// <summary>The jpeg.</summary>
    public class Jpeg : Format
    {
        #region Propriétés et indexeurs

        public override string Description => @"Joint Photographic Experts Group";

        /// <summary>Obtient la liste d'extensions.</summary>
        public override IEnumerable<string> ListeExtensions => new List<string> { ".jpeg", ".jpg" };

        /// <summary>Obtient l'icone.</summary>
        public override Image Icone => Resources.JPG;

        public override IEnumerable<Type> TypesDisponibles => new List<Type> { typeof(Bmp) };

        #endregion
    }
}
