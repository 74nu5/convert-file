namespace ConvertFile
{
    #region Usings

    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Drawing;
    using System.IO;
    using System.Linq;

    using ConvertFile.Types;

    using log4net;

    #endregion

    /// <summary> The controleur principal. </summary>
    public sealed class ControleurPrincipal
    {
        #region Champs

        /// <summary> The liste types. </summary>
        private readonly Dictionary<string, IType> listeTypes;

        /// <summary> The log. </summary>
        private readonly ILog log = LogManager.GetLogger(typeof(MainWindow));

        /// <summary> The input info. </summary>
        private FileInfo inputInfo;

        /// <summary> The current type. </summary>
        private IType inputFormat;

        #endregion

        #region Constructeurs et destructeurs

        /// <summary> Initialise une nouvelle instance de la classe <see cref="ControleurPrincipal" />. </summary>
        public ControleurPrincipal()
        {
            this.listeTypes = new Dictionary<string, IType>();
            foreach (var typeClass in
                Utils.TypesImplementingInterface(typeof(IType)).Select(type => Activator.CreateInstance(type) as IType).Where(type => type != null))
            {
                foreach (var extension in typeClass.ListeExtensions)
                {
                    this.listeTypes.Add(extension, typeClass);
                }
            }
        }

        #endregion

        #region Méthodes publiques

        /// <summary> The charger fichier entrée. </summary>
        /// <param name="fileName"> The file name. </param>
        /// <returns> The <see cref="string" />. </returns>
        /// <exception cref="ArgumentNullException"> Lève une exception si l'argument est null ou vide. </exception>
        public Image ChargerFichierEntrée(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                throw new ArgumentNullException(nameof(fileName));
            }

            try
            {
                this.inputInfo = new FileInfo(fileName);

                this.inputFormat = this.listeTypes[this.inputInfo.Extension.ToLower()];
            }
            catch (Exception keyNotFoundException)
            {
                this.log.Error("Erreur lors l'accès au fichier d'entrée", keyNotFoundException);
                throw;
            }

            return this.inputFormat.Icone;
        }

        /// <summary> Gets the formats disponibles. </summary>
        /// <returns> </returns>
        public IEnumerable GetFormatsDisponibles()
        {
            return (from typesDisponible in this.inputFormat.TypesDisponibles
                    select this.listeTypes.Values.FirstOrDefault(val => val.GetType() == typesDisponible)
                    into type
                    where type != null
                    select type);
        }

        #endregion
    }
}