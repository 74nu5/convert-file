using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using ConvertFile.Modele;

namespace ConvertFile
{
	/// <summary>
	/// Logique d'interaction pour MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{

		FileStream f;
		string filename, extSource;

		Conversions types;

		Format from, to;
		private string pathIco = @"C:\Users\Tanus\Documents\Visual Studio 2010\Projects\ConvertFile\ConvertFile\Images\Icones\FilesTypes\";
		private FileStream fileFrom;

		public MainWindow()
		{
			InitializeComponent();
		}

		private void Window_Loaded(object sender, RoutedEventArgs e)
		{
			types = Conversions.getTypesSupported();
		}

		private void open_click(object sender, RoutedEventArgs e)
		{
			// Configure open file dialog box
			Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
			dlg.FileName = "Fichier"; // Default file name
			//dlg.DefaultExt = ".txt"; // Default file extension
			dlg.Filter = "Tous les types (*)|*"; // Filter files by extension

			// Show open file dialog box
			Nullable<bool> result = dlg.ShowDialog();

			// Process open file dialog box results
			if (result == true)
			{
				// Open document
				filename = dlg.FileName;
				Console.WriteLine(filename);
				try
				{
					fileFrom = File.Open(filename, FileMode.Open);
				}
				catch (Exception ex)
				{
					System.Console.Error.WriteLine(ex.Message);
				}

				extSource = System.IO.Path.GetExtension(fileFrom.Name).TrimStart('.').ToUpper();
				BitmapImage btmImg = new BitmapImage();
				btmImg.BeginInit();

				//Console.WriteLine(uri);
				try
				{
					string uri = pathIco + types.Style + @"\" + types.Types[extSource].PathIcone;
					Uri u = new Uri(uri);
					btmImg.UriSource = u;
					btmImg.EndInit();
					iconeSource.Source = btmImg;
					nomFichierSource.Text = System.IO.Path.GetFileName(fileFrom.Name);

					listType.ItemsSource = types.ListConversions[types.Types[extSource]];
					from = types.Types[extSource];


				}
				catch (UriFormatException ex)
				{
					Console.Error.WriteLine(ex.Message);
				}
				catch (FileNotFoundException ex)
				{
					MessageBox.Show("Format de fichier non supporté !", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
					Console.Error.WriteLine(ex.Message);
				}
				catch (KeyNotFoundException ex)
				{
					MessageBox.Show("Format de fichier non supporté !", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
					Console.Error.WriteLine(ex.Message);
				}
			}
		}

		private void btnConvertir_Click(object sender, RoutedEventArgs e)
		{
			to = (Format)listType.SelectedItem;

			Conversion c = new Conversion(from, to, fileFrom);
			c.convertir();
		}

		private void nomFichierCible_GotFocus(object sender, RoutedEventArgs e)
		{
			// Configure open file dialog box
			Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
			dlg.CheckFileExists = false;
			dlg.FileName = "Fichier"; // Default file name
			//dlg.DefaultExt = ".txt"; // Default file extension
			dlg.Filter = "Tous les types (*)|*"; // Filter files by extension

			// Show open file dialog box
			Nullable<bool> result = dlg.ShowDialog();

			// Process open file dialog box results
			if (result == true)
			{
				filename = dlg.FileName;
				Console.WriteLine(filename);
				try
				{
					f = File.Open(filename, FileMode.Create);
				}
				catch (Exception ex)
				{
					System.Console.Error.WriteLine(ex.Message);
				}
			}
		}

		private void listType_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			string extCibleSelect = ((Format)((ComboBox)sender).SelectedItem).Nom;
			string uri = pathIco + types.Style + @"\" + types.Types[extCibleSelect].PathIcone;

			BitmapImage btmImg = new BitmapImage();
			btmImg.BeginInit();
			Uri u = new Uri(uri);
			btmImg.UriSource = u;
			btmImg.EndInit();
			imageTypeCible.Source = btmImg;
		}


	}
}
