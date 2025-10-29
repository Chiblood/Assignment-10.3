namespace Assignment_10._3
{
    partial class VehicleListingForm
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
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            PriceTextBox = new TextBox();
            YearTextBox = new TextBox();
            ModelTextBox = new TextBox();
            MakeTextBox = new TextBox();
            VINlabel = new Label();
            VehicleMakeLabel = new Label();
            VehicleModel = new Label();
            VehicleYear = new Label();
            VehiclePrice = new Label();
            VINTextBox = new TextBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            AddVehicleBtn = new Button();
            SubmitBtn = new Button();
            SelectBtn = new Button();
            UpdateBtn = new Button();
            DeleteBtn = new Button();
            CarsDataTable = new DataGridView();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CarsDataTable).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66.73327F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.2667351F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 1, 0);
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 1, 1);
            tableLayoutPanel1.Controls.Add(CarsDataTable, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 64.375F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 35.625F));
            tableLayoutPanel1.Size = new Size(1001, 480);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(PriceTextBox, 1, 4);
            tableLayoutPanel2.Controls.Add(YearTextBox, 1, 3);
            tableLayoutPanel2.Controls.Add(ModelTextBox, 1, 2);
            tableLayoutPanel2.Controls.Add(MakeTextBox, 1, 1);
            tableLayoutPanel2.Controls.Add(VINlabel, 0, 0);
            tableLayoutPanel2.Controls.Add(VehicleMakeLabel, 0, 1);
            tableLayoutPanel2.Controls.Add(VehicleModel, 0, 2);
            tableLayoutPanel2.Controls.Add(VehicleYear, 0, 3);
            tableLayoutPanel2.Controls.Add(VehiclePrice, 0, 4);
            tableLayoutPanel2.Controls.Add(VINTextBox, 1, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(671, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 5;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.Size = new Size(327, 303);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // PriceTextBox
            // 
            PriceTextBox.Anchor = AnchorStyles.Left;
            PriceTextBox.Location = new Point(166, 260);
            PriceTextBox.Name = "PriceTextBox";
            PriceTextBox.Size = new Size(158, 23);
            PriceTextBox.TabIndex = 9;
            // 
            // YearTextBox
            // 
            YearTextBox.Anchor = AnchorStyles.Left;
            YearTextBox.Location = new Point(166, 198);
            YearTextBox.Name = "YearTextBox";
            YearTextBox.Size = new Size(158, 23);
            YearTextBox.TabIndex = 8;
            // 
            // ModelTextBox
            // 
            ModelTextBox.Anchor = AnchorStyles.Left;
            ModelTextBox.Location = new Point(166, 138);
            ModelTextBox.Name = "ModelTextBox";
            ModelTextBox.Size = new Size(158, 23);
            ModelTextBox.TabIndex = 7;
            // 
            // MakeTextBox
            // 
            MakeTextBox.Anchor = AnchorStyles.Left;
            MakeTextBox.Location = new Point(166, 78);
            MakeTextBox.Name = "MakeTextBox";
            MakeTextBox.Size = new Size(158, 23);
            MakeTextBox.TabIndex = 6;
            // 
            // VINlabel
            // 
            VINlabel.Anchor = AnchorStyles.Right;
            VINlabel.AutoSize = true;
            VINlabel.Location = new Point(93, 22);
            VINlabel.Name = "VINlabel";
            VINlabel.Size = new Size(67, 16);
            VINlabel.TabIndex = 0;
            VINlabel.Text = "VIN Label";
            // 
            // VehicleMakeLabel
            // 
            VehicleMakeLabel.Anchor = AnchorStyles.Right;
            VehicleMakeLabel.AutoSize = true;
            VehicleMakeLabel.Location = new Point(70, 82);
            VehicleMakeLabel.Name = "VehicleMakeLabel";
            VehicleMakeLabel.Size = new Size(90, 16);
            VehicleMakeLabel.TabIndex = 1;
            VehicleMakeLabel.Text = "Vehicle Make";
            // 
            // VehicleModel
            // 
            VehicleModel.Anchor = AnchorStyles.Right;
            VehicleModel.AutoSize = true;
            VehicleModel.Location = new Point(66, 142);
            VehicleModel.Name = "VehicleModel";
            VehicleModel.Size = new Size(94, 16);
            VehicleModel.TabIndex = 2;
            VehicleModel.Text = "Vehicle Model";
            // 
            // VehicleYear
            // 
            VehicleYear.Anchor = AnchorStyles.Right;
            VehicleYear.AutoSize = true;
            VehicleYear.Location = new Point(75, 202);
            VehicleYear.Name = "VehicleYear";
            VehicleYear.Size = new Size(85, 16);
            VehicleYear.TabIndex = 3;
            VehicleYear.Text = "Vehicle Year";
            // 
            // VehiclePrice
            // 
            VehiclePrice.Anchor = AnchorStyles.Right;
            VehiclePrice.AutoSize = true;
            VehiclePrice.Location = new Point(72, 263);
            VehiclePrice.Name = "VehiclePrice";
            VehiclePrice.Size = new Size(88, 16);
            VehiclePrice.TabIndex = 4;
            VehiclePrice.Text = "Vehicle Price";
            // 
            // VINTextBox
            // 
            VINTextBox.Anchor = AnchorStyles.Left;
            VINTextBox.Location = new Point(166, 18);
            VINTextBox.Name = "VINTextBox";
            VINTextBox.Size = new Size(158, 23);
            VINTextBox.TabIndex = 5;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(AddVehicleBtn);
            flowLayoutPanel1.Controls.Add(SubmitBtn);
            flowLayoutPanel1.Controls.Add(SelectBtn);
            flowLayoutPanel1.Controls.Add(UpdateBtn);
            flowLayoutPanel1.Controls.Add(DeleteBtn);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(671, 312);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(327, 165);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // AddVehicleBtn
            // 
            AddVehicleBtn.AutoSize = true;
            AddVehicleBtn.Location = new Point(3, 3);
            AddVehicleBtn.Name = "AddVehicleBtn";
            AddVehicleBtn.Size = new Size(321, 26);
            AddVehicleBtn.TabIndex = 0;
            AddVehicleBtn.Text = "Add Vehicle (Random VIN)";
            AddVehicleBtn.UseVisualStyleBackColor = true;
            AddVehicleBtn.Click += AddVehicleBtn_Click;
            // 
            // SubmitBtn
            // 
            SubmitBtn.AutoSize = true;
            SubmitBtn.Location = new Point(3, 35);
            SubmitBtn.Name = "SubmitBtn";
            SubmitBtn.Size = new Size(321, 26);
            SubmitBtn.TabIndex = 1;
            SubmitBtn.Text = "Submit Vehicle to DB";
            SubmitBtn.UseVisualStyleBackColor = true;
            SubmitBtn.Click += SubmitBtn_Click;
            // 
            // SelectBtn
            // 
            SelectBtn.AutoSize = true;
            SelectBtn.Location = new Point(3, 67);
            SelectBtn.Name = "SelectBtn";
            SelectBtn.Size = new Size(321, 26);
            SelectBtn.TabIndex = 2;
            SelectBtn.Text = "Select for Update";
            SelectBtn.UseVisualStyleBackColor = true;
            SelectBtn.Click += SelectBtn_Click;
            // 
            // UpdateBtn
            // 
            UpdateBtn.AutoSize = true;
            UpdateBtn.Location = new Point(3, 99);
            UpdateBtn.Name = "UpdateBtn";
            UpdateBtn.Size = new Size(321, 26);
            UpdateBtn.TabIndex = 3;
            UpdateBtn.Text = "Update";
            UpdateBtn.UseVisualStyleBackColor = true;
            UpdateBtn.Click += UpdateBtn_Click;
            // 
            // DeleteBtn
            // 
            DeleteBtn.AutoSize = true;
            DeleteBtn.Location = new Point(3, 131);
            DeleteBtn.Name = "DeleteBtn";
            DeleteBtn.Size = new Size(321, 26);
            DeleteBtn.TabIndex = 4;
            DeleteBtn.Text = "Delete";
            DeleteBtn.UseVisualStyleBackColor = true;
            DeleteBtn.Click += DeleteBtn_Click;
            // 
            // CarsDataTable
            // 
            CarsDataTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            CarsDataTable.Dock = DockStyle.Fill;
            CarsDataTable.Location = new Point(3, 3);
            CarsDataTable.Name = "CarsDataTable";
            tableLayoutPanel1.SetRowSpan(CarsDataTable, 2);
            CarsDataTable.Size = new Size(662, 474);
            CarsDataTable.TabIndex = 2;
            // 
            // VehicleListingForm
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1001, 480);
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Arial", 10F);
            Name = "VehicleListingForm";
            Text = "Vehicle Listing Form";
            Load += VehicleListingForm_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)CarsDataTable).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button AddVehicleBtn;
        private Label VINlabel;
        private Label VehicleMakeLabel;
        private Label VehicleModel;
        private Label VehicleYear;
        private TextBox PriceTextBox;
        private TextBox YearTextBox;
        private TextBox ModelTextBox;
        private TextBox MakeTextBox;
        private Label VehiclePrice;
        private TextBox VINTextBox;
        private Button SubmitBtn;
        private DataGridView CarsDataTable;
        private Button SelectBtn;
        private Button UpdateBtn;
        private Button DeleteBtn;
    }
}
