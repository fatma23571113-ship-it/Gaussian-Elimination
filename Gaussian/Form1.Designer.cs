namespace Gaussian
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            description = new Label();
            pnlSidebar = new Panel();
            logo = new Label();
            subtitle = new Label();
            btnHome = new Button();
            btnInput = new Button();
            btnSteps = new Button();
            btnResults = new Button();
            btnSettings = new Button();
            flowSteps = new FlowLayoutPanel();
            step1 = new Panel();
            dataGridView1 = new DataGridView();
            lblStep1 = new Label();
            step2 = new Panel();
            dataGridView2 = new DataGridView();
            lblStep2 = new Label();
            step3 = new Panel();
            dataGridView3 = new DataGridView();
            lblStep3 = new Label();
            step4 = new Panel();
            dataGridView4 = new DataGridView();
            lblStep4 = new Label();
            step5 = new Panel();
            dataGridView5 = new DataGridView();
            lblStep5 = new Label();
            pnlMatrixInput = new Panel();
            inputTitle = new Label();
            equationsLabel = new Label();
            numEquations = new NumericUpDown();
            variablesLabel = new Label();
            numVariables = new NumericUpDown();
            btnCreateMatrix = new Button();
            lblStepsTitle = new Label();
            lblStepsDescription = new Label();
            matrixTitle = new Label();
            dgvMatrix = new DataGridView();
            heading = new Label();
            pnlMatrix = new Panel();
            pnlSteps = new Panel();
            button1 = new Button();
            label1 = new Label();
            pnlResults = new Panel();
            lblSolutionMessage = new Label();
            lblSolutionType = new Label();
            dgvResults = new DataGridView();
            lblResultsTitle = new Label();
            pnlSidebar.SuspendLayout();
            flowSteps.SuspendLayout();
            step1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            step2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            step3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            step4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView4).BeginInit();
            step5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView5).BeginInit();
            pnlMatrixInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numEquations).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numVariables).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMatrix).BeginInit();
            pnlMatrix.SuspendLayout();
            pnlSteps.SuspendLayout();
            pnlResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            SuspendLayout();
            // 
            // description
            // 
            description.ForeColor = Color.FromArgb(168, 190, 255);
            description.Location = new Point(270, 88);
            description.Name = "description";
            description.Size = new Size(600, 28);
            description.TabIndex = 17;
            description.Text = "Solve linear systems step by step (REF & RREF)";
            // 
            // pnlSidebar
            // 
            pnlSidebar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlSidebar.BackColor = Color.FromArgb(9, 23, 53);
            pnlSidebar.Controls.Add(logo);
            pnlSidebar.Controls.Add(subtitle);
            pnlSidebar.Controls.Add(btnHome);
            pnlSidebar.Controls.Add(btnInput);
            pnlSidebar.Controls.Add(btnSteps);
            pnlSidebar.Controls.Add(btnResults);
            pnlSidebar.Controls.Add(btnSettings);
            pnlSidebar.Location = new Point(12, 1);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(225, 916);
            pnlSidebar.TabIndex = 18;
            // 
            // logo
            // 
            logo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            logo.ForeColor = Color.FromArgb(244, 247, 255);
            logo.Location = new Point(18, 40);
            logo.Name = "logo";
            logo.Size = new Size(195, 35);
            logo.TabIndex = 0;
            logo.Text = "Gaussian Solver";
            // 
            // subtitle
            // 
            subtitle.ForeColor = Color.FromArgb(168, 190, 255);
            subtitle.Location = new Point(18, 87);
            subtitle.Name = "subtitle";
            subtitle.Size = new Size(180, 25);
            subtitle.TabIndex = 1;
            subtitle.Text = "LINEAR ALGEBRA";
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.FromArgb(73, 59, 255);
            btnHome.Cursor = Cursors.Hand;
            btnHome.FlatAppearance.BorderSize = 0;
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.ForeColor = Color.FromArgb(244, 247, 255);
            btnHome.Location = new Point(18, 144);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(195, 44);
            btnHome.TabIndex = 2;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = false;
            // 
            // btnInput
            // 
            btnInput.Cursor = Cursors.Hand;
            btnInput.FlatAppearance.BorderSize = 0;
            btnInput.FlatStyle = FlatStyle.Flat;
            btnInput.ForeColor = Color.FromArgb(244, 247, 255);
            btnInput.Location = new Point(5, 210);
            btnInput.Name = "btnInput";
            btnInput.Size = new Size(195, 44);
            btnInput.TabIndex = 3;
            btnInput.Text = "Input";
            btnInput.Click += btnInput_Click;
            // 
            // btnSteps
            // 
            btnSteps.Cursor = Cursors.Hand;
            btnSteps.FlatAppearance.BorderSize = 0;
            btnSteps.FlatStyle = FlatStyle.Flat;
            btnSteps.ForeColor = Color.FromArgb(244, 247, 255);
            btnSteps.Location = new Point(5, 279);
            btnSteps.Name = "btnSteps";
            btnSteps.Size = new Size(195, 44);
            btnSteps.TabIndex = 4;
            btnSteps.Text = "Steps";
            // 
            // btnResults
            // 
            btnResults.Cursor = Cursors.Hand;
            btnResults.FlatAppearance.BorderSize = 0;
            btnResults.FlatStyle = FlatStyle.Flat;
            btnResults.ForeColor = Color.FromArgb(244, 247, 255);
            btnResults.Location = new Point(5, 335);
            btnResults.Name = "btnResults";
            btnResults.Size = new Size(195, 44);
            btnResults.TabIndex = 5;
            btnResults.Text = "Results";
            btnResults.Click += btnResults_Click;
            // 
            // btnSettings
            // 
            btnSettings.Cursor = Cursors.Hand;
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.ForeColor = Color.FromArgb(244, 247, 255);
            btnSettings.Location = new Point(5, 385);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(195, 44);
            btnSettings.TabIndex = 6;
            btnSettings.Text = "Settings";
            // 
            // flowSteps
            // 
            flowSteps.AutoScroll = true;
            flowSteps.BackColor = Color.FromArgb(9, 23, 53);
            flowSteps.Controls.Add(step1);
            flowSteps.Controls.Add(step2);
            flowSteps.Controls.Add(step3);
            flowSteps.Controls.Add(step4);
            flowSteps.Controls.Add(step5);
            flowSteps.FlowDirection = FlowDirection.TopDown;
            flowSteps.Location = new Point(10, 90);
            flowSteps.Name = "flowSteps";
            flowSteps.Size = new Size(575, 797);
            flowSteps.TabIndex = 2;
            flowSteps.WrapContents = false;
            flowSteps.Paint += flowSteps_Paint;
            // 
            // step1
            // 
            step1.Controls.Add(dataGridView1);
            step1.Controls.Add(lblStep1);
            step1.Location = new Point(3, 3);
            step1.Name = "step1";
            step1.Size = new Size(552, 188);
            step1.TabIndex = 10;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.BackgroundColor = SystemColors.ControlLightLight;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(13, 36);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(536, 138);
            dataGridView1.TabIndex = 7;
            // 
            // lblStep1
            // 
            lblStep1.AutoSize = true;
            lblStep1.ForeColor = SystemColors.ControlLight;
            lblStep1.Location = new Point(3, 10);
            lblStep1.Name = "lblStep1";
            lblStep1.Size = new Size(45, 20);
            lblStep1.TabIndex = 5;
            lblStep1.Text = "step1";
            lblStep1.Click += lblStep1_Click;
            // 
            // step2
            // 
            step2.Controls.Add(dataGridView2);
            step2.Controls.Add(lblStep2);
            step2.Location = new Point(3, 197);
            step2.Name = "step2";
            step2.Size = new Size(552, 188);
            step2.TabIndex = 11;
            // 
            // dataGridView2
            // 
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.BackgroundColor = SystemColors.ControlLightLight;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(13, 33);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.ReadOnly = true;
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(536, 137);
            dataGridView2.TabIndex = 7;
            dataGridView2.CellContentClick += dataGridView2_CellContentClick;
            // 
            // lblStep2
            // 
            lblStep2.AutoSize = true;
            lblStep2.ForeColor = SystemColors.ControlLight;
            lblStep2.Location = new Point(10, 10);
            lblStep2.Name = "lblStep2";
            lblStep2.Size = new Size(45, 20);
            lblStep2.TabIndex = 5;
            lblStep2.Text = "step2";
            // 
            // step3
            // 
            step3.Controls.Add(dataGridView3);
            step3.Controls.Add(lblStep3);
            step3.Location = new Point(3, 391);
            step3.Name = "step3";
            step3.Size = new Size(552, 199);
            step3.TabIndex = 12;
            // 
            // dataGridView3
            // 
            dataGridView3.AllowUserToAddRows = false;
            dataGridView3.AllowUserToDeleteRows = false;
            dataGridView3.BackgroundColor = SystemColors.ControlLightLight;
            dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView3.Location = new Point(13, 36);
            dataGridView3.Name = "dataGridView3";
            dataGridView3.ReadOnly = true;
            dataGridView3.RowHeadersWidth = 51;
            dataGridView3.Size = new Size(536, 137);
            dataGridView3.TabIndex = 8;
            // 
            // lblStep3
            // 
            lblStep3.AutoSize = true;
            lblStep3.ForeColor = SystemColors.WindowFrame;
            lblStep3.Location = new Point(13, 7);
            lblStep3.Name = "lblStep3";
            lblStep3.Size = new Size(45, 20);
            lblStep3.TabIndex = 7;
            lblStep3.Text = "step3";
            lblStep3.Click += lblStep3_Click;
            // 
            // step4
            // 
            step4.Controls.Add(dataGridView4);
            step4.Controls.Add(lblStep4);
            step4.Location = new Point(3, 596);
            step4.Name = "step4";
            step4.Size = new Size(552, 186);
            step4.TabIndex = 13;
            step4.Paint += step4_Paint;
            // 
            // dataGridView4
            // 
            dataGridView4.AllowUserToAddRows = false;
            dataGridView4.AllowUserToDeleteRows = false;
            dataGridView4.BackgroundColor = SystemColors.ControlLightLight;
            dataGridView4.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView4.Location = new Point(13, 41);
            dataGridView4.Name = "dataGridView4";
            dataGridView4.ReadOnly = true;
            dataGridView4.RowHeadersWidth = 51;
            dataGridView4.Size = new Size(536, 142);
            dataGridView4.TabIndex = 9;
            // 
            // lblStep4
            // 
            lblStep4.AutoSize = true;
            lblStep4.ForeColor = SystemColors.WindowFrame;
            lblStep4.Location = new Point(13, 13);
            lblStep4.Name = "lblStep4";
            lblStep4.Size = new Size(45, 20);
            lblStep4.TabIndex = 8;
            lblStep4.Text = "step4";
            // 
            // step5
            // 
            step5.Controls.Add(dataGridView5);
            step5.Controls.Add(lblStep5);
            step5.Location = new Point(3, 788);
            step5.Name = "step5";
            step5.Size = new Size(552, 203);
            step5.TabIndex = 14;
            step5.Paint += step5_Paint;
            // 
            // dataGridView5
            // 
            dataGridView5.AllowUserToAddRows = false;
            dataGridView5.AllowUserToDeleteRows = false;
            dataGridView5.BackgroundColor = SystemColors.ControlLightLight;
            dataGridView5.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView5.Location = new Point(13, 39);
            dataGridView5.Name = "dataGridView5";
            dataGridView5.ReadOnly = true;
            dataGridView5.RowHeadersWidth = 51;
            dataGridView5.Size = new Size(536, 152);
            dataGridView5.TabIndex = 10;
            dataGridView5.CellContentClick += dataGridView5_CellContentClick;
            // 
            // lblStep5
            // 
            lblStep5.AutoSize = true;
            lblStep5.ForeColor = SystemColors.WindowFrame;
            lblStep5.Location = new Point(13, 16);
            lblStep5.Name = "lblStep5";
            lblStep5.Size = new Size(45, 20);
            lblStep5.TabIndex = 9;
            lblStep5.Text = "step5";
            lblStep5.Click += lblStep5_Click;
            // 
            // pnlMatrixInput
            // 
            pnlMatrixInput.BackColor = Color.FromArgb(9, 23, 53);
            pnlMatrixInput.BorderStyle = BorderStyle.FixedSingle;
            pnlMatrixInput.Controls.Add(inputTitle);
            pnlMatrixInput.Controls.Add(equationsLabel);
            pnlMatrixInput.Controls.Add(numEquations);
            pnlMatrixInput.Controls.Add(variablesLabel);
            pnlMatrixInput.Controls.Add(numVariables);
            pnlMatrixInput.Controls.Add(btnCreateMatrix);
            pnlMatrixInput.Location = new Point(270, 158);
            pnlMatrixInput.Name = "pnlMatrixInput";
            pnlMatrixInput.Size = new Size(650, 205);
            pnlMatrixInput.TabIndex = 19;
            // 
            // inputTitle
            // 
            inputTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            inputTitle.ForeColor = Color.FromArgb(244, 247, 255);
            inputTitle.Location = new Point(20, 15);
            inputTitle.Name = "inputTitle";
            inputTitle.Size = new Size(250, 32);
            inputTitle.TabIndex = 0;
            inputTitle.Text = "Matrix Input";
            // 
            // equationsLabel
            // 
            equationsLabel.ForeColor = Color.FromArgb(168, 190, 255);
            equationsLabel.Location = new Point(20, 65);
            equationsLabel.Name = "equationsLabel";
            equationsLabel.Size = new Size(250, 25);
            equationsLabel.TabIndex = 1;
            equationsLabel.Text = "Number of equations (n)";
            // 
            // numEquations
            // 
            numEquations.BackColor = Color.FromArgb(5, 11, 37);
            numEquations.ForeColor = Color.FromArgb(244, 247, 255);
            numEquations.Location = new Point(20, 95);
            numEquations.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numEquations.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numEquations.Name = "numEquations";
            numEquations.Size = new Size(180, 27);
            numEquations.TabIndex = 2;
            numEquations.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // variablesLabel
            // 
            variablesLabel.ForeColor = Color.FromArgb(168, 190, 255);
            variablesLabel.Location = new Point(225, 65);
            variablesLabel.Name = "variablesLabel";
            variablesLabel.Size = new Size(250, 25);
            variablesLabel.TabIndex = 3;
            variablesLabel.Text = "Number of variables (m)";
            // 
            // numVariables
            // 
            numVariables.BackColor = Color.FromArgb(5, 11, 37);
            numVariables.ForeColor = Color.FromArgb(244, 247, 255);
            numVariables.Location = new Point(225, 95);
            numVariables.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numVariables.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numVariables.Name = "numVariables";
            numVariables.Size = new Size(180, 27);
            numVariables.TabIndex = 4;
            numVariables.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // btnCreateMatrix
            // 
            btnCreateMatrix.BackColor = Color.FromArgb(73, 59, 255);
            btnCreateMatrix.Cursor = Cursors.Hand;
            btnCreateMatrix.FlatAppearance.BorderSize = 0;
            btnCreateMatrix.FlatStyle = FlatStyle.Flat;
            btnCreateMatrix.ForeColor = Color.White;
            btnCreateMatrix.Location = new Point(20, 150);
            btnCreateMatrix.Name = "btnCreateMatrix";
            btnCreateMatrix.Size = new Size(180, 38);
            btnCreateMatrix.TabIndex = 5;
            btnCreateMatrix.Text = "Create Matrix";
            btnCreateMatrix.UseVisualStyleBackColor = false;
            btnCreateMatrix.Click += btnCreateMatrix_Click;
            // 
            // lblStepsTitle
            // 
            lblStepsTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblStepsTitle.ForeColor = Color.FromArgb(244, 247, 255);
            lblStepsTitle.Location = new Point(15, 15);
            lblStepsTitle.Name = "lblStepsTitle";
            lblStepsTitle.Size = new Size(215, 35);
            lblStepsTitle.TabIndex = 0;
            lblStepsTitle.Text = "Solution Steps";
            // 
            // lblStepsDescription
            // 
            lblStepsDescription.Font = new Font("Segoe UI", 8F);
            lblStepsDescription.ForeColor = Color.FromArgb(168, 190, 255);
            lblStepsDescription.Location = new Point(15, 48);
            lblStepsDescription.Name = "lblStepsDescription";
            lblStepsDescription.Size = new Size(215, 25);
            lblStepsDescription.TabIndex = 1;
            lblStepsDescription.Text = "Gaussian Elimination Process";
            // 
            // matrixTitle
            // 
            matrixTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            matrixTitle.ForeColor = Color.FromArgb(244, 247, 255);
            matrixTitle.Location = new Point(20, 15);
            matrixTitle.Name = "matrixTitle";
            matrixTitle.Size = new Size(300, 32);
            matrixTitle.TabIndex = 0;
            matrixTitle.Text = "Augmented Matrix";
            // 
            // dgvMatrix
            // 
            dgvMatrix.AllowUserToAddRows = false;
            dgvMatrix.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMatrix.BackgroundColor = Color.FromArgb(5, 11, 37);
            dgvMatrix.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(16, 36, 75);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(244, 247, 255);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(16, 36, 75);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvMatrix.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvMatrix.ColumnHeadersHeight = 35;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(5, 11, 37);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(244, 247, 255);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(73, 59, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvMatrix.DefaultCellStyle = dataGridViewCellStyle2;
            dgvMatrix.EnableHeadersVisualStyles = false;
            dgvMatrix.GridColor = Color.FromArgb(24, 59, 120);
            dgvMatrix.Location = new Point(20, 60);
            dgvMatrix.Name = "dgvMatrix";
            dgvMatrix.RowHeadersVisible = false;
            dgvMatrix.RowHeadersWidth = 51;
            dgvMatrix.Size = new Size(605, 190);
            dgvMatrix.TabIndex = 1;
            // 
            // heading
            // 
            heading.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            heading.ForeColor = Color.FromArgb(244, 247, 255);
            heading.Location = new Point(260, 34);
            heading.Name = "heading";
            heading.Size = new Size(650, 42);
            heading.TabIndex = 16;
            heading.Text = "Gaussian Elimination Solver";
            // 
            // pnlMatrix
            // 
            pnlMatrix.BackColor = Color.FromArgb(9, 23, 53);
            pnlMatrix.BorderStyle = BorderStyle.FixedSingle;
            pnlMatrix.Controls.Add(matrixTitle);
            pnlMatrix.Controls.Add(dgvMatrix);
            pnlMatrix.Location = new Point(270, 416);
            pnlMatrix.Name = "pnlMatrix";
            pnlMatrix.Size = new Size(650, 300);
            pnlMatrix.TabIndex = 20;
            // 
            // pnlSteps
            // 
            pnlSteps.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            pnlSteps.BackColor = Color.FromArgb(9, 23, 53);
            pnlSteps.BorderStyle = BorderStyle.FixedSingle;
            pnlSteps.Controls.Add(lblStepsTitle);
            pnlSteps.Controls.Add(lblStepsDescription);
            pnlSteps.Controls.Add(flowSteps);
            pnlSteps.Location = new Point(990, 12);
            pnlSteps.Name = "pnlSteps";
            pnlSteps.Size = new Size(566, 921);
            pnlSteps.TabIndex = 21;
            pnlSteps.Paint += pnlSteps_Paint;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(73, 59, 255);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(270, 762);
            button1.Name = "button1";
            button1.Size = new Size(150, 45);
            button1.TabIndex = 22;
            button1.Text = "Solve";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.ForeColor = Color.FromArgb(168, 190, 255);
            label1.Location = new Point(440, 774);
            label1.Name = "label1";
            label1.Size = new Size(470, 35);
            label1.TabIndex = 23;
            label1.Text = "Current operation: Waiting for input";
            label1.Click += label1_Click;
            // 
            // pnlResults
            // 
            pnlResults.Controls.Add(lblSolutionMessage);
            pnlResults.Controls.Add(lblSolutionType);
            pnlResults.Controls.Add(dgvResults);
            pnlResults.Controls.Add(lblResultsTitle);
            pnlResults.Location = new Point(989, 8);
            pnlResults.Name = "pnlResults";
            pnlResults.Size = new Size(567, 921);
            pnlResults.TabIndex = 25;
            pnlResults.Visible = false;
            // 
            // lblSolutionMessage
            // 
            lblSolutionMessage.AutoSize = true;
            lblSolutionMessage.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSolutionMessage.ForeColor = SystemColors.ControlLight;
            lblSolutionMessage.Location = new Point(39, 486);
            lblSolutionMessage.Name = "lblSolutionMessage";
            lblSolutionMessage.Size = new Size(0, 25);
            lblSolutionMessage.TabIndex = 3;
            // 
            // lblSolutionType
            // 
            lblSolutionType.AutoSize = true;
            lblSolutionType.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSolutionType.ForeColor = Color.SteelBlue;
            lblSolutionType.Location = new Point(39, 452);
            lblSolutionType.Name = "lblSolutionType";
            lblSolutionType.Size = new Size(0, 31);
            lblSolutionType.TabIndex = 2;
            // 
            // dgvResults
            // 
            dgvResults.AllowUserToAddRows = false;
            dgvResults.AllowUserToDeleteRows = false;
            dgvResults.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResults.BackgroundColor = SystemColors.ControlLightLight;
            dgvResults.BorderStyle = BorderStyle.None;
            dgvResults.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.SteelBlue;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.Window;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvResults.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvResults.DefaultCellStyle = dataGridViewCellStyle4;
            dgvResults.Location = new Point(39, 108);
            dgvResults.MultiSelect = false;
            dgvResults.Name = "dgvResults";
            dgvResults.ReadOnly = true;
            dgvResults.RowHeadersVisible = false;
            dgvResults.RowHeadersWidth = 51;
            dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResults.Size = new Size(463, 300);
            dgvResults.TabIndex = 1;
            // 
            // lblResultsTitle
            // 
            lblResultsTitle.AutoSize = true;
            lblResultsTitle.BackColor = Color.Transparent;
            lblResultsTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultsTitle.ForeColor = Color.SteelBlue;
            lblResultsTitle.Location = new Point(52, 26);
            lblResultsTitle.Name = "lblResultsTitle";
            lblResultsTitle.Size = new Size(219, 46);
            lblResultsTitle.TabIndex = 0;
            lblResultsTitle.Text = "Final Results";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(5, 11, 37);
            ClientSize = new Size(1609, 945);
            Controls.Add(pnlResults);
            Controls.Add(description);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlMatrixInput);
            Controls.Add(heading);
            Controls.Add(pnlMatrix);
            Controls.Add(pnlSteps);
            Controls.Add(button1);
            Controls.Add(label1);
            MinimumSize = new Size(100, 650);
            Name = "Form1";
            Text = "Gaussian Elimination Solver";
            Load += Form1_Load_2;
            pnlSidebar.ResumeLayout(false);
            flowSteps.ResumeLayout(false);
            step1.ResumeLayout(false);
            step1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            step2.ResumeLayout(false);
            step2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            step3.ResumeLayout(false);
            step3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            step4.ResumeLayout(false);
            step4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView4).EndInit();
            step5.ResumeLayout(false);
            step5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView5).EndInit();
            pnlMatrixInput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numEquations).EndInit();
            ((System.ComponentModel.ISupportInitialize)numVariables).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMatrix).EndInit();
            pnlMatrix.ResumeLayout(false);
            pnlSteps.ResumeLayout(false);
            pnlResults.ResumeLayout(false);
            pnlResults.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label description;
        private Panel pnlSidebar;
        private Label logo;
        private Label subtitle;
        private Button btnHome;
        private Button btnInput;
        private Button btnSteps;
        private Button btnResults;
        private Button btnSettings;
        private FlowLayoutPanel flowSteps;
        private Panel pnlMatrixInput;
        private Label inputTitle;
        private Label equationsLabel;
        private NumericUpDown numEquations;
        private Label variablesLabel;
        private NumericUpDown numVariables;
        private Button btnCreateMatrix;
        private Label lblStepsTitle;
        private Label lblStepsDescription;
        private Label matrixTitle;
        private DataGridView dgvMatrix;
        private Label heading;
        private Panel pnlMatrix;
        private Panel pnlSteps;
        private Button button1;
        private Label label1;
        private Label lblStep1;
        private Label lblStep3;
        private Label lblStep4;
        private Label lblStep5;
        private Panel step1;
        private Panel step3;
        private Panel step4;
        private Panel step5;
        private DataGridView dataGridView3;
        private DataGridView dataGridView4;
        private DataGridView dataGridView5;
        private DataGridView dgvStep1;
        private DataGridView dgvStep2;
        private DataGridView dgvStep3;
        private DataGridView dataGridView2;
        private Panel step2;
        private DataGridView dataGridView1;
        private Label lblStep2;
        private Panel pnlResults;
        private DataGridView dgvResults;
        private Label lblResultsTitle;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label lblSolutionType;
        private Label lblSolutionMessage;
    }
}
