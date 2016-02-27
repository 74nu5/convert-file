namespace ConvertFile.Types
{
    #region Usings

    using System;
    using System.Collections.Generic;
    using System.Drawing;

    using ConvertFile.Properties;

    #endregion

    public class Bmp : Format
    {
        #region Propriétés et indexeurs

        public override string Description => @"Bitmap";

        public override Image Icone => Resources.BMP;

        public override IEnumerable<Type> TypesDisponibles => new List<Type> { typeof(Jpeg) };

        public override IEnumerable<string> ListeExtensions => new List<string> { ".bmp" };

        #endregion
    }
}
