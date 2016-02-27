namespace ConvertFile.Types
{
    #region Usings

    using System;
    using System.Collections.Generic;
    using System.Drawing;

    #endregion

    /// <summary>The Format interface.</summary>
    public abstract class Format : IType
    {
        #region Propriétés et indexeurs

        public abstract string Description { get; }

        public string FullDescription => $"({string.Join(", ", this.ListeExtensions)}) {this.Description}";

        /// <summary>Obtient la liste d'extensions.</summary>
        public abstract IEnumerable<string> ListeExtensions { get; }

        /// <summary>Obtient l'icone.</summary>
        public abstract Image Icone { get; }

        public abstract IEnumerable<Type> TypesDisponibles { get; }

        #endregion
    }
}
