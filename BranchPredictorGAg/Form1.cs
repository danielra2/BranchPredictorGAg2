using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace BranchPredictorGAg
{
    public partial class Form1 : Form
    {
        private List<BranchInstruction> _traceInstructions;

        public Form1()
        {
            InitializeComponent();
            ConfigChart();
        }

        private void ConfigChart()
        {
            chartResults.Series.Clear();
            chartResults.Titles.Clear();
            chartResults.Titles.Add("Statistici Predicție");
        }

        private void Log(string msg)
        {
            txtLog.AppendText(msg + "\r\n");
            txtLog.ScrollToCaret();
        }

        // 1. Încărcare Trace
        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Trace Files|*.TRA;*.txt|All|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _traceInstructions = new List<BranchInstruction>();
                    var lines = File.ReadAllLines(ofd.FileName);
                    foreach (var line in lines)
                    {
                        // Parsăm doar liniile valide
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            try
                            {
                                _traceInstructions.Add(new BranchInstruction(line));
                            }
                            catch { /* Ignoră liniile corupte */ }
                        }
                    }
                    Log($"Încărcat: {_traceInstructions.Count} instrucțiuni din {Path.GetFileName(ofd.FileName)}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare: " + ex.Message);
                }
            }
        }

        // 2. Simulare Simplă (Text)
        private void RadioButton_CheckedChanged(object sender, EventArgs e)
        {
            // Activăm câmpul de mărime LRU doar dacă e selectat Complet Asociativ
            numericLRU.Enabled = rbFull.Checked;
        }

        // 2. SIMULARE SIMPLĂ (Actualizat)
        private void btnSimulate_Click(object sender, EventArgs e)
        {
            if (_traceInstructions == null)
            {
                MessageBox.Show("Te rog încarcă un fișier trace mai întâi!");
                return;
            }

            int i = (int)numI.Value;
            int k = (int)numK.Value;

            // AICI PRELUĂM VALOAREA INTRODUSĂ DE UTILIZATOR
            int lruSize = (int)numericLRU.Value;

            ArchType type = rbDirect.Checked ? ArchType.DirectMapped : ArchType.FullyAssociative;

            Log($"--- Rulare: i={i}, k={k}, Tip={type} ---");
            if (type == ArchType.FullyAssociative)
            {
                Log($"Capacitate PHT (LRU): {lruSize} intrări");
            }

            // Pasăm lruSize către constructor
            GAgEngine engine = new GAgEngine(i, k, type, lruSize);
            var res = engine.Run(_traceInstructions);

            Log($"Total Salturi: {res.Total}");
            Log($"Predicții Corecte: {res.Correct} ({res.Accuracy:F2}%)");
            Log($"Predicții Incorecte: {res.Incorrect}");
            Log($"Interferențe (Target greșit): {res.Interference}");
            Log("---------------------------");
        }

        // 3. Grafic Ap = f(HR) (k variabil, i constant)
        private void btnGraphHR_Click(object sender, EventArgs e)
        {
            if (_traceInstructions == null) return;
            chartResults.Series.Clear();
            Series s = new Series("Acuratețe vs HR");
            s.ChartType = SeriesChartType.Line;
            s.MarkerStyle = MarkerStyle.Circle;
            s.BorderWidth = 3;

            int fixed_i = (int)numI.Value;
            ArchType type = rbDirect.Checked ? ArchType.DirectMapped : ArchType.FullyAssociative;

            Log($"Generare grafic: Variere HR (0-16), i={fixed_i} fix...");

            for (int k = 0; k <= 16; k++)
            {
                GAgEngine eng = new GAgEngine(fixed_i, k, type);
                var r = eng.Run(_traceInstructions);
                s.Points.AddXY(k, r.Accuracy);
            }

            chartResults.ChartAreas[0].AxisX.Title = "Dimensiune HR (k)";
            chartResults.ChartAreas[0].AxisY.Title = "Acuratețe (%)";
            chartResults.Series.Add(s);
        }

        // 4. Grafic Ap = f(i) (i variabil, k constant)
        private void btnGraphPC_Click(object sender, EventArgs e)
        {
            if (_traceInstructions == null) return;
            chartResults.Series.Clear();
            Series s = new Series("Acuratețe vs PClow");
            s.ChartType = SeriesChartType.Line;
            s.MarkerStyle = MarkerStyle.Square;
            s.BorderWidth = 3;

            int fixed_k = (int)numK.Value;
            ArchType type = rbDirect.Checked ? ArchType.DirectMapped : ArchType.FullyAssociative;

            Log($"Generare grafic: Variere PClow (0-12), k={fixed_k} fix...");

            for (int i = 0; i <= 12; i++)
            {
                GAgEngine eng = new GAgEngine(i, fixed_k, type);
                var r = eng.Run(_traceInstructions);
                s.Points.AddXY(i, r.Accuracy);
            }

            chartResults.ChartAreas[0].AxisX.Title = "Biți PC Low (i)";
            chartResults.ChartAreas[0].AxisY.Title = "Acuratețe (%)";
            chartResults.Series.Add(s);
        }

        // 5. Grafic Ap = f(Tip Arhitectură)
        private void btnGraphArch_Click(object sender, EventArgs e)
        {
            if (_traceInstructions == null) return;

            chartResults.Series.Clear();
            Series s = new Series("Comparație Arhitecturi");
            s.ChartType = SeriesChartType.Column;

            int i = (int)numI.Value;
            int k = (int)numK.Value;
            int lruSize = (int)numericLRU.Value; // Preluăm dimensiunea aleasă de utilizator

            // 1. Direct Mapped
            // La Direct Mapped, lruSize este ignorat de clasa GAgEngine, dar îl pasăm oricum
            GAgEngine dm = new GAgEngine(i, k, ArchType.DirectMapped);
            double accDM = dm.Run(_traceInstructions).Accuracy;
            s.Points.AddXY("Direct Mapped", accDM);

            // 2. Fully Associative (Cu mărimea definită de utilizator)
            GAgEngine fa = new GAgEngine(i, k, ArchType.FullyAssociative, lruSize);
            double accFA = fa.Run(_traceInstructions).Accuracy;

            // Eticheta va arăta mărimea aleasă
            s.Points.AddXY($"Fully Assoc (Size={lruSize})", accFA);

            chartResults.ChartAreas[0].AxisX.Title = "Tip Arhitectură";
            chartResults.ChartAreas[0].AxisY.Title = "Acuratețe (%)";
            chartResults.Series.Add(s);

            Log($"Grafic generat: DM vs FA (Size={lruSize})");
        }
    }
}