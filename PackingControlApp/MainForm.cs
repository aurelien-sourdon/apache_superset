using PackingControlApp.Models;
using PackingControlApp.Services;
using System.ComponentModel;

namespace PackingControlApp;

public partial class MainForm : Form
{
    private readonly OrderService _orderService = new();
    private Order? _currentOrder;
    private BindingList<OrderItem> _orderItems = new();

    public MainForm()
    {
        InitializeComponent();
        SetupDataGridView();
    }

    private void SetupDataGridView()
    {
        dgvItems.AutoGenerateColumns = false;
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SKU", HeaderText = "SKU", ReadOnly = true });
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Description", HeaderText = "Description", ReadOnly = true, Width = 250 });
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "Ordered Qty", ReadOnly = true });
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PackedQuantity", HeaderText = "Packed Qty", ReadOnly = true });
        dgvItems.DataSource = _orderItems;

        dgvItems.CellFormatting += (s, e) =>
        {
            if (dgvItems.Columns[e.ColumnIndex].DataPropertyName == "PackedQuantity")
            {
                if (dgvItems.Rows[e.RowIndex].DataBoundItem is OrderItem item)
                {
                    if (item.IsFullyPacked)
                    {
                        e.CellStyle!.BackColor = Color.LightGreen;
                    }
                }
            }
        };
    }

    private void btnSearch_Click(object sender, EventArgs e)
    {
        var orderId = txtOrderId.Text.Trim();
        if (string.IsNullOrEmpty(orderId)) return;

        _currentOrder = _orderService.GetOrder(orderId);

        if (_currentOrder != null)
        {
            lblOrderInfo.Text = $"Order: {_currentOrder.OrderId} | Customer: {_currentOrder.CustomerName}";
            _orderItems.Clear();
            foreach (var item in _currentOrder.Items)
            {
                _orderItems.Add(item);
            }
            lblStatus.Text = "Order loaded. Ready to pack.";
            txtBarcode.Focus();
        }
        else
        {
            MessageBox.Show("Order not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ClearOrder();
        }
    }

    private void ClearOrder()
    {
        _currentOrder = null;
        _orderItems.Clear();
        lblOrderInfo.Text = "Order Info: ";
        lblStatus.Text = "Status: Ready";
    }

    private void btnPack_Click(object sender, EventArgs e)
    {
        ProcessBarcode(txtBarcode.Text.Trim());
    }

    private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            ProcessBarcode(txtBarcode.Text.Trim());
            txtBarcode.Clear();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
    }

    private void ProcessBarcode(string barcode)
    {
        if (_currentOrder == null || string.IsNullOrEmpty(barcode)) return;

        var item = _orderItems.FirstOrDefault(i => i.Barcode == barcode || i.SKU == barcode);

        if (item != null)
        {
            if (item.PackedQuantity < item.Quantity)
            {
                item.PackedQuantity++;
                lblStatus.Text = $"Packed: {item.Description}";

                if (_currentOrder.IsFullyPacked)
                {
                    lblStatus.Text = "All items packed! You can now complete the order.";
                    lblStatus.ForeColor = Color.Green;
                }
            }
            else
            {
                MessageBox.Show("Item already fully packed.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        else
        {
            MessageBox.Show("Item not found in this order.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnComplete_Click(object sender, EventArgs e)
    {
        if (_currentOrder == null) return;

        if (!_currentOrder.IsFullyPacked)
        {
            var result = MessageBox.Show("Some items are not fully packed. Do you want to complete anyway?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;
        }

        _currentOrder.Status = OrderStatus.Packed;
        _orderService.SaveOrder(_currentOrder);

        MessageBox.Show($"Order {_currentOrder.OrderId} marked as Packed!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        ClearOrder();
        txtOrderId.Clear();
        txtOrderId.Focus();
    }
}
