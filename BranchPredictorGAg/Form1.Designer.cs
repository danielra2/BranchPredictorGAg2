namespace BranchPredictorGAg
{
    partial class Form1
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chartResults = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnSimulate = new System.Windows.Forms.Button();
            this.btnGraphHR = new System.Windows.Forms.Button();
            this.btnGraphPC = new System.Windows.Forms.Button();
            this.btnGraphArch = new System.Windows.Forms.Button();
            this.numI = new System.Windows.Forms.NumericUpDown();
            this.numK = new System.Windows.Forms.NumericUpDown();
            this.rbDirect = new System.Windows.Forms.RadioButton();
            this.rbFull = new System.Windows.Forms.RadioButton();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.numericLRU = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.chartResults)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numI)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numK)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLRU)).BeginInit();
            this.SuspendLayout();
            // 
            // chartResults
            // 
            chartArea2.Name = "ChartArea1";
            this.chartResults.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartResults.Legends.Add(legend2);
            this.chartResults.Location = new System.Drawing.Point(327, 3);
            this.chartResults.Name = "chartResults";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartResults.Series.Add(series2);
            this.chartResults.Size = new System.Drawing.Size(608, 316);
            this.chartResults.TabIndex = 0;
            this.chartResults.Text = "chart1";
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(12, 12);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(103, 28);
            this.btnLoad.TabIndex = 1;
            this.btnLoad.Text = "Incarca Fisier";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnSimulate
            // 
            this.btnSimulate.Location = new System.Drawing.Point(12, 46);
            this.btnSimulate.Name = "btnSimulate";
            this.btnSimulate.Size = new System.Drawing.Size(75, 23);
            this.btnSimulate.TabIndex = 2;
            this.btnSimulate.Text = "Simulare";
            this.btnSimulate.UseVisualStyleBackColor = true;
            this.btnSimulate.Click += new System.EventHandler(this.btnSimulate_Click);
            // 
            // btnGraphHR
            // 
            this.btnGraphHR.Location = new System.Drawing.Point(13, 76);
            this.btnGraphHR.Name = "btnGraphHR";
            this.btnGraphHR.Size = new System.Drawing.Size(148, 27);
            this.btnGraphHR.TabIndex = 3;
            this.btnGraphHR.Text = "Grafic Ap = f(HR)";
            this.btnGraphHR.UseVisualStyleBackColor = true;
            this.btnGraphHR.Click += new System.EventHandler(this.btnGraphHR_Click);
            // 
            // btnGraphPC
            // 
            this.btnGraphPC.Location = new System.Drawing.Point(13, 109);
            this.btnGraphPC.Name = "btnGraphPC";
            this.btnGraphPC.Size = new System.Drawing.Size(148, 27);
            this.btnGraphPC.TabIndex = 4;
            this.btnGraphPC.Text = "Grafic Ap = f(PClow)";
            this.btnGraphPC.UseVisualStyleBackColor = true;
            this.btnGraphPC.Click += new System.EventHandler(this.btnGraphPC_Click);
            // 
            // btnGraphArch
            // 
            this.btnGraphArch.Location = new System.Drawing.Point(13, 143);
            this.btnGraphArch.Name = "btnGraphArch";
            this.btnGraphArch.Size = new System.Drawing.Size(75, 23);
            this.btnGraphArch.TabIndex = 5;
            this.btnGraphArch.Text = "Grafic Arhitectură";
            this.btnGraphArch.UseVisualStyleBackColor = true;
            this.btnGraphArch.Click += new System.EventHandler(this.btnGraphArch_Click);
            // 
            // numI
            // 
            this.numI.Location = new System.Drawing.Point(13, 173);
            this.numI.Name = "numI";
            this.numI.Size = new System.Drawing.Size(120, 22);
            this.numI.TabIndex = 6;
            // 
            // numK
            // 
            this.numK.Location = new System.Drawing.Point(13, 211);
            this.numK.Name = "numK";
            this.numK.Size = new System.Drawing.Size(120, 22);
            this.numK.TabIndex = 7;
            // 
            // rbDirect
            // 
            this.rbDirect.AutoSize = true;
            this.rbDirect.Checked = true;
            this.rbDirect.Location = new System.Drawing.Point(12, 251);
            this.rbDirect.Name = "rbDirect";
            this.rbDirect.Size = new System.Drawing.Size(118, 20);
            this.rbDirect.TabIndex = 8;
            this.rbDirect.TabStop = true;
            this.rbDirect.Text = "Mapare Directa";
            this.rbDirect.UseVisualStyleBackColor = true;
            // 
            // rbFull
            // 
            this.rbFull.AutoSize = true;
            this.rbFull.Location = new System.Drawing.Point(12, 286);
            this.rbFull.Name = "rbFull";
            this.rbFull.Size = new System.Drawing.Size(138, 20);
            this.rbFull.TabIndex = 9;
            this.rbFull.Text = "Mapare Asociativa";
            this.rbFull.UseVisualStyleBackColor = true;
            this.rbFull.CheckedChanged += new System.EventHandler(this.RadioButton_CheckedChanged);
            // 
            // txtLog
            // 
            this.txtLog.Location = new System.Drawing.Point(12, 326);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(914, 232);
            this.txtLog.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(149, 175);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(10, 16);
            this.label1.TabIndex = 11;
            this.label1.Text = "I";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(149, 213);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(15, 16);
            this.label2.TabIndex = 12;
            this.label2.Text = "K";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(149, 288);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 16);
            this.label3.TabIndex = 13;
            this.label3.Text = "LRU:";
            // 
            // numericLRU
            // 
            this.numericLRU.Enabled = false;
            this.numericLRU.Location = new System.Drawing.Point(192, 284);
            this.numericLRU.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericLRU.Name = "numericLRU";
            this.numericLRU.Size = new System.Drawing.Size(40, 22);
            this.numericLRU.TabIndex = 14;
            this.numericLRU.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(938, 570);
            this.Controls.Add(this.numericLRU);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.rbFull);
            this.Controls.Add(this.rbDirect);
            this.Controls.Add(this.numK);
            this.Controls.Add(this.numI);
            this.Controls.Add(this.btnGraphArch);
            this.Controls.Add(this.btnGraphPC);
            this.Controls.Add(this.btnGraphHR);
            this.Controls.Add(this.btnSimulate);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.chartResults);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.chartResults)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numI)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numK)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericLRU)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartResults;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnSimulate;
        private System.Windows.Forms.Button btnGraphHR;
        private System.Windows.Forms.Button btnGraphPC;
        private System.Windows.Forms.Button btnGraphArch;
        private System.Windows.Forms.NumericUpDown numI;
        private System.Windows.Forms.NumericUpDown numK;
        private System.Windows.Forms.RadioButton rbDirect;
        private System.Windows.Forms.RadioButton rbFull;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numericLRU;
    }
}

