namespace ConvertFile
{
    partial class EcranPrincipal
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EcranPrincipal));
            this.iconeNotification = new System.Windows.Forms.NotifyIcon(this.components);
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.statutAction = new System.Windows.Forms.ToolStripStatusLabel();
            this.inputGb = new System.Windows.Forms.GroupBox();
            this.conversionProgress = new System.Windows.Forms.ProgressBar();
            this.outputGb = new System.Windows.Forms.GroupBox();
            this.inputTb = new System.Windows.Forms.TextBox();
            this.openFileBtn = new System.Windows.Forms.Button();
            this.inputOfd = new System.Windows.Forms.OpenFileDialog();
            this.inputImage = new System.Windows.Forms.PictureBox();
            this.outputImage = new System.Windows.Forms.PictureBox();
            this.outputCb = new System.Windows.Forms.ComboBox();
            this.statusStrip1.SuspendLayout();
            this.inputGb.SuspendLayout();
            this.outputGb.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.inputImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.outputImage)).BeginInit();
            this.SuspendLayout();
            // 
            // iconeNotification
            // 
            this.iconeNotification.BalloonTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            resources.ApplyResources(this.iconeNotification, "iconeNotification");
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statutAction});
            resources.ApplyResources(this.statusStrip1, "statusStrip1");
            this.statusStrip1.Name = "statusStrip1";
            // 
            // statutAction
            // 
            this.statutAction.Name = "statutAction";
            resources.ApplyResources(this.statutAction, "statutAction");
            // 
            // inputGb
            // 
            resources.ApplyResources(this.inputGb, "inputGb");
            this.inputGb.Controls.Add(this.inputImage);
            this.inputGb.Controls.Add(this.openFileBtn);
            this.inputGb.Controls.Add(this.inputTb);
            this.inputGb.Name = "inputGb";
            this.inputGb.TabStop = false;
            // 
            // conversionProgress
            // 
            resources.ApplyResources(this.conversionProgress, "conversionProgress");
            this.conversionProgress.Name = "conversionProgress";
            // 
            // outputGb
            // 
            resources.ApplyResources(this.outputGb, "outputGb");
            this.outputGb.Controls.Add(this.outputCb);
            this.outputGb.Controls.Add(this.outputImage);
            this.outputGb.Name = "outputGb";
            this.outputGb.TabStop = false;
            // 
            // inputTb
            // 
            resources.ApplyResources(this.inputTb, "inputTb");
            this.inputTb.Name = "inputTb";
            // 
            // openFileBtn
            // 
            resources.ApplyResources(this.openFileBtn, "openFileBtn");
            this.openFileBtn.Name = "openFileBtn";
            this.openFileBtn.UseVisualStyleBackColor = true;
            this.openFileBtn.Click += new System.EventHandler(this.OpenFileBtn_Click);
            // 
            // inputOfd
            // 
            this.inputOfd.FileName = "openFileDialog1";
            // 
            // inputImage
            // 
            resources.ApplyResources(this.inputImage, "inputImage");
            this.inputImage.Name = "inputImage";
            this.inputImage.TabStop = false;
            // 
            // outputImage
            // 
            resources.ApplyResources(this.outputImage, "outputImage");
            this.outputImage.Name = "outputImage";
            this.outputImage.TabStop = false;
            // 
            // outputCb
            // 
            this.outputCb.FormattingEnabled = true;
            resources.ApplyResources(this.outputCb, "outputCb");
            this.outputCb.Name = "outputCb";
            // 
            // EcranPrincipal
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.outputGb);
            this.Controls.Add(this.conversionProgress);
            this.Controls.Add(this.inputGb);
            this.Controls.Add(this.statusStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "EcranPrincipal";
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.inputGb.ResumeLayout(false);
            this.inputGb.PerformLayout();
            this.outputGb.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.inputImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.outputImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NotifyIcon iconeNotification;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel statutAction;
        private System.Windows.Forms.GroupBox inputGb;
        private System.Windows.Forms.ProgressBar conversionProgress;
        private System.Windows.Forms.GroupBox outputGb;
        private System.Windows.Forms.Button openFileBtn;
        private System.Windows.Forms.TextBox inputTb;
        private System.Windows.Forms.OpenFileDialog inputOfd;
        private System.Windows.Forms.PictureBox inputImage;
        private System.Windows.Forms.PictureBox outputImage;
        private System.Windows.Forms.ComboBox outputCb;
    }
}

