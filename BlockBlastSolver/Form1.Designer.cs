namespace BlockBlastSolver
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
            components = new System.ComponentModel.Container();

            picBoard = new PictureBox();
            btnCapture = new Button();
            btnLoadImage = new Button();
            btnPasteImage = new Button();
            btnCaptureAndAnalyze = new Button();
            picColorPreview = new PictureBox();
            btnClearColor = new Button();
            lblBoardY = new Label();
            nudBoardY = new NumericUpDown();
            btnCropTest = new Button();
            lblThemeColor = new Label();
            picThemeColor = new PictureBox();
            lblScale = new Label();
            nudScale = new NumericUpDown();
            btnSolve = new Button();
            picBlocks = new PictureBox();
            txtLog = new TextBox();
            lstStrategies = new ListBox();
            txtBlocksLog = new TextBox();
            lblStep1 = new Label();
            lblStep2 = new Label();
            lblStep3 = new Label();
            picStep1 = new PictureBox();
            picStep2 = new PictureBox();
            picStep3 = new PictureBox();

            ((System.ComponentModel.ISupportInitialize)picBoard).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picColorPreview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picThemeColor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBlocks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picStep1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picStep2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picStep3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBoardY).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudScale).BeginInit();
            SuspendLayout();

            // picBoard
            picBoard.Location = new Point(12, 12);
            picBoard.Size = new Size(400, 400);
            picBoard.BorderStyle = BorderStyle.FixedSingle;
            picBoard.SizeMode = PictureBoxSizeMode.Zoom;
            picBoard.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            picBoard.MouseClick += PicBoard_MouseClick;

            // btnCapture
            btnCapture.Location = new Point(12, 420);
            btnCapture.Size = new Size(128, 35);
            btnCapture.Text = "Capture && Analyze";
            btnCapture.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnCapture.Click += BtnCapture_Click;

            // btnLoadImage
            btnLoadImage.Location = new Point(148, 420);
            btnLoadImage.Size = new Size(128, 35);
            btnLoadImage.Text = "Load Image...";
            btnLoadImage.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnLoadImage.Click += BtnLoadImage_Click;

            // btnPasteImage
            btnPasteImage.Location = new Point(284, 420);
            btnPasteImage.Size = new Size(128, 35);
            btnPasteImage.Text = "Paste (Ctrl+V)";
            btnPasteImage.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnPasteImage.Click += BtnPasteImage_Click;

            // picBoard – eyedropper click
            picBoard.MouseClick += PicBoard_MouseClick;

            // btnCaptureAndAnalyze
            btnCaptureAndAnalyze.Location = new Point(12, 462);
            btnCaptureAndAnalyze.Size = new Size(255, 35);
            btnCaptureAndAnalyze.Text = "Capture && Analyze (CV)";
            btnCaptureAndAnalyze.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnCaptureAndAnalyze.Click += BtnCaptureAndAnalyze_Click;

            // picColorPreview (eyedropper swatch)
            picColorPreview.Location = new Point(273, 465);
            picColorPreview.Size = new Size(30, 30);
            picColorPreview.BorderStyle = BorderStyle.FixedSingle;
            picColorPreview.BackColor = SystemColors.Control;

            // btnClearColor
            btnClearColor.Location = new Point(309, 462);
            btnClearColor.Size = new Size(103, 35);
            btnClearColor.Text = "Clear Color";
            btnClearColor.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnClearColor.Click += BtnClearColor_Click;

            // lblBoardY
            lblBoardY.Location = new Point(12, 508);
            lblBoardY.Size = new Size(60, 25);
            lblBoardY.Text = "Board Y:";
            lblBoardY.TextAlign = ContentAlignment.MiddleLeft;

            // nudBoardY
            nudBoardY.Location = new Point(74, 508);
            nudBoardY.Size = new Size(70, 25);
            nudBoardY.Minimum = 0;
            nudBoardY.Maximum = 2000;
            nudBoardY.Value = 390;

            // btnCropTest
            btnCropTest.Location = new Point(152, 504);
            btnCropTest.Size = new Size(180, 35);
            btnCropTest.Text = "Crop && Preview";
            btnCropTest.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnCropTest.Click += BtnCropTest_Click;

            // lblThemeColor
            lblThemeColor.Location = new Point(338, 508);
            lblThemeColor.Size = new Size(45, 25);
            lblThemeColor.Text = "Theme:";
            lblThemeColor.TextAlign = ContentAlignment.MiddleLeft;

            // picThemeColor
            picThemeColor.Location = new Point(385, 508);
            picThemeColor.Size = new Size(25, 25);
            picThemeColor.BorderStyle = BorderStyle.FixedSingle;
            picThemeColor.BackColor = Color.Transparent;

            // lblScale
            lblScale.Location = new Point(12, 544);
            lblScale.Size = new Size(52, 25);
            lblScale.Text = "Scale%:";
            lblScale.TextAlign = ContentAlignment.MiddleLeft;

            // nudScale
            nudScale.Location = new Point(66, 544);
            nudScale.Size = new Size(55, 25);
            nudScale.Minimum = 30;
            nudScale.Maximum = 80;
            nudScale.Value = 45;
            nudScale.Increment = 5;

            // btnSolve
            btnSolve.Location = new Point(130, 540);
            btnSolve.Size = new Size(282, 30);
            btnSolve.Text = "Solve";
            btnSolve.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnSolve.Click += BtnSolve_Click;

            // picBlocks
            picBlocks.Location = new Point(12, 574);
            picBlocks.Size = new Size(400, 126);
            picBlocks.BorderStyle = BorderStyle.FixedSingle;
            picBlocks.SizeMode = PictureBoxSizeMode.Zoom;
            picBlocks.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // lblStep1
            lblStep1.Location = new Point(12, 704);
            lblStep1.Size = new Size(128, 18);
            lblStep1.Text = "Step 1";
            lblStep1.TextAlign = ContentAlignment.BottomCenter;
            lblStep1.Font = new Font("Consolas", 9F, FontStyle.Bold);

            // lblStep2
            lblStep2.Location = new Point(146, 704);
            lblStep2.Size = new Size(128, 18);
            lblStep2.Text = "Step 2";
            lblStep2.TextAlign = ContentAlignment.BottomCenter;
            lblStep2.Font = new Font("Consolas", 9F, FontStyle.Bold);

            // lblStep3
            lblStep3.Location = new Point(280, 704);
            lblStep3.Size = new Size(128, 18);
            lblStep3.Text = "Step 3";
            lblStep3.TextAlign = ContentAlignment.BottomCenter;
            lblStep3.Font = new Font("Consolas", 9F, FontStyle.Bold);

            // picStep1
            picStep1.Location = new Point(12, 724);
            picStep1.Size = new Size(128, 128);
            picStep1.BorderStyle = BorderStyle.FixedSingle;
            picStep1.SizeMode = PictureBoxSizeMode.Zoom;

            // picStep2
            picStep2.Location = new Point(146, 724);
            picStep2.Size = new Size(128, 128);
            picStep2.BorderStyle = BorderStyle.FixedSingle;
            picStep2.SizeMode = PictureBoxSizeMode.Zoom;

            // picStep3
            picStep3.Location = new Point(280, 724);
            picStep3.Size = new Size(128, 128);
            picStep3.BorderStyle = BorderStyle.FixedSingle;
            picStep3.SizeMode = PictureBoxSizeMode.Zoom;

            // txtLog (board grid output)
            txtLog.Location = new Point(424, 12);
            txtLog.Size = new Size(360, 340);
            txtLog.Multiline = true;
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Font = new Font("Consolas", 9F);
            txtLog.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // lstStrategies (top-10 strategy list)
            lstStrategies.Location = new Point(424, 360);
            lstStrategies.Size = new Size(360, 150);
            lstStrategies.Font = new Font("Consolas", 9F);
            lstStrategies.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lstStrategies.SelectedIndexChanged += LstStrategies_SelectedIndexChanged;

            // txtBlocksLog (strategy detail)
            txtBlocksLog.Location = new Point(424, 516);
            txtBlocksLog.Size = new Size(360, 184);
            txtBlocksLog.Multiline = true;
            txtBlocksLog.ReadOnly = true;
            txtBlocksLog.ScrollBars = ScrollBars.Vertical;
            txtBlocksLog.Font = new Font("Consolas", 9F);
            txtBlocksLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            // Form1
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 866);
            Controls.Add(picBoard);
            Controls.Add(btnCapture);
            Controls.Add(btnLoadImage);
            Controls.Add(btnPasteImage);
            Controls.Add(btnCaptureAndAnalyze);
            Controls.Add(picColorPreview);
            Controls.Add(btnClearColor);
            Controls.Add(lblBoardY);
            Controls.Add(nudBoardY);
            Controls.Add(btnCropTest);
            Controls.Add(lblThemeColor);
            Controls.Add(picThemeColor);
            Controls.Add(lblScale);
            Controls.Add(nudScale);
            Controls.Add(btnSolve);
            Controls.Add(picBlocks);
            Controls.Add(txtLog);
            Controls.Add(lstStrategies);
            Controls.Add(txtBlocksLog);
            Controls.Add(lblStep1);
            Controls.Add(lblStep2);
            Controls.Add(lblStep3);
            Controls.Add(picStep1);
            Controls.Add(picStep2);
            Controls.Add(picStep3);
            KeyPreview = true;
            Text = "Block Blast Solver";
            MinimumSize = new Size(600, 400);

            ((System.ComponentModel.ISupportInitialize)picBoard).EndInit();
            ((System.ComponentModel.ISupportInitialize)picColorPreview).EndInit();
            ((System.ComponentModel.ISupportInitialize)picThemeColor).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBlocks).EndInit();
            ((System.ComponentModel.ISupportInitialize)picStep1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picStep2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picStep3).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudBoardY).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudScale).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picBoard;
        private Button btnCapture;
        private Button btnLoadImage;
        private Button btnPasteImage;
        private Button btnCaptureAndAnalyze;
        private Label lblBoardY;
        private NumericUpDown nudBoardY;
        private Button btnCropTest;
        private PictureBox picBlocks;
        private TextBox txtLog;
        private ListBox lstStrategies;
        private TextBox txtBlocksLog;
        private Label lblThemeColor;
        private PictureBox picThemeColor;
        private PictureBox picColorPreview;
        private Button btnClearColor;
        private Label lblScale;
        private NumericUpDown nudScale;
        private Button btnSolve;
        private Label lblStep1;
        private Label lblStep2;
        private Label lblStep3;
        private PictureBox picStep1;
        private PictureBox picStep2;
        private PictureBox picStep3;
    }
}
