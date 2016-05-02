namespace ConvertFile
{
    #region Usings

    using System.Windows;
    using System.Windows.Threading;

    using log4net;

    #endregion

    /// <summary> Logique d'interaction pour App.xaml </summary>
    /// <seealso cref="System.Windows.Application" />
    public sealed partial class App
    {
        #region Champs

        private readonly ILog log = LogManager.GetLogger(typeof(App));

        #endregion

        #region Méthodes privées

        /// <summary> Currents the on dispatcher unhandled exception. </summary>
        /// <param name="sender"> The sender. </param>
        /// <param name="dispatcherUnhandledExceptionEventArgs"> The <see cref="DispatcherUnhandledExceptionEventArgs" /> instance
        ///     containing the event data. </param>
        private void CurrentOnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs dispatcherUnhandledExceptionEventArgs)
        {
            this.log.Error($"Une erreur est survenue : {dispatcherUnhandledExceptionEventArgs.Exception.Message}", dispatcherUnhandledExceptionEventArgs.Exception);

            var errorBox = new ErrorBox(dispatcherUnhandledExceptionEventArgs.Exception);

            var showDialog = errorBox.ShowDialog();
            if (showDialog.HasValue && showDialog.Value)
            {
                dispatcherUnhandledExceptionEventArgs.Handled = true;
            }
            else
            {
                Current.Shutdown(-1);
            }
        }

        #endregion

        /// <summary> Déclenche l'événement <see cref="E:System.Windows.Application.Startup" />. </summary>
        /// <param name="e"> <see cref="T:System.Windows.StartupEventArgs" /> qui contient les données d'événement. </param>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            Current.DispatcherUnhandledException += this.CurrentOnDispatcherUnhandledException;
        }
    }
}