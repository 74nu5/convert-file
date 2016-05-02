namespace ConvertFile
{
    #region Usings

    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Windows;
    using System.Windows.Controls;

    using ConvertFile.Types;

    using Microsoft.Win32;

    #endregion

    /// <summary> Logique d'interaction pour MainWindow.xaml </summary>
    /// <seealso cref="System.Windows.Window" />
    /// <seealso cref="System.Windows.Markup.IComponentConnector" />
    public sealed partial class MainWindow
    {
        #region Champs

        /// <summary> The controleur </summary>
        private readonly ControleurPrincipal controleur;

        #endregion

        #region Constructeurs et destructeurs

        /// <summary> Initializes a new instance of the <see cref="MainWindow" /> class. </summary>
        public MainWindow()
        {
            this.controleur = new ControleurPrincipal();
            this.InitializeComponent();
        }

        #endregion

        #region Méthodes privées

        /// <summary> Handles the Click event of the OuvrirBtn control. </summary>
        /// <param name="sender"> The source of the event. </param>
        /// <param name="e"> The <see cref="RoutedEventArgs" /> instance containing the event data. </param>
        private void OuvrirBtn_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { FileName = "Fichier", Filter = "Tous les types (*)|*" };
            var result = dlg.ShowDialog();

            if (!result.HasValue || !result.Value)
            {
                return;
            }

            try
            {
                var fichierEntrée = this.controleur.ChargerFichierEntrée(dlg.FileName);
                this.IconeSource.Source = Utils.ConvertToImageSource(fichierEntrée);

                this.NomFichierSource.Text = Path.GetFileName(dlg.FileName);

                this.ListeTypeDestination.ItemsSource = this.controleur.GetFormatsDisponibles();
            }
            catch (UriFormatException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }
            catch (Exception ex) when (ex is KeyNotFoundException || ex is FileNotFoundException)
            {
                MessageBox.Show("Format de fichier non supporté. Veuillez choisir un autre fichier.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                Console.Error.WriteLine(ex.Message);
            }
        }

        /// <summary> Handles the Click event of the BtnConvertir control. </summary>
        /// <param name="sender"> The source of the event. </param>
        /// <param name="e"> The <see cref="RoutedEventArgs" /> instance containing the event data. </param>
        private void BtnConvertir_Click(object sender, RoutedEventArgs e)
        {
            /*to = (Format)listType.SelectedItem;

			Conversion c = new Conversion(from, to, fileFrom);
			c.convertir();*/
        }

        /// <summary> Handles the GotFocus event of the NomFichierCible control. </summary>
        /// <param name="sender"> The source of the event. </param>
        /// <param name="e"> The <see cref="RoutedEventArgs" /> instance containing the event data. </param>
        private void NomFichierCible_GotFocus(object sender, RoutedEventArgs e)
        {
        }

        /// <summary> Handles the SelectionChanged event of the ListType control. </summary>
        /// <param name="sender"> The source of the event. </param>
        /// <param name="e"> The <see cref="SelectionChangedEventArgs" /> instance containing the event data. </param>
        private void ListType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var typeDestination = (Format)((ComboBox)sender).SelectedItem;
            this.ImageTypeCible.Source = Utils.ConvertToImageSource(typeDestination.Icone);
            /*string uri = pathIco + types.Style + @"\" + types.Types[extCibleSelect].PathIcone;

			BitmapImage btmImg = new BitmapImage();
			btmImg.BeginInit();
			Uri u = new Uri(uri);
			btmImg.UriSource = u;
			btmImg.EndInit();
			imageTypeCible.Source = btmImg;*/
        }

        #endregion
    }
}