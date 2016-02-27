// --------------------------------------------------------------------------------------------------------------------
// <copyright file="EcranPrincipal.cs" company="Tanuscorp">
//   T@nu$ - 2015
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace ConvertFile
{
    #region Usings

    using System;
    using System.Reflection;
    using System.Windows.Forms;

    #endregion

    /// <summary>The ecran principal.</summary>
    public partial class EcranPrincipal : Form
    {
        #region Champs

        /// <summary>The controleur.</summary>
        private readonly ControleurPrincipal controleur;

        #endregion

        #region Constructeurs et destructeurs

        /// <summary>Initialise une nouvelle instance de la classe <see cref="EcranPrincipal" />.</summary>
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
        /// <exception cref="ArgumentException">
        ///     Un élément possédant la même clé existe déjà dans
        ///     <see cref="T:System.Collections.Generic.Dictionary`2" />.
        /// </exception>
        /// <exception cref="ArgumentNullException"><paramref name="key" /> a la valeur null.</exception>
        public EcranPrincipal()
        {
            this.controleur = new ControleurPrincipal();
            this.InitializeComponent();
        }

        #endregion

        #region Méthodes privées

        /// <summary>The open file btn_ click.</summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        private void OpenFileBtn_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = this.inputOfd.ShowDialog();
            if (dialogResult != DialogResult.OK)
            {
                return;
            }

            this.inputImage.Image = this.controleur.ChargerFichierEntrée(this.inputOfd.FileName);
            this.inputTb.Text = this.inputOfd.FileName;
        }

        #endregion
    }
}