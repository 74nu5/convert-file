namespace ConvertFile
{
    #region Usings

    using System;
    using System.Windows;
    using System.Windows.Controls;

    #endregion

    /// <summary>
    ///     Logique d'interaction pour ErrorBox.xaml
    /// </summary>
    public sealed partial class ErrorBox : Window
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

        private void Expander_Collapsed(object sender, RoutedEventArgs e)
        {
            this.Height -= this.TextBoxDetail.ActualHeight + this.TextBoxDetail.Margin.Bottom + this.TextBoxDetail.Margin.Top;
        }

        private void Expander_Expanded(object sender, RoutedEventArgs e)
        {
            if (Math.Abs(this.TextBoxDetail.ActualHeight) < 1)
            {
                this.TextBoxDetail.RenderSize = new Size(this.TextBoxDetail.ActualWidth, 150);
            }

            this.Height += this.TextBoxDetail.ActualHeight + this.TextBoxDetail.Margin.Bottom + this.TextBoxDetail.Margin.Top; ;
        }
    }
}
