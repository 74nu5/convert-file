// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IType.cs" company="Tanuscorp">
//   T@nu$ - 2015
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace ConvertFile.Types
{
    #region Usings

    using System.Collections.Generic;
    using System.Drawing;

    #endregion

    /// <summary>The Type interface.</summary>
    public interface IType
    {
        /// <summary>Obtient la liste d'extensions.</summary>
        List<string> ListeExtensions { get; }

        /// <summary>Obtient l'icone.</summary>
        Image Icone { get; }
    }
}