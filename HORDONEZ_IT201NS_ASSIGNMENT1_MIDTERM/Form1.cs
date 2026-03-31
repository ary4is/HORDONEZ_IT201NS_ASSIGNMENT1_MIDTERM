using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HORDONEZ_IT201NS_ASSIGNMENT1_MIDTERM
{
    public partial class GradeComputationForm : Form
    {
        public GradeComputationForm()
        {
            InitializeComponent();
        }

        private double ComputeAverage(TextBox[] scores, TextBox[] totals)
        {
            double sumPercentages = 0;

            for (int i = 0; i < scores.Length; i++)
            {
                bool isScoreValid = double.TryParse(scores[i].Text, out double score);
                bool isTotalValid = double.TryParse(totals[i].Text, out double total);

                if (!isScoreValid || !isTotalValid)
                {
                    MessageBox.Show($"Invalid input in {scores[i].Name} or its total. Please enter numbers only.");
                    return 0;
                }

                else
                {
                    if (score > total)
                    {
                        MessageBox.Show("Score cannot be greater than Total Score.");
                        return 0;
                    }

                    else if (score < 0 || total <= 0)
                    {
                        MessageBox.Show("Values must be positive; Total cannot be zero.");
                        return 0;
                    }

                    else
                    {
                        sumPercentages += (score / total) * 60 + 40;
                    }
                }
            }

            return sumPercentages / scores.Length;
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                // prelim section
                TextBox[] pcpScores = { txtPA1Score, txtPA2Score,
                    txtPS1Score, txtPS2Score, txtPR1Score, txtPR2Score };
                TextBox[] pcpTotals = { txtPA1Total, txtPA2Total,
                    txtPS1Total, txtPS2Total, txtPR1Total, txtPR2Total };
                double pcpAverage = ComputeAverage(pcpScores, pcpTotals);
                double pcpWeighted = pcpAverage * 0.10;
                txtPCPAve.Text = pcpWeighted.ToString("F2");

                TextBox[] plaScores = { txtPLA1Score, txtPLA2Score,
                    txtPLA3Score, txtPLA4Score };
                TextBox[] plaTotals = { txtPLA1Total, txtPLA2Total,
                    txtPLA3Total, txtPLA4Total };
                double plaAverage = ComputeAverage(plaScores, plaTotals);
                double plaWeighted = plaAverage * 0.10;
                txtPLAAve.Text = plaWeighted.ToString("F2");

                TextBox[] pqScores = { txtPQ1Score, txtPQ2Score, txtPQ3Score };
                TextBox[] pqTotals = { txtPQ1Total, txtPQ2Total, txtPQ3Total };
                double pqAverage = ComputeAverage(pqScores, pqTotals);
                double pqWeighted = pqAverage * 0.20;
                txtPQAve.Text = pqWeighted.ToString("F2");

                TextBox[] pleScores = { txtPLE1Score, txtPLE2Score };
                TextBox[] pleTotals = { txtPLE1Total, txtPLE2Total };
                double pleAverage = ComputeAverage(pleScores, pleTotals);
                double pleWeighted = pleAverage * 0.20;
                txtPLEAve.Text = pleWeighted.ToString("F2");

                TextBox[] pweScores = { txtPEScore };
                TextBox[] pweTotals = { txtPETotal };
                double pweAverage = ComputeAverage(pweScores, pweTotals);
                double pweWeighted = pweAverage * 0.40;
                txtPWEAve.Text = pweWeighted.ToString("F2");

                double prelimGrade = pcpWeighted + plaWeighted + pqWeighted + pleWeighted + pweWeighted;
                txtPGrade.Text = prelimGrade.ToString("F2");

                // midterm section
                TextBox[] mcpScores = { txtMA1Score, txtMA2Score,
                    txtMS1Score, txtMS2Score, txtMR1Score, txtMR2Score };
                TextBox[] mcpTotals = { txtMA1Total, txtMA2Total,
                    txtMS1Total, txtMS2Total, txtMR1Total, txtMR2Total };
                double mcpAverage = ComputeAverage(mcpScores, mcpTotals);
                double mcpWeighted = mcpAverage * 0.10;
                txtMCPAve.Text = mcpWeighted.ToString("F2");

                TextBox[] mlaScores = { txtMLA1Score, txtMLA2Score,
                    txtMLA3Score, txtMLA4Score };
                TextBox[] mlaTotals = { txtMLA1Total, txtMLA2Total,
                    txtMLA3Total, txtMLA4Total };
                double mlaAverage = ComputeAverage(mlaScores, mlaTotals);
                double mlaWeighted = mlaAverage * 0.10;
                txtMLAAve.Text = mlaWeighted.ToString("F2");

                TextBox[] mqScores = { txtMQ1Score, txtMQ2Score, txtMQ3Score };
                TextBox[] mqTotals = { txtMQ1Total, txtMQ2Total, txtMQ3Total };
                double mqAverage = ComputeAverage(mqScores, mqTotals);
                double mqWeighted = mqAverage * 0.20;
                txtMQAve.Text = mqWeighted.ToString("F2");

                TextBox[] mleScores = { txtMLE1Score, txtMLE2Score };
                TextBox[] mleTotals = { txtMLE1Total, txtMLE2Total };
                double mleAverage = ComputeAverage(mleScores, mleTotals);
                double mleWeighted = mleAverage * 0.20;
                txtMLEAve.Text = mleWeighted.ToString("F2");

                TextBox[] mweScores = { txtMEScore };
                TextBox[] mweTotals = { txtMETotal };
                double mweAverage = ComputeAverage(mweScores, mweTotals);
                double mweWeighted = mweAverage * 0.40;
                txtMWEAve.Text = mweWeighted.ToString("F2");

                double midtermGrade = mcpWeighted + mlaWeighted + mqWeighted + mleWeighted + mweWeighted;
                txtMGrade.Text = midtermGrade.ToString("F2");

                // finals section
                TextBox[] fcpScores = { txtFA1Score, txtFA2Score,
                    txtFS1Score, txtFS2Score, txtFR1Score, txtFR2Score };
                TextBox[] fcpTotals = { txtFA1Total, txtFA2Total,
                    txtFS1Total, txtFS2Total, txtFR1Total, txtFR2Total };
                double fcpAverage = ComputeAverage(fcpScores, fcpTotals);
                double fcpWeighted = fcpAverage * 0.05;
                txtFCPAve.Text = fcpWeighted.ToString("F2");

                TextBox[] flaScores = { txtFLA1Score, txtFLA2Score,
                    txtFLA3Score, txtFLA4Score };
                TextBox[] flaTotals = { txtFLA1Total, txtFLA2Total,
                    txtFLA3Total, txtFLA4Total };
                double flaAverage = ComputeAverage(flaScores, flaTotals);
                double flaWeighted = flaAverage * 0.10;
                txtFLAAve.Text = flaWeighted.ToString("F2");

                TextBox[] fqScores = { txtFQ1Score, txtFQ2Score, txtFQ3Score };
                TextBox[] fqTotals = { txtFQ1Total, txtFQ2Total, txtFQ3Total };
                double fqAverage = ComputeAverage(fqScores, fqTotals);
                double fqWeighted = fqAverage * 0.20;
                txtFQAve.Text = fqWeighted.ToString("F2");

                TextBox[] ffpScores = { txtFPScore, txtFMScore };
                TextBox[] ffpTotals = { txtFPTotal, txtFMTotal };
                double ffpAverage = ComputeAverage(ffpScores, ffpTotals);
                double ffpWeighted = ffpAverage * 0.25;
                txtFFPAve.Text = ffpWeighted.ToString("F2");

                TextBox[] fweScores = { txtFEScore };
                TextBox[] fweTotals = { txtFETotal };
                double fweAverage = ComputeAverage(fweScores, fweTotals);
                double fweWeighted = fweAverage * 0.40;
                txtFWEAve.Text = fweWeighted.ToString("F2");

                double finalGrade = fcpWeighted + flaWeighted + fqWeighted + ffpWeighted + fweWeighted;
                txtFGrade.Text = finalGrade.ToString("F2");

                // overall grade
                double overallGrade = (prelimGrade * 0.33) + (midtermGrade * 0.33) + (finalGrade * 0.34);
                txtOGrade.Text = overallGrade.ToString("F2");
            }

            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Action<Control.ControlCollection> clearAll = null;
            clearAll = (controls) =>
            {
                foreach (Control c in controls)
                {
                    if (c is TextBox)
                        c.Text = "";
                    else if (c.HasChildren)
                        clearAll(c.Controls);
                }
            };

            clearAll(this.Controls);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult iExit = MessageBox.Show("Confirm if you want to exit.", "Grade Computation System", MessageBoxButtons.YesNo);
            if (iExit == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
