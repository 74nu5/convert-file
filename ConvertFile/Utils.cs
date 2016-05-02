namespace ConvertFile
{
    #region Usings

    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Drawing.Imaging;
    using System.IO;
    using System.Linq;
    using System.Windows.Media;
    using System.Windows.Media.Imaging;

    #endregion

    /// <summary> The utils. </summary>
    public static class Utils
    {
        #region Méthodes publiques

        /// <summary> The types implementing interface. </summary>
        /// <param name="desiredType"> The desired type. </param>
        /// <returns> The <see cref="IEnumerable&lt;Format&gt;" />. </returns>
        public static IEnumerable<Type> TypesImplementingInterface(Type desiredType)
        {
            return
                AppDomain.CurrentDomain.GetAssemblies()
                         .SelectMany(assembly => assembly.GetTypes())
                         .Where(type => DoesTypeSupportInterface(type, desiredType) && !type.IsInterface && !type.IsAbstract);
        }

        /// <summary> Méthode de conversion d'un Image en ImageSource </summary>
        /// <param name="value"> Image à convertir </param>
        /// <returns> Image convertie </returns>
        public static ImageSource ConvertToImageSource(Image value)
        {
            BitmapImage image;
            using (var ms = new MemoryStream())
            {
                value.Save(ms, ImageFormat.Bmp);
                image = new BitmapImage();
                image.BeginInit();
                ms.Seek(0, SeekOrigin.Begin);
                image.StreamSource = ms;
            }
            image.EndInit();
            return image;
        }

        #endregion

        #region Méthodes privées

        /// <summary> The does type support interface. </summary>
        /// <param name="type"> The type. </param>
        /// <param name="inter"> The inter. </param>
        /// <returns> The <see cref="bool" />. </returns>
        private static bool DoesTypeSupportInterface(Type type, Type inter)
        {
            return inter.IsAssignableFrom(type) || type.GetInterfaces().Any(i => i.IsGenericType && (i.GetGenericTypeDefinition() == inter));
        }

        #endregion
    }
}