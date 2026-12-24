using System;
using System.Globalization;
using System.Windows.Forms;

namespace Gaussian
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            step1.Controls.Add(lblStep1);
            step2.Controls.Add(lblStep2);
            step3.Controls.Add(lblStep3);
            step4.Controls.Add(lblStep4);
            step5.Controls.Add(lblStep5);
            btnSteps.Click += btnSteps_Click;
        }

        private void btnSteps_Click(object? sender, EventArgs e)
        {
            pnlSteps.Visible = true;
            pnlSteps.BringToFront();
        }

        // Keep these methods if they are already connected
        // to Load events in the Designer.
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
        }

        private void Form1_Load_2(object sender, EventArgs e)
        {

        }


        private void btnCreateMatrix_Click(object? sender, EventArgs e)
        {
            int rows = (int)numEquations.Value;
            int variables = (int)numVariables.Value;

            dgvMatrix.Columns.Clear();
            dgvMatrix.Rows.Clear();

            dgvMatrix.ColumnCount = variables + 1;
            dgvMatrix.RowCount = rows;

            for (int i = 0; i < variables; i++)
            {
                dgvMatrix.Columns[i].Name = $"x{i + 1}";
                dgvMatrix.Columns[i].HeaderText = $"x{i + 1}";
            }

            dgvMatrix.Columns[variables].Name = "Result";
            dgvMatrix.Columns[variables].HeaderText = "Result";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int rows = (int)numEquations.Value;
            int variables = (int)numVariables.Value;

            double[,] matrix = new double[rows, variables + 1];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j <= variables; j++)
                {
                    if (!double.TryParse(
                        dgvMatrix.Rows[i].Cells[j].Value?.ToString(),
                        out matrix[i, j]))
                    {
                        MessageBox.Show(
                            $"Please enter a valid number in row {i + 1}, column {j + 1}.");
                        return;
                    }
                }
            }

            ForwardElimination(matrix, rows, variables);

            DisplaySteps(rows, variables);
            try
            {
                string solutionType = GetSolutionType(matrix, rows, variables);

                lblSolutionType.Text = solutionType;

                dgvResults.Rows.Clear();

                if (solutionType == "No Solution")
                {
                    lblSolutionMessage.Text =
                        "The system has no solution.";

                }
                else if (solutionType == "Infinite Solutions")
                {
                    lblSolutionMessage.Text =
                        "The system has infinitely many solutions.";
                }
                else
                {
                    double[] solution = BackSubstitution(matrix, rows, variables);

                    DisplayResults(solution);

                    lblSolutionMessage.Text =
                        "The system has a unique solution.";

                    string result = "Final Solution:\n";

                    for (int i = 0; i < variables; i++)
                        result += $"X{i + 1} = {solution[i]:0.###}\n";

                    MessageBox.Show(result, "Final Results");
                }

                pnlMatrixInput.Visible = false;
                pnlSteps.Visible = false;
                pnlResults.Visible = true;
                pnlResults.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Result");
            }
            MessageBox.Show("Forward elimination completed.");

        }
        private void ForwardElimination(double[,] matrix, int rows, int variables)
        {
            int pivotRow = 0;
            stepDescriptions.Clear();
            stepMatrices.Clear();
            SaveStep("Initial Matrix", matrix, rows, variables);
            for (int col = 0; col < variables && pivotRow < rows; col++)
            {
                int bestRow = pivotRow;

                for (int r = pivotRow + 1; r < rows; r++)
                {
                    if (Math.Abs(matrix[r, col]) > Math.Abs(matrix[bestRow, col]))
                    {
                        bestRow = r;
                    }
                }

                if (Math.Abs(matrix[bestRow, col]) < 1e-10)
                    continue;
                // Swap rows only if needed
                if (bestRow != pivotRow)
                {
                    for (int j = 0; j <= variables; j++)
                    {
                        double temp = matrix[pivotRow, j];
                        matrix[pivotRow, j] = matrix[bestRow, j];
                        matrix[bestRow, j] = temp;
                    }

                    SaveStep("After Row Swap", matrix, rows, variables);
                }

                // Eliminate entries below pivot
                bool eliminationDone = false;

                for (int r = pivotRow + 1; r < rows; r++)
                {
                    if (Math.Abs(matrix[r, col]) < 1e-10)
                        continue;

                    double factor = matrix[r, col] / matrix[pivotRow, col];

                    for (int j = col; j <= variables; j++)
                    {
                        matrix[r, j] -= factor * matrix[pivotRow, j];
                    }

                    eliminationDone = true;
                }

                if (eliminationDone)
                {
                    SaveStep($"After Elimination in Column {col + 1}", matrix, rows, variables);
                }

                pivotRow++;
            }

        }
        private string GetSolutionType(double[,] matrix, int rows, int variables)
        {
            int rank = 0;
            bool noSolution = false;

            for (int i = 0; i < rows; i++)
            {
                bool hasCoefficient = false;

                for (int j = 0; j < variables; j++)
                {
                    if (Math.Abs(matrix[i, j]) > 1e-10)
                    {
                        hasCoefficient = true;
                        break;
                    }
                }

                if (!hasCoefficient &&
                    Math.Abs(matrix[i, variables]) > 1e-10)
                {
                    noSolution = true;
                }

                if (hasCoefficient)
                {
                    rank++;
                }
            }

            if (noSolution)
                return "No Solution";

            if (rank < variables)
                return "Infinite Solutions";

            return "Unique Solution";

        }
        private double[] BackSubstitution(double[,] matrix, int rows, int variables)
        {
            if (rows != variables)
                throw new Exception("This version requires a square matrix.");

            double[] solution = new double[variables];

            for (int i = variables - 1; i >= 0; i--)
            {
                if (Math.Abs(matrix[i, i]) < 1e-10)
                    throw new Exception("Cannot find a unique solution.");

                double sum = matrix[i, variables];

                for (int j = i + 1; j < variables; j++)
                {
                    sum -= matrix[i, j] * solution[j];
                }

                solution[i] = sum / matrix[i, i];
            }

            return solution;
        }
        private void DisplayResults(double[] solution)
        {
            dgvResults.Columns.Clear();
            dgvResults.Rows.Clear();

            dgvResults.ColumnCount = 2;

            dgvResults.Columns[0].HeaderText = "Variable";
            dgvResults.Columns[1].HeaderText = "Value";

            foreach (DataGridViewColumn column in dgvResults.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            for (int i = 0; i < solution.Length; i++)
            {
                dgvResults.Rows.Add(
                    $"X{i + 1}",
                    Math.Round(solution[i], 3)
                );
            }
            dgvResults.Height =
    dgvResults.ColumnHeadersHeight +
    (dgvResults.RowTemplate.Height * solution.Length) + 2;

            pnlMatrixInput.Visible = false;
            pnlSteps.Visible = false;
            pnlResults.Visible = true;

            pnlResults.BringToFront();
        }
        private void SaveStep(string description, double[,] matrix, int rows, int variables)
        {
            stepDescriptions.Add(description);

            double[,] copy = new double[rows, variables + 1];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j <= variables; j++)
                {
                    copy[i, j] = matrix[i, j];
                }
            }

            stepMatrices.Add(copy);
        }
        private void DisplaySteps(int rows, int variables)
        {
            DataGridView[] grids =
            {
        dataGridView1, dataGridView2, dataGridView3,
        dataGridView4, dataGridView5
    };

            Label[] labels =
            {
        lblStep1, lblStep2, lblStep3,
        lblStep4, lblStep5
    };

            for (int k = 0; k < 5; k++)
            {
                grids[k].Columns.Clear();
                grids[k].Rows.Clear();

                if (k >= stepMatrices.Count)
                {
                    labels[k].Text = "";
                    grids[k].Visible = false;
                    labels[k].Visible = false;
                    continue;
                }
                grids[k].Visible = true;
                labels[k].Visible = true;

                labels[k].Text = stepDescriptions[k];

                grids[k].ColumnCount = variables + 1;
                grids[k].RowCount = rows;

                for (int j = 0; j < variables; j++)
                {
                    grids[k].Columns[j].HeaderText = $"x{j + 1}";
                }

                grids[k].Columns[variables].HeaderText = "Result";

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j <= variables; j++)
                    {
                        grids[k].Rows[i].Cells[j].Value =
                            Math.Round(stepMatrices[k][i, j], 3);
                    }
                }
            }
        }
        private List<string> stepDescriptions = new List<string>();
        private List<double[,]> stepMatrices = new List<double[,]>();
        private void lblStep1_Click(object sender, EventArgs e)
        {

        }
        private void step5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblStep5_Click(object sender, EventArgs e)
        {

        }

        private void lblStep3_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void step4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowSteps_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView5_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pnlSteps_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnInput_Click(object sender, EventArgs e)
        {
            pnlMatrixInput.Visible = true;
            pnlSteps.Visible = false;
            pnlMatrix.Visible = true;
            pnlResults.Visible = false;

            pnlMatrixInput.BringToFront();
        }

        private void lblStepsTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnResults_Click(object sender, EventArgs e)
        {
            pnlMatrixInput.Visible = true;
            pnlSteps.Visible = false;
            pnlResults.Visible = true;

            pnlResults.BringToFront();
        }
    }

}