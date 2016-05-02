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

    /// <summary>
    ///     Logique d'interaction pour MainWindow.xaml
    /// </summary>
    public partial class MainWindow
    {
        #region Champs

        private readonly ControleurPrincipal controleur;

        #endregion

        #region Constructeurs et destructeurs

        public MainWindow()
        {
            this.controleur = new ControleurPrincipal();
            this.InitializeComponent();
        }

        #endregion

        #region Méthodes privées

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { FileName = "Fichier", Filter = "Tous les types (*)|*" };
            var result = dlg.ShowDialog();

            if (!result.HasValue || !result.Value)
            {
                return;
            }

            var fichierEntrée = this.controleur.ChargerFichierEntrée(dlg.FileName);
            this.IconeSource.Source = Utils.ConvertToImageSource(fichierEntrée);

            try
            {
                this.NomFichierSource.Text = Path.GetFileName(dlg.FileName);

                this.ListeTypeDestination.ItemsSource = this.controleur.GetFormatsDisponibles();
            }
            catch (UriFormatException ex)
            {
                Console.Error.WriteLine(ex.Message);
            }
            catch (FileNotFoundException ex)
            {
                MessageBox.Show(
                    "Format de fichier non supporté !",
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Console.Error.WriteLine(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                MessageBox.Show(
                    "Format de fichier non supporté !",
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Console.Error.WriteLine(ex.Message);
            }
        }

        private void btnConvertir_Click(object sender, RoutedEventArgs e)
        {
            /*to = (Format)listType.SelectedItem;

			Conversion c = new Conversion(from, to, fileFrom);
			c.convertir();*/
        }

        private void nomFichierCible_GotFocus(object sender, RoutedEventArgs e)
        {
        }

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
