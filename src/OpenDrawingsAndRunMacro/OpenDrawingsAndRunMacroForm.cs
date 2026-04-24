/* Copyright 2018 Dawid Dyrcz 
 * See License.txt file 
 */
using System;
using Tekla.Structures.Dialog;
using System.Windows.Forms;
using TSD = Tekla.Structures.Drawing;
using System.Collections.Generic;

namespace OpenDrawingsAndRunMacro
{
    public partial class OpenDrawingsAndRunMacroForm : ApplicationFormBase
    {
        public OpenDrawingsAndRunMacroForm()
        {
            InitializeComponent();
            base.InitializeForm();
            _drawingHandler = new TSD.DrawingHandler();
            runInfo_label.Text = "";
        }

        private readonly TSD.DrawingHandler _drawingHandler;
        private readonly string _xsMacroDirectory = "XS_MACRO_DIRECTORY";
        private readonly string _drawingMacrosDirectoryName = "drawings";
        private bool _runClicked = false;
        private bool _cancelClicked = false;
        private System.Diagnostics.Stopwatch _stopwatch;
        private MacroInfo selectedMacro = null;
        private void Run_button_Click(object sender, EventArgs e)
        {
            if (new Tekla.Structures.Model.Model().GetConnectionStatus() == false)
                return;

            selectedMacro = this.macro_listBox.SelectedItem as MacroInfo;
            var selectedDrawingsCount = _drawingHandler.GetDrawingSelector().GetSelected().GetSize();

            if (selectedDrawingsCount <= 0)
            {
                MessageBox.Show("Nothing selected", "Nothing selected", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var dialogResult = MessageBox.Show("Do you want to modify " + selectedDrawingsCount + " selected drawings?", "Are you sure?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (dialogResult == DialogResult.Yes)
            {
                this.macro_listBox.Enabled = false;
                _stopwatch = new System.Diagnostics.Stopwatch();
                _stopwatch.Start();
                InfoLabelUpdate();
                _runClicked = true;
                runInfo_label.Text = "Task is in progress...";
                this.progressBar1.Maximum = 100;
                this.progressBar1.Value = 0;
                backgroundWorker1.RunWorkerAsync();
            }
        }

        private void BackgroundWorker1_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            _cancelClicked = false;

            if (selectedMacro is null)
                return;
            System.Threading.Thread.Sleep(2000); //Wait for cancel click 

            var backgroundWorker = sender as System.ComponentModel.BackgroundWorker;
            if (backgroundWorker1.CancellationPending)
                return;

            var drawingHandler = new TSD.DrawingHandler();
            var selectedDrawings = drawingHandler.GetDrawingSelector().GetSelected();
            var drawingsCount = selectedDrawings.GetSize();
            int numberOfChangedDrawings = 0;

            string macroPath;

            if (ModelSettings.TeklaVersion < new Version(2022, 99))
            {
                macroPath = selectedMacro.RelativePath;
            }
            else
            {
                macroPath = selectedMacro.FullPath;
            }

            while (selectedDrawings.MoveNext())
            {
                try
                {
                    //Check cancellation
                    System.Threading.Thread.Sleep(100);
                    if (backgroundWorker1.CancellationPending)
                        break;
                    numberOfChangedDrawings++;

                    //Open drawing
                    var currentDrawing = selectedDrawings.Current;
                    drawingHandler.SetActiveDrawing(currentDrawing, true);

                    //Run macro
                    Tekla.Structures.Model.Operations.Operation.RunMacro(macroPath);
                    System.Threading.Thread.Sleep(100);

                    //Save and close drawing
                    drawingHandler.CloseActiveDrawing(true);

                    //Update progressBar
                    int percentage = numberOfChangedDrawings * 100 / drawingsCount;
                    backgroundWorker.ReportProgress(percentage);
                }
                catch { } //Drawings not up to date exception
            }

            e.Result = numberOfChangedDrawings + "/" + drawingsCount;
        }

        private void BackgroundWorker1_ProgressChanged(object sender, System.ComponentModel.ProgressChangedEventArgs e)
        {
            progressBar1.Value = e.ProgressPercentage;
            percentage_label.Text = e.ProgressPercentage.ToString() + "%";

            if (!_cancelClicked & _stopwatch.Elapsed.TotalMinutes >= 0.2 & e.ProgressPercentage >= 1)
            {
                var medFor1Percentage = _stopwatch.Elapsed.TotalMinutes / e.ProgressPercentage;
                var remMin = (100 - e.ProgressPercentage) * medFor1Percentage;
                runInfo_label.Text = Math.Ceiling(remMin) + " min remaining...";
            }
        }

        private void BackgroundWorker1_RunWorkerCompleted(object sender, System.ComponentModel.RunWorkerCompletedEventArgs e)
        {
            MessageBox.Show("Task has been completed\nChanged " + e.Result + " drawings");
            percentage_label.Text = "0%";
            runInfo_label.Text = "";
            this.progressBar1.Value = 0;
            _runClicked = false;
            _cancelClicked = false;
            _stopwatch.Stop();
            _stopwatch.Reset();
            this.macro_listBox.Enabled = true;
            this.TopMost = true;
            this.TopMost = false;
        }

        private void Cancel_button_Click(object sender, EventArgs e)
        {
            backgroundWorker1.CancelAsync();

            if (_runClicked)
            {
                Invoke(new MethodInvoker(() =>
                {
                    runInfo_label.Text = "Waiting for cancellation...";
                }));

                _cancelClicked = true;
            }
        }

        private void GetMacros()
        {
            var macroDirectoriesOption = "";
            List<string> macroDirectories = new List<string>();

            if (Tekla.Structures.TeklaStructuresSettings.GetAdvancedOption(_xsMacroDirectory, ref macroDirectoriesOption))
            {
                foreach (var currentMacroDirectory in macroDirectoriesOption.Split(';'))
                {
                    var drawingMacrosPath = System.IO.Path.Combine(currentMacroDirectory, _drawingMacrosDirectoryName);

                    if (System.IO.Directory.Exists(drawingMacrosPath))
                    {
                        macroDirectories.Add(drawingMacrosPath);
                    }
                }
            }

            bool localMacroDirectoryInModelFolder = ModelSettings.TeklaVersion >= new Version(2024, 0);

            if (localMacroDirectoryInModelFolder)
            {
                var model = new Tekla.Structures.Model.Model();
                var modelPath = model.GetInfo().ModelPath;
                var localPath = System.IO.Path.Combine(modelPath, "macros", "drawings");

                if (System.IO.Directory.Exists(localPath))
                {
                    macroDirectories.Add(localPath);
                }
            }


            var macroInfos = new List<MacroInfo>();

            foreach (var drawingMacrosPath in macroDirectories)
            {
                try
                {
                    var macroFiles = System.IO.Directory.GetFiles(drawingMacrosPath, "*.cs");

                    foreach (var currentPath in macroFiles)
                    {
                        var macroInfo = new MacroInfo(currentPath);
                        macroInfos.Add(macroInfo);
                    }
                }
                catch (Exception e) { System.Diagnostics.Debug.WriteLine(e.ToString()); }
            }

            macroInfos.Sort();

            this.macro_listBox.Items.Clear();
            this.macro_listBox.Items.AddRange(macroInfos.ToArray());
            if (macro_listBox.Items.Count > 0)
                this.macro_listBox.SelectedIndex = 0;
        }

        private void Macro_listBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (new Tekla.Structures.Model.Model().GetConnectionStatus())
            {
                selectedMacro = this.macro_listBox.SelectedItem as MacroInfo;
                if (selectedMacro != null)
                {
                    Tekla.Structures.Model.Operations.Operation.DisplayPrompt(selectedMacro.FullPath);
                    InfoLabelUpdate();
                }
            }
        }

        private void InfoLabelUpdate()
        {
            int selectedDrawingsCount = _drawingHandler.GetDrawingSelector().GetSelected().GetSize();
            string selectedMacroName = "";
            if (macro_listBox.SelectedItem != null)
                selectedMacroName = this.macro_listBox.SelectedItem.ToString();
            this.info_label.Text = string.Format("Open {0} selected drawings\n and run macro: {1}", selectedDrawingsCount, selectedMacroName);
        }

        private void Info_label_MouseMove(object sender, MouseEventArgs e)
        {
            InfoLabelUpdate();
        }


        //************
        //***************************
        //Pamietaj aby dodac event w designerze
        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (new Tekla.Structures.Model.Model().GetConnectionStatus())
            {
                MainWindow.Frame.AddExternalWindow(this.Name, this.Handle);
                _events = new Tekla.Structures.Model.Events();
                RegisterEventHandler();
                GetMacros();
            }

        }

        protected override void OnClosed(EventArgs e)
        {
            if (_events != null)
            {
                UnRegisterEventHandler();
                MainWindow.Frame.RemoveExternalWindow(this.Name, this.Handle);
            }
            base.OnClosed(e);
        }

        private Tekla.Structures.Model.Events _events = null;
        private readonly object _tsExitEventHandlerLock = new object();

        public void RegisterEventHandler()
        {
            _events.TeklaStructuresExit += Events_TeklaExitEvent;
            _events.Register();
        }

        public void UnRegisterEventHandler()
        {
            if (_events != null)
                _events.UnRegister();
        }

        void Events_TeklaExitEvent()
        {
            /* Make sure that the inner code block is running synchronously */
            lock (_tsExitEventHandlerLock)
            {
                Application.Exit();
            }
        }
    }
}
