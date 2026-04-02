using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;

namespace BlockBlastSolver
{
    public partial class Form1 : Form
    {
        private readonly PuzzleState _state = new();
        private Color manualBgColor = Color.Empty;

        public Form1()
        {
            InitializeComponent();
        }

        private static bool IsColorSimilar(Color c1, Color c2, int tolerance = 35)
        {
            int dr = c1.R - c2.R;
            int dg = c1.G - c2.G;
            int db = c1.B - c2.B;
            return Math.Sqrt(dr * dr + dg * dg + db * db) <= tolerance;
        }

        private static Bitmap CaptureGameArea()
        {
            const int x = 100;
            const int y = 200;
            const int width = 500;
            const int height = 500;

            var bmp = new Bitmap(width, height);
            using var g = Graphics.FromImage(bmp);
            g.CopyFromScreen(x, y, 0, 0, new Size(width, height));
            return bmp;
        }

        private static Bitmap CropImage(Bitmap source, Rectangle roi)
        {
            // Clamp ROI to source bounds
            roi.Intersect(new Rectangle(0, 0, source.Width, source.Height));
            if (roi.Width <= 0 || roi.Height <= 0)
                return new Bitmap(1, 1);

            var cropped = new Bitmap(roi.Width, roi.Height);
            using var g = Graphics.FromImage(cropped);
            g.DrawImage(source, 0, 0, roi, GraphicsUnit.Pixel);
            return cropped;
        }

        private static Image<Gray, byte> PreprocessImage(Bitmap inputBmp)
        {
            // Bitmap → BGR → Grayscale
            using var bgr = inputBmp.ToImage<Bgr, byte>();
            using var gray = bgr.Convert<Gray, byte>();

            // Gaussian blur (5×5 kernel) to smooth out 3D gradient effects
            var blurred = new Image<Gray, byte>(gray.Size);
            CvInvoke.GaussianBlur(gray, blurred, new Size(5, 5), 0);

            // Binary threshold: pixel >= 80 → 255 (white), else → 0 (black)
            var binary = new Image<Gray, byte>(gray.Size);
            CvInvoke.Threshold(blurred, binary, 80, 255, ThresholdType.Binary);
            blurred.Dispose();

            // Morphological dilation (default 3×3 rect kernel, 2 iterations)
            // to fill internal gaps inside tile blocks
            var dilated = new Image<Gray, byte>(gray.Size);
            using var kernel = new Mat();
            CvInvoke.Dilate(binary, dilated, kernel, new Point(-1, -1),
                iterations: 2, BorderType.Default, default);
            binary.Dispose();

            return dilated;
        }

        private static Rectangle AutoDetectBoard(Bitmap inputBmp)
        {
            // Convert to grayscale and run Canny edge detection
            using var bgr = inputBmp.ToImage<Bgr, byte>();
            using var gray = bgr.Convert<Gray, byte>();
            using var blurred = new Image<Gray, byte>(gray.Size);
            CvInvoke.GaussianBlur(gray, blurred, new Size(5, 5), 0);
            using var edges = new Image<Gray, byte>(gray.Size);
            CvInvoke.Canny(blurred, edges, 50, 150);

            // Dilate to close gaps in board outline
            using var dilated = new Image<Gray, byte>(gray.Size);
            using var kernel = new Mat();
            CvInvoke.Dilate(edges, dilated, kernel, new Point(-1, -1),
                iterations: 3, BorderType.Default, default);

            // Find all external contours
            using var contours = new VectorOfVectorOfPoint();
            using var hierarchy = new Mat();
            CvInvoke.FindContours(
                dilated, contours, hierarchy,
                RetrType.External, ChainApproxMethod.ChainApproxSimple);

            int totalArea = inputBmp.Width * inputBmp.Height;
            double maxArea = 0;
            Rectangle bestRect = new(0, 0, inputBmp.Width, inputBmp.Width);

            for (int i = 0; i < contours.Size; i++)
            {
                double area = CvInvoke.ContourArea(contours[i]);

                // Skip tiny noise and the full-image border
                if (area < totalArea * 0.05 || area >= totalArea * 0.95)
                    continue;

                var box = CvInvoke.BoundingRectangle(contours[i]);
                double aspect = (double)box.Width / box.Height;

                // Board must be roughly square (aspect ratio ≈ 1.0 ± 0.1)
                if (Math.Abs(aspect - 1.0) > 0.1)
                    continue;

                if (area > maxArea)
                {
                    maxArea = area;
                    bestRect = box;
                }
            }

            return bestRect;
        }

        private static List<Rectangle> FindBlockBoundingBoxes(Image<Gray, byte> processedImage)
        {
            int totalArea = processedImage.Width * processedImage.Height;
            const int minArea = 500;

            using var contours = new VectorOfVectorOfPoint();
            using var hierarchy = new Mat();

            CvInvoke.FindContours(
                processedImage,
                contours,
                hierarchy,
                RetrType.External,
                ChainApproxMethod.ChainApproxSimple);

            var boxes = new List<Rectangle>();

            for (int i = 0; i < contours.Size; i++)
            {
                double area = CvInvoke.ContourArea(contours[i]);
                if (area <= minArea || area >= totalArea)
                    continue;

                boxes.Add(CvInvoke.BoundingRectangle(contours[i]));
            }

            return boxes;
        }

        private static List<int[,]> ParseAvailableBlocks(Bitmap blocksBmp, int boardCellWidth, float scaleFactor)
        {
            int localCellSize = Math.Max(1, (int)(boardCellWidth * scaleFactor));

            using var processed = PreprocessImage(blocksBmp);

            // Find external contours and filter noise
            int totalArea = processed.Width * processed.Height;
            double minArea = localCellSize * localCellSize * 0.4;

            using var contours = new VectorOfVectorOfPoint();
            using var hierarchy = new Mat();
            CvInvoke.FindContours(
                processed,
                contours,
                hierarchy,
                RetrType.External,
                ChainApproxMethod.ChainApproxSimple);

            var boundingBoxes = new List<Rectangle>();
            for (int i = 0; i < contours.Size; i++)
            {
                double area = CvInvoke.ContourArea(contours[i]);
                if (area < minArea || area >= totalArea)
                    continue;

                boundingBoxes.Add(CvInvoke.BoundingRectangle(contours[i]));
            }

            // Sort left-to-right
            boundingBoxes.Sort((a, b) => a.X.CompareTo(b.X));

            // Convert each bounding box into an int[,] shape
            var shapes = new List<int[,]>();

            foreach (var box in boundingBoxes)
            {
                int cols = Math.Max(1, (int)Math.Round((double)box.Width / localCellSize));
                int rows = Math.Max(1, (int)Math.Round((double)box.Height / localCellSize));

                var shape = new int[rows, cols];

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < cols; c++)
                    {
                        // Center of this cell relative to the full image
                        int cx = box.X + (int)((c + 0.5) * localCellSize);
                        int cy = box.Y + (int)((r + 0.5) * localCellSize);

                        // Clamp to image bounds
                        cx = Math.Clamp(cx, 0, processed.Width - 1);
                        cy = Math.Clamp(cy, 0, processed.Height - 1);

                        shape[r, c] = processed.Data[cy, cx, 0] > 0 ? 1 : 0;
                    }
                }

                shapes.Add(shape);
            }

            return shapes;
        }

        private static int[,] ParseGridFromImageCV(Bitmap boardBmp, Color themeBgColor)
        {
            const int gridSize = 8;

            var grid = new int[gridSize, gridSize];
            int cellWidth = boardBmp.Width / gridSize;
            int cellHeight = boardBmp.Height / gridSize;

            for (int r = 0; r < gridSize; r++)
            {
                for (int c = 0; c < gridSize; c++)
                {
                    int centerX = c * cellWidth + cellWidth / 2;
                    int centerY = r * cellHeight + cellHeight / 2;

                    Color cellColor = boardBmp.GetPixel(centerX, centerY);

                    grid[r, c] = IsColorSimilar(cellColor, themeBgColor, 40) ? 0 : 1;
                }
            }

            return grid;
        }

        private static Bitmap GetDebugImage(Bitmap originalBmp)
        {
            const int gridSize = 8;

            using var processed = PreprocessImage(originalBmp);
            var boundingBoxes = FindBlockBoundingBoxes(processed);

            // Clone the original as a BGR image so we can draw on it
            using var canvas = originalBmp.ToImage<Bgr, byte>();

            // Draw each bounding box in Red (BGR: 0, 0, 255), thickness 2
            var red = new MCvScalar(0, 0, 255);
            foreach (var box in boundingBoxes)
                CvInvoke.Rectangle(canvas, box, red, 2);

            // Draw 8×8 grid lines in Green (BGR: 0, 255, 0), thickness 1
            var green = new MCvScalar(0, 255, 0);
            int cellW = originalBmp.Width / gridSize;
            int cellH = originalBmp.Height / gridSize;

            for (int i = 1; i < gridSize; i++)
            {
                // Vertical lines
                CvInvoke.Line(canvas,
                    new Point(i * cellW, 0),
                    new Point(i * cellW, originalBmp.Height),
                    green, 1);

                // Horizontal lines
                CvInvoke.Line(canvas,
                    new Point(0, i * cellH),
                    new Point(originalBmp.Width, i * cellH),
                    green, 1);
            }

            return canvas.ToBitmap();
        }

        private static int[,] ParseGridFromImage(Bitmap bmp)
        {
            const int gridSize = 8;
            const double cannyThreshLow = 50;
            const double cannyThreshHigh = 150;
            const double edgeDensityThreshold = 0.02;

            // Bitmap → Emgu grayscale image
            using var src = bmp.ToImage<Bgr, byte>();
            using var gray = src.Convert<Gray, byte>();

            // Gaussian blur to reduce noise, then Canny
            using var blurred = gray.SmoothGaussian(3);
            using var edges = blurred.Canny(cannyThreshLow, cannyThreshHigh);

            int imgW = edges.Width;
            int imgH = edges.Height;
            int cellW = imgW / gridSize;
            int cellH = imgH / gridSize;

            var grid = new int[gridSize, gridSize];

            for (int r = 0; r < gridSize; r++)
            {
                for (int c = 0; c < gridSize; c++)
                {
                    // Define the ROI for this cell
                    var roi = new Rectangle(c * cellW, r * cellH, cellW, cellH);
                    edges.ROI = roi;

                    // Count non-zero (edge) pixels in this cell
                    int edgePixels = CvInvoke.CountNonZero(edges);
                    double density = (double)edgePixels / (cellW * cellH);

                    grid[r, c] = density > edgeDensityThreshold ? 1 : 0;

                    edges.ROI = Rectangle.Empty;
                }
            }

            return grid;
        }

        private void BtnCapture_Click(object? sender, EventArgs e)
        {
            var screenshot = CaptureGameArea();
            AnalyzeAndDisplay(screenshot);
        }

        private void BtnCaptureAndAnalyze_Click(object? sender, EventArgs e)
        {
            // Use existing PictureBox image if available, otherwise capture screen
            var inputBmp = picBoard.Image is not null
                ? new Bitmap(picBoard.Image)
                : CaptureGameArea();

            // --- Auto-detect board, fall back to manual nudBoardY ---
            var boardRect = AutoDetectBoard(inputBmp);
            nudBoardY.Value = boardRect.Y;

            var boardBmp = CropImage(inputBmp, boardRect);

            int blocksTop = boardRect.Y + boardRect.Height;
            var blocksRect = new Rectangle(
                0, blocksTop,
                inputBmp.Width, inputBmp.Height - blocksTop);
            var blocksBmp = CropImage(inputBmp, blocksRect);

            // Show debug overlay on board
            picBoard.Image?.Dispose();
            picBoard.Image = GetDebugImage(boardBmp);

            picBlocks.Image?.Dispose();
            picBlocks.Image = blocksBmp;

            // Determine theme background color: prefer manual pick, fall back to auto
            Color bgColor;
            if (manualBgColor != Color.Empty)
            {
                bgColor = manualBgColor;
            }
            else
            {
                int startY = boardRect.Y;
                bgColor = inputBmp.GetPixel(inputBmp.Width / 4, Math.Max(0, startY - 30));
            }

            // Show active color in the preview swatches
            picThemeColor.BackColor = bgColor;
            lblThemeColor.Text = $"Theme: #{bgColor.R:X2}{bgColor.G:X2}{bgColor.B:X2}";
            picColorPreview.BackColor = bgColor;

            // Parse board grid
            _state.Grid = ParseGridFromImageCV(boardBmp, bgColor);
            PrintMatrixToTextBox(_state.Grid);

            // Parse available blocks
            int cellWidth = boardBmp.Width / 8;
            float scaleFactor = (float)nudScale.Value / 100f;
            var blockShapes = ParseAvailableBlocks(blocksBmp, cellWidth, scaleFactor);

            _state.AvailableBlocks.Clear();
            foreach (var shape in blockShapes)
                _state.AvailableBlocks.Add(new Block(shape));

            PrintBlockShapes(blockShapes);

            boardBmp.Dispose();
            inputBmp.Dispose();
        }

        private void PrintMatrixToTextBox(int[,] grid)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);

            txtLog.Clear();
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (c > 0) txtLog.AppendText(" ");
                    txtLog.AppendText(grid[r, c].ToString());
                }
                txtLog.AppendText(Environment.NewLine);
            }
        }

        private void PrintBlockShapes(List<int[,]> shapes)
        {
            txtBlocksLog.Clear();

            for (int idx = 0; idx < shapes.Count; idx++)
            {
                var shape = shapes[idx];
                int rows = shape.GetLength(0);
                int cols = shape.GetLength(1);

                txtBlocksLog.AppendText($"--- Block {idx + 1} ({rows}x{cols}) ---{Environment.NewLine}");
                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < cols; c++)
                    {
                        if (c > 0) txtBlocksLog.AppendText(" ");
                        txtBlocksLog.AppendText(shape[r, c].ToString());
                    }
                    txtBlocksLog.AppendText(Environment.NewLine);
                }
                txtBlocksLog.AppendText(Environment.NewLine);
            }
        }

        private void BtnCropTest_Click(object? sender, EventArgs e)
        {
            // Get the full screenshot from picBoard
            if (picBoard.Image is null)
            {
                MessageBox.Show("Load or paste an image first.",
                    "Crop", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var inputBmp = new Bitmap(picBoard.Image);

            // --- Crop board (square) and blocks (remainder below) ---
            int startY = (int)nudBoardY.Value;
            var boardRect = new Rectangle(
                0, startY,
                inputBmp.Width, inputBmp.Width);
            var boardBmp = CropImage(inputBmp, boardRect);

            var blocksRect = new Rectangle(
                0, startY + boardRect.Height,
                inputBmp.Width, inputBmp.Height - (startY + boardRect.Height));
            var blocksBmp = CropImage(inputBmp, blocksRect);

            // Debug: draw crop boundaries on original
            using var debug = inputBmp.ToImage<Bgr, byte>();
            var cyan = new MCvScalar(255, 255, 0);
            CvInvoke.Line(debug,
                new Point(0, startY),
                new Point(inputBmp.Width, startY),
                cyan, 2);
            CvInvoke.Line(debug,
                new Point(0, startY + boardRect.Height),
                new Point(inputBmp.Width, startY + boardRect.Height),
                cyan, 2);

            txtLog.Clear();
            txtLog.AppendText($"Image : {inputBmp.Width} x {inputBmp.Height}{Environment.NewLine}");
            txtLog.AppendText($"StartY: {startY}{Environment.NewLine}");
            txtLog.AppendText($"Board : ({boardRect.X}, {boardRect.Y}, {boardRect.Width}, {boardRect.Height}){Environment.NewLine}");
            txtLog.AppendText($"Blocks: ({blocksRect.X}, {blocksRect.Y}, {blocksRect.Width}, {blocksRect.Height}){Environment.NewLine}");

            // Display results
            picBoard.Image?.Dispose();
            picBoard.Image = debug.ToBitmap();

            picBlocks.Image?.Dispose();
            picBlocks.Image = blocksBmp;

            inputBmp.Dispose();
        }

        private void BtnLoadImage_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Select game board screenshot",
                Filter = "Image files|*.png;*.jpg;*.jpeg;*.bmp|All files|*.*"
            };

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                var bmp = new Bitmap(dlg.FileName);
                AnalyzeAndDisplay(bmp);
            }
        }

        private void BtnPasteImage_Click(object? sender, EventArgs e)
        {
            PasteFromClipboard();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e is { Control: true, KeyCode: Keys.V })
            {
                PasteFromClipboard();
                e.Handled = true;
                return;
            }
            base.OnKeyDown(e);
        }

        private void PasteFromClipboard()
        {
            if (!Clipboard.ContainsImage())
            {
                MessageBox.Show("Clipboard does not contain an image.",
                    "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var bmp = new Bitmap(Clipboard.GetImage()!);
            AnalyzeAndDisplay(bmp);
        }

        private void AnalyzeAndDisplay(Bitmap bmp)
        {
            picBoard.Image?.Dispose();
            picBoard.Image = bmp;

            _state.Grid = ParseGridFromImage(bmp);

            // Debug: dump the 8x8 grid to txtLog
            txtLog.Clear();
            for (int r = 0; r < 8; r++)
            {
                var cells = new int[8];
                for (int c = 0; c < 8; c++)
                    cells[c] = _state.Grid[r, c];
                txtLog.AppendText(string.Join(' ', cells) + Environment.NewLine);
            }
        }

        private void PicBoard_MouseClick(object? sender, MouseEventArgs e)
        {
            if (picBoard.Image is not Bitmap bmp)
                return;

            // Convert PictureBox coordinates (Zoom mode) to actual image coordinates
            float imgW = bmp.Width;
            float imgH = bmp.Height;
            float boxW = picBoard.ClientSize.Width;
            float boxH = picBoard.ClientSize.Height;

            float scale = Math.Min(boxW / imgW, boxH / imgH);
            float dispW = imgW * scale;
            float dispH = imgH * scale;
            float offsetX = (boxW - dispW) / 2f;
            float offsetY = (boxH - dispH) / 2f;

            int imgX = (int)((e.X - offsetX) / scale);
            int imgY = (int)((e.Y - offsetY) / scale);

            if (imgX < 0 || imgX >= bmp.Width || imgY < 0 || imgY >= bmp.Height)
                return;

            manualBgColor = bmp.GetPixel(imgX, imgY);
            picColorPreview.BackColor = manualBgColor;
        }

        private void BtnClearColor_Click(object? sender, EventArgs e)
        {
            manualBgColor = Color.Empty;
            picColorPreview.BackColor = SystemColors.Control;
        }

        private List<Strategy> _topStrategies = [];

        private void BtnSolve_Click(object? sender, EventArgs e)
        {
            if (_state.AvailableBlocks.Count == 0)
            {
                MessageBox.Show("No blocks detected. Run 'Capture & Analyze (CV)' first.",
                    "Solve", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var all = Solver.FindAllStrategies(_state.Grid, _state.AvailableBlocks);
            _topStrategies = Solver.GetBestStrategies(_state.Grid, _state.AvailableBlocks, all);

            DisplayStrategies(_topStrategies);
        }

        private void DisplayStrategies(List<Strategy> strategies)
        {
            lstStrategies.Items.Clear();
            txtBlocksLog.Clear();

            if (strategies.Count == 0)
            {
                lstStrategies.Items.Add("No valid strategy found.");
                return;
            }

            for (int i = 0; i < strategies.Count; i++)
            {
                var s = strategies[i];
                string line = $"#{i + 1} - Clear: {s.TotalLinesCleared} - Score: {s.Score:F0}";
                lstStrategies.Items.Add(line);
            }

            lstStrategies.SelectedIndex = 0;
        }

        private void LstStrategies_SelectedIndexChanged(object? sender, EventArgs e)
        {
            int idx = lstStrategies.SelectedIndex;
            if (idx < 0 || idx >= _topStrategies.Count)
                return;

            var s = _topStrategies[idx];
            txtBlocksLog.Clear();

            bool isBest = idx == 0;
            string header = isBest
                ? $"BEST >>> Chiến lược #{idx + 1}"
                : $"Chiến lược #{idx + 1}";

            txtBlocksLog.AppendText($"{header}{Environment.NewLine}");
            txtBlocksLog.AppendText($"Score: {s.Score:F0} | Clear: {s.TotalLinesCleared} hàng{Environment.NewLine}");
            txtBlocksLog.AppendText(Environment.NewLine);

            for (int step = 0; step < s.Placements.Count; step++)
            {
                var p = s.Placements[step];
                char label = (char)('A' + p.BlockIndex);
                txtBlocksLog.AppendText($"  Bước {step + 1}: Khối {label} tại ({p.Row},{p.Col}) → Clear: {p.LinesCleared}{Environment.NewLine}");
            }

            VisualizeStrategy(s);
        }

        private static Bitmap DrawBoardBitmap(int[,] board, HashSet<(int r, int c)>? highlightCells = null)
        {
            const int cellSize = 16;
            const int gridSize = 8;
            int imgSize = cellSize * gridSize + 1;
            var bmp = new Bitmap(imgSize, imgSize);
            using var g = Graphics.FromImage(bmp);
            g.Clear(Color.White);

            using var brushFilled = new SolidBrush(Color.FromArgb(240, 240, 240));
            using var brushEmpty = new SolidBrush(Color.FromArgb(120, 120, 120));
            using var brushHighlight = new SolidBrush(Color.Gold);
            using var pen = new Pen(Color.FromArgb(80, 80, 80));

            for (int r = 0; r < gridSize; r++)
            {
                for (int c = 0; c < gridSize; c++)
                {
                    var rect = new Rectangle(c * cellSize, r * cellSize, cellSize, cellSize);

                    if (highlightCells != null && highlightCells.Contains((r, c)))
                        g.FillRectangle(brushHighlight, rect);
                    else if (board[r, c] != 0)
                        g.FillRectangle(brushFilled, rect);
                    else
                        g.FillRectangle(brushEmpty, rect);

                    g.DrawRectangle(pen, rect);
                }
            }

            return bmp;
        }

        private void VisualizeStrategy(Strategy strategy)
        {
            PictureBox[] stepPics = [picStep1, picStep2, picStep3];
            Label[] stepLabels = [lblStep1, lblStep2, lblStep3];
            var board = (int[,])_state.Grid.Clone();

            for (int i = 0; i < 3; i++)
            {
                if (i >= strategy.Placements.Count)
                {
                    stepPics[i].Image?.Dispose();
                    stepPics[i].Image = null;
                    stepLabels[i].Text = $"Step {i + 1}";
                    continue;
                }

                var p = strategy.Placements[i];
                var block = _state.AvailableBlocks[p.BlockIndex];
                char label = (char)('A' + p.BlockIndex);

                // Collect highlight cells for the current block placement
                var highlight = new HashSet<(int, int)>();
                for (int r = 0; r < block.Height; r++)
                    for (int c = 0; c < block.Width; c++)
                        if (block.Shape[r, c] != 0)
                            highlight.Add((p.Row + r, p.Col + c));

                // Draw board with highlighted cells
                stepPics[i].Image?.Dispose();
                stepPics[i].Image = DrawBoardBitmap(board, highlight);
                stepLabels[i].Text = $"Step {i + 1}: {label} ({p.Row},{p.Col})";

                // Apply placement and clear lines for next step
                board = BoardLogic.PlaceBlock(board, block.Shape, p.Row, p.Col);
                BoardLogic.ClearLines(board);
            }
        }
    }
}
