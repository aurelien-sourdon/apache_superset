namespace PackingControlApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        txtOrderId = new TextBox();
        btnSearch = new Button();
        lblOrderInfo = new Label();
        dgvItems = new DataGridView();
        txtBarcode = new TextBox();
        btnPack = new Button();
        btnComplete = new Button();
        lblStatus = new Label();
        label1 = new Label();
        label2 = new Label();
        ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
        SuspendLayout();
        //
        // txtOrderId
        //
        txtOrderId.Location = new Point(12, 32);
        txtOrderId.Name = "txtOrderId";
        txtOrderId.Size = new Size(150, 23);
        txtOrderId.TabIndex = 0;
        //
        // btnSearch
        //
        btnSearch.Location = new Point(168, 31);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(75, 23);
        btnSearch.TabIndex = 1;
        btnSearch.Text = "Search";
        btnSearch.UseVisualStyleBackColor = true;
        btnSearch.Click += btnSearch_Click;
        //
        // lblOrderInfo
        //
        lblOrderInfo.AutoSize = true;
        lblOrderInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblOrderInfo.Location = new Point(12, 70);
        lblOrderInfo.Name = "lblOrderInfo";
        lblOrderInfo.Size = new Size(71, 15);
        lblOrderInfo.TabIndex = 2;
        lblOrderInfo.Text = "Order Info: ";
        //
        // dgvItems
        //
        dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvItems.Location = new Point(12, 100);
        dgvItems.Name = "dgvItems";
        dgvItems.Size = new Size(760, 250);
        dgvItems.TabIndex = 3;
        //
        // txtBarcode
        //
        txtBarcode.Location = new Point(12, 380);
        txtBarcode.Name = "txtBarcode";
        txtBarcode.Size = new Size(200, 23);
        txtBarcode.TabIndex = 4;
        txtBarcode.KeyDown += txtBarcode_KeyDown;
        //
        // btnPack
        //
        btnPack.Location = new Point(218, 379);
        btnPack.Name = "btnPack";
        btnPack.Size = new Size(75, 23);
        btnPack.TabIndex = 5;
        btnPack.Text = "Pack Item";
        btnPack.UseVisualStyleBackColor = true;
        btnPack.Click += btnPack_Click;
        //
        // btnComplete
        //
        btnComplete.Location = new Point(652, 379);
        btnComplete.Name = "btnComplete";
        btnComplete.Size = new Size(120, 23);
        btnComplete.TabIndex = 6;
        btnComplete.Text = "Complete Packing";
        btnComplete.UseVisualStyleBackColor = true;
        btnComplete.Click += btnComplete_Click;
        //
        // lblStatus
        //
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(12, 420);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(42, 15);
        lblStatus.TabIndex = 7;
        lblStatus.Text = "Status: Ready";
        //
        // label1
        //
        label1.AutoSize = true;
        label1.Location = new Point(12, 14);
        label1.Name = "label1";
        label1.Size = new Size(50, 15);
        label1.TabIndex = 8;
        label1.Text = "Order ID";
        //
        // label2
        //
        label2.AutoSize = true;
        label2.Location = new Point(12, 362);
        label2.Name = "label2";
        label2.Size = new Size(77, 15);
        label2.TabIndex = 9;
        label2.Text = "Scan Barcode";
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(784, 461);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(lblStatus);
        Controls.Add(btnComplete);
        Controls.Add(btnPack);
        Controls.Add(txtBarcode);
        Controls.Add(dgvItems);
        Controls.Add(lblOrderInfo);
        Controls.Add(btnSearch);
        Controls.Add(txtOrderId);
        Name = "MainForm";
        Text = "Logistics Packing Control";
        ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TextBox txtOrderId;
    private Button btnSearch;
    private Label lblOrderInfo;
    private DataGridView dgvItems;
    private TextBox txtBarcode;
    private Button btnPack;
    private Button btnComplete;
    private Label lblStatus;
    private Label label1;
    private Label label2;
}
