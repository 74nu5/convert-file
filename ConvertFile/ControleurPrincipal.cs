// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ControleurPrincipal.cs" company="Tanuscorp">
//   T@nu$ - 2015
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace ConvertFile
{
    #region Usings

    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.IO;
    using System.Linq;
    using System.Reflection;

    using ConvertFile.Types;

    using log4net;

    #endregion

    /// <summary>The controleur principal.</summary>
    public class ControleurPrincipal
    {
        #region Champs

        /// <summary>The liste types.</summary>
        private readonly Dictionary<string, IType> listeTypes;

        /// <summary>The log.</summary>
        private readonly ILog log = LogManager.GetLogger(typeof(EcranPrincipal));

        /// <summary>The input info.</summary>
        private FileInfo inputInfo;

        /// <summary>The current type.</summary>
        private IType inputType;

        #endregion

        #region Constructeurs et destructeurs

        /// <summary>Initialise une nouvelle instance de la classe <see cref="ControleurPrincipal" />.</summary>
        /// <exception cref="ArgumentNullException"><paramref name="key" /> a la valeur null.</exception>
        /// <exception cref="ArgumentException">
        ///     Un élément possédant la même clé existe déjà dans
        ///     <see cref="T:System.Collections.Generic.Dictionary`2" />.
        /// </exception>
        /// <exception cref="TargetInvocationException">A static initializer is invoked and throws an exception. </exception>
        /// <exception cref="AppDomainUnloadedException">
        ///     La tentative d'opération est en cours sur un domaine d'application non
        ///     chargé.
        /// </exception>
        /// <exception cref="NotSupportedException">
        ///     The invoked method is not supported in the base class.Derived classes must
        ///     provide an implementation.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        ///     The current type is not a generic type.That is,
        ///     <see cref="P:System.Type.IsGenericType" /> returns false.
        /// </exception>
        public ControleurPrincipal()
        {
            this.listeTypes = new Dictionary<string, IType>();
            foreach (IType typeClass in Utils.TypesImplementingInterface(typeof(IType)).Select(type => Activator.CreateInstance(type) as IType).Where(type => type != null))
            {
                foreach (string extension in typeClass.ListeExtensions)
                {
                    this.listeTypes.Add(extension, typeClass);
                }
            }
        }

        #endregion

        #region Méthodes publiques

        /// <summary>The charger fichier entrée.</summary>
        /// <param name="fileName">The file name.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public Image ChargerFichierEntrée(string fileName)
        {
            try
            {
                this.inputInfo = new FileInfo(fileName);

                this.inputType = this.listeTypes[this.inputInfo.Extension.ToLower()];

                return this.inputType.Icone;
            }
            catch (Exception ex)
            {
                this.log.Error("Erreur lors l'accès au fichier d'entrée", ex);
                return null;
            }
        }

        #endregion
    }
}