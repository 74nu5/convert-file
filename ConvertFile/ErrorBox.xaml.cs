namespace ConvertFile
{
    #region Usings

    using System;
    using System.Windows;

    #endregion

    /// <summary>
    ///     Logique d'interaction pour ErrorBox.xaml
    /// </summary>
    public partial class ErrorBox : Window
    {
        #region Constructeurs et destructeurs

        public ErrorBox(Exception exception)
        {
            this.Exception = exception;
            this.InitializeComponent();
        }

        #endregion

        #region Propriétés et indexeurs

        public Exception Exception { get; }

        #endregion

        private void ContinuerBtn_OnClick(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }
    }
}
