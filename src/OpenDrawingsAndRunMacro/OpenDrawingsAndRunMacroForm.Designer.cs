namespace OpenDrawingsAndRunMacro
{
    partial class OpenDrawingsAndRunMacroForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OpenDrawingsAndRunMacroForm));
            this.run_button = new System.Windows.Forms.Button();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.percentage_label = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.cancel_button = new System.Windows.Forms.Button();
            this.macro_listBox = new System.Windows.Forms.ListBox();
            this.info_label = new System.Windows.Forms.Label();
            this.runInfo_label = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // run_button
            // 
            this.run_button.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.structuresExtender.SetAttributeName(this.run_button, null);
            this.structuresExtender.SetAttributeTypeName(this.run_button, null);
            this.structuresExtender.SetBindPropertyName(this.run_button, null);
            this.run_button.Location = new System.Drawing.Point(1, 305);
            this.run_button.Margin = new System.Windows.Forms.Padding(1);
            this.run_button.MinimumSize = new System.Drawing.Size(80, 30);
            this.run_button.Name = "run_button";
            this.run_button.Size = new System.Drawing.Size(80, 30);
            this.run_button.TabIndex = 0;
            this.run_button.Text = "Run";
            this.run_button.UseVisualStyleBackColor = true;
            this.run_button.Click += new System.EventHandler(this.Run_button_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.structuresExtender.SetAttributeName(this.progressBar1, null);
            this.structuresExtender.SetAttributeTypeName(this.progressBar1, null);
            this.structuresExtender.SetBindPropertyName(this.progressBar1, null);
            this.tableLayoutPanel1.SetColumnSpan(this.progressBar1, 3);
            this.progressBar1.Location = new System.Drawing.Point(1, 289);
            this.progressBar1.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(342, 12);
            this.progressBar1.TabIndex = 1;
            // 
            // percentage_label
            // 
            this.percentage_label.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.structuresExtender.SetAttributeName(this.percentage_label, null);
            this.structuresExtender.SetAttributeTypeName(this.percentage_label, null);
            this.percentage_label.AutoSize = true;
            this.structuresExtender.SetBindPropertyName(this.percentage_label, null);
            this.percentage_label.Location = new System.Drawing.Point(345, 287);
            this.percentage_label.Margin = new System.Windows.Forms.Padding(1);
            this.percentage_label.Name = "percentage_label";
            this.percentage_label.Size = new System.Drawing.Size(23, 15);
            this.percentage_label.TabIndex = 2;
            this.percentage_label.Text = "0%";
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.WorkerReportsProgress = true;
            this.backgroundWorker1.WorkerSupportsCancellation = true;
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.BackgroundWorker1_DoWork);
            this.backgroundWorker1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.BackgroundWorker1_ProgressChanged);
            this.backgroundWorker1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.BackgroundWorker1_RunWorkerCompleted);
            // 
            // cancel_button
            // 
            this.cancel_button.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.structuresExtender.SetAttributeName(this.cancel_button, null);
            this.structuresExtender.SetAttributeTypeName(this.cancel_button, null);
            this.structuresExtender.SetBindPropertyName(this.cancel_button, null);
            this.tableLayoutPanel1.SetColumnSpan(this.cancel_button, 2);
            this.cancel_button.Location = new System.Drawing.Point(288, 305);
            this.cancel_button.Margin = new System.Windows.Forms.Padding(1);
            this.cancel_button.MinimumSize = new System.Drawing.Size(80, 30);
            this.cancel_button.Name = "cancel_button";
            this.cancel_button.Size = new System.Drawing.Size(80, 30);
            this.cancel_button.TabIndex = 3;
            this.cancel_button.Text = "Cancel task";
            this.cancel_button.UseVisualStyleBackColor = true;
            this.cancel_button.Click += new System.EventHandler(this.Cancel_button_Click);
            // 
            // macro_listBox
            // 
            this.macro_listBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.structuresExtender.SetAttributeName(this.macro_listBox, null);
            this.structuresExtender.SetAttributeTypeName(this.macro_listBox, null);
            this.structuresExtender.SetBindPropertyName(this.macro_listBox, null);
            this.tableLayoutPanel1.SetColumnSpan(this.macro_listBox, 4);
            this.macro_listBox.FormattingEnabled = true;
            this.macro_listBox.ItemHeight = 15;
            this.macro_listBox.Location = new System.Drawing.Point(1, 1);
            this.macro_listBox.Margin = new System.Windows.Forms.Padding(1);
            this.macro_listBox.Name = "macro_listBox";
            this.macro_listBox.Size = new System.Drawing.Size(367, 259);
            this.macro_listBox.TabIndex = 4;
            this.macro_listBox.SelectedIndexChanged += new System.EventHandler(this.Macro_listBox_SelectedIndexChanged);
            // 
            // info_label
            // 
            this.info_label.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.structuresExtender.SetAttributeName(this.info_label, null);
            this.structuresExtender.SetAttributeTypeName(this.info_label, null);
            this.info_label.AutoSize = true;
            this.structuresExtender.SetBindPropertyName(this.info_label, null);
            this.tableLayoutPanel1.SetColumnSpan(this.info_label, 4);
            this.info_label.Location = new System.Drawing.Point(1, 268);
            this.info_label.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
            this.info_label.Name = "info_label";
            this.info_label.Size = new System.Drawing.Size(28, 15);
            this.info_label.TabIndex = 5;
            this.info_label.Text = "Info";
            // 
            // runInfo_label
            // 
            this.runInfo_label.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.structuresExtender.SetAttributeName(this.runInfo_label, null);
            this.structuresExtender.SetAttributeTypeName(this.runInfo_label, null);
            this.runInfo_label.AutoSize = true;
            this.structuresExtender.SetBindPropertyName(this.runInfo_label, null);
            this.runInfo_label.Location = new System.Drawing.Point(83, 312);
            this.runInfo_label.Margin = new System.Windows.Forms.Padding(1);
            this.runInfo_label.Name = "runInfo_label";
            this.runInfo_label.Size = new System.Drawing.Size(142, 15);
            this.runInfo_label.TabIndex = 6;
            this.runInfo_label.Text = "Waiting for cancellation...";
            // 
            // tableLayoutPanel1
            // 
            this.structuresExtender.SetAttributeName(this.tableLayoutPanel1, null);
            this.structuresExtender.SetAttributeTypeName(this.tableLayoutPanel1, null);
            this.structuresExtender.SetBindPropertyName(this.tableLayoutPanel1, null);
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.Controls.Add(this.cancel_button, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.macro_listBox, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.info_label, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.runInfo_label, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.run_button, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.progressBar1, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.percentage_label, 3, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.Size = new System.Drawing.Size(369, 336);
            this.tableLayoutPanel1.TabIndex = 7;
            // 
            // OpenDrawingsAndRunMacroForm
            // 
            this.structuresExtender.SetAttributeName(this, null);
            this.structuresExtender.SetAttributeTypeName(this, null);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.structuresExtender.SetBindPropertyName(this, null);
            this.ClientSize = new System.Drawing.Size(369, 336);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(320, 300);
            this.Name = "OpenDrawingsAndRunMacroForm";
            this.ShowInTaskbar = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Open drawings and run macro";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button run_button;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label percentage_label;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Button cancel_button;
        private System.Windows.Forms.ListBox macro_listBox;
        private System.Windows.Forms.Label info_label;
        private System.Windows.Forms.Label runInfo_label;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}