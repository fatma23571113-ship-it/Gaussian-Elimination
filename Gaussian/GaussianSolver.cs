using System;
using System.Collections.Generic;
namespace Gaussian
{
    public class Step
    {
        public string Description { get; set; }
        public double[,] Matrix { get; set; }

        public Step(string description, double[,] matrix)
        {
            Description = description;
            Matrix = (double[,])matrix.Clone();
        }
    }

    public class GaussianSolver
    {
        private const double EPS = 0.0000001;

        public List<Step> Steps { get; private set; }
            = new List<Step>();

        // Swap two rows
        private void SwapRows(double[,] matrix, int row1, int row2)
        {
            int cols = matrix.GetLength(1);

            for (int j = 0; j < cols; j++)
            {
                double temp = matrix[row1, j];
                matrix[row1, j] = matrix[row2, j];
                matrix[row2, j] = temp;
            }
        }

        // Add a multiple of one row to another
        private void AddRows(
            double[,] matrix,
            int targetRow,
            int sourceRow,
            double factor)
        {
            int cols = matrix.GetLength(1);

            for (int j = 0; j < cols; j++)
            {
                matrix[targetRow, j] +=
                    matrix[sourceRow, j] * factor;
            }
        }

        // Multiply a row by a constant
        private void MultiplyRow(
            double[,] matrix,
            int row,
            double factor)
        {
            int cols = matrix.GetLength(1);

            for (int j = 0; j < cols; j++)
            {
                matrix[row, j] *= factor;
            }
        }

        // Save a copy of the current matrix
        private void SaveStep(
            string description,
            double[,] matrix)
        {
            Steps.Add(new Step(description, matrix));
        }

        // REF Algorithm
        public void SolveREF(double[,] matrix)
        {
            Steps.Clear();

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            SaveStep("Initial Matrix", matrix);

            int pivotRow = 0;

            for (int col = 0;
                 col < cols - 1 && pivotRow < rows;
                 col++)
            {
                int selected = pivotRow;

                // Find the largest pivot
                for (int i = pivotRow + 1; i < rows; i++)
                {
                    if (Math.Abs(matrix[i, col]) >
                        Math.Abs(matrix[selected, col]))
                    {
                        selected = i;
                    }
                }

                // Skip zero columns
                if (Math.Abs(matrix[selected, col]) < EPS)
                    continue;

                // Swap rows
                if (selected != pivotRow)
                {
                    SwapRows(matrix, selected, pivotRow);

                    SaveStep(
                        "Swap R" + (selected + 1) +
                        " with R" + (pivotRow + 1),
                        matrix);
                }

                // Eliminate elements below pivot
                for (int i = pivotRow + 1; i < rows; i++)
                {
                    if (Math.Abs(matrix[i, col]) < EPS)
                        continue;

                    double factor =
                        -matrix[i, col] / matrix[pivotRow, col];

                    AddRows(matrix, i, pivotRow, factor);

                    SaveStep(
                        "R" + (i + 1) +
                        " = R" + (i + 1) +
                        " + (" + factor.ToString("F3") +
                        ") R" + (pivotRow + 1),
                        matrix);
                }

                pivotRow++;
            }

            SaveStep("Final REF Matrix", matrix);
        }

        // RREF Algorithm
        public void SolveRREF(double[,] matrix)
        {
            Steps.Clear();

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            SaveStep("Initial Matrix", matrix);

            int pivotRow = 0;

            for (int col = 0;
                 col < cols - 1 && pivotRow < rows;
                 col++)
            {
                int selected = pivotRow;

                // Find the largest pivot
                for (int i = pivotRow + 1; i < rows; i++)
                {
                    if (Math.Abs(matrix[i, col]) >
                        Math.Abs(matrix[selected, col]))
                    {
                        selected = i;
                    }
                }

                if (Math.Abs(matrix[selected, col]) < EPS)
                    continue;

                // Swap rows
                if (selected != pivotRow)
                {
                    SwapRows(matrix, selected, pivotRow);

                    SaveStep(
                        "Swap R" + (selected + 1) +
                        " with R" + (pivotRow + 1),
                        matrix);
                }

                // Make pivot equal to 1
                double pivot = matrix[pivotRow, col];

                if (Math.Abs(pivot - 1) > EPS)
                {
                    MultiplyRow(
                        matrix,
                        pivotRow,
                        1.0 / pivot);

                    SaveStep(
                        "Make pivot equal to 1 in R" +
                        (pivotRow + 1),
                        matrix);
                }

                // Eliminate elements above and below pivot
                for (int i = 0; i < rows; i++)
                {
                    if (i == pivotRow)
                        continue;

                    if (Math.Abs(matrix[i, col]) < EPS)
                        continue;

                    double factor = -matrix[i, col];

                    AddRows(matrix, i, pivotRow, factor);

                    SaveStep(
                        "Eliminate element in R" +
                        (i + 1) +
                        ", column " + (col + 1),
                        matrix);
                }

                pivotRow++;
            }

            SaveStep("Final RREF Matrix", matrix);
        }

        // Analyze the system after solving
        public string AnalyzeSystem(
            double[,] matrix,
            int variablesCount)
        {
            int rows = matrix.GetLength(0);

            List<int> pivotRows = new List<int>();
            List<int> pivotColumns = new List<int>();

            // Find pivot positions
            for (int i = 0; i < rows; i++)
            {
                int pivotCol = -1;

                for (int j = 0; j < variablesCount; j++)
                {
                    if (Math.Abs(matrix[i, j]) > EPS)
                    {
                        pivotCol = j;
                        break;
                    }
                }

                if (pivotCol != -1)
                {
                    pivotRows.Add(i);
                    pivotColumns.Add(pivotCol);
                }
            }

            // Check for no solution
            for (int i = 0; i < rows; i++)
            {
                bool allZero = true;

                for (int j = 0; j < variablesCount; j++)
                {
                    if (Math.Abs(matrix[i, j]) > EPS)
                    {
                        allZero = false;
                        break;
                    }
                }

                if (allZero &&
                    Math.Abs(matrix[i, variablesCount]) > EPS)
                {
                    return "NO SOLUTION\n" +
                           "The system is inconsistent.";
                }
            }

            int rank = pivotRows.Count;

            // Check for infinite solutions
            if (rank < variablesCount)
            {
                string result = "INFINITE SOLUTIONS\n";
                result += "Free variables:\n";

                bool[] isPivot = new bool[variablesCount];

                for (int i = 0; i < pivotColumns.Count; i++)
                {
                    isPivot[pivotColumns[i]] = true;
                }

                for (int j = 0; j < variablesCount; j++)
                {
                    if (!isPivot[j])
                    {
                        result += "x" + (j + 1) +
                                  " is a free variable.\n";
                    }
                }

                result += "Number of free variables = " +
                          (variablesCount - rank);

                return result;
            }

            // Unique solution
            double[] solution = new double[variablesCount];

            for (int i = rank - 1; i >= 0; i--)
            {
                int row = pivotRows[i];
                int pivotCol = pivotColumns[i];

                double sum = matrix[row, variablesCount];

                for (int j = pivotCol + 1;
                     j < variablesCount;
                     j++)
                {
                    sum -= matrix[row, j] * solution[j];
                }

                solution[pivotCol] =
                    sum / matrix[row, pivotCol];
            }

            string answer = "UNIQUE SOLUTION\n";

            for (int i = 0; i < variablesCount; i++)
            {
                answer += "x" + (i + 1) + " = " +
                          solution[i].ToString("F3") + "\n";
            }

            return answer;
        }
    }
}