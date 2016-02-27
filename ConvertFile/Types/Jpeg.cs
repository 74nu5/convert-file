// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Jpeg.cs" company="Tanuscorp">
//   T@nu$ - 2015
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace ConvertFile.Types
{
    #region Usings

    using System.Collections.Generic;
    using System.Drawing;

    using ConvertFile.Properties;

    #endregion

    /// <summary>The jpeg.</summary>
    public class Jpeg : IType
    {
        #region Propriétés et indexeurs

        /// <summary>Obtient la liste d'extensions.</summary>
        public List<string> ListeExtensions => new List<string> { ".jpeg", ".jpg" };

        /// <summary>Obtient l'icone.</summary>
        public Image Icone => Resources.JPG;

        #endregion
    }
}