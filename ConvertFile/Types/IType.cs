namespace ConvertFile.Types
{
    #region Usings

    using System;
    using System.Collections.Generic;
    using System.Drawing;

    #endregion

    public interface IType
    {
        #region Propriétés et indexeurs

        string Description { get; }

        string FullDescription { get; }

        IEnumerable<string> ListeExtensions { get; }

        Image Icone { get; }

        IEnumerable<Type> TypesDisponibles { get; }

        #endregion
    }
}
