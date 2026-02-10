using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PackingControlApp.Models;

public class OrderItem : INotifyPropertyChanged
{
    private string _sku = string.Empty;
    private string _description = string.Empty;
    private int _quantity;
    private int _packedQuantity;
    private string _barcode = string.Empty;

    public string SKU
    {
        get => _sku;
        set { _sku = value; OnPropertyChanged(); }
    }

    public string Description
    {
        get => _description;
        set { _description = value; OnPropertyChanged(); }
    }

    public int Quantity
    {
        get => _quantity;
        set { _quantity = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsFullyPacked)); }
    }

    public int PackedQuantity
    {
        get => _packedQuantity;
        set { _packedQuantity = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsFullyPacked)); }
    }

    public string Barcode
    {
        get => _barcode;
        set { _barcode = value; OnPropertyChanged(); }
    }

    public bool IsFullyPacked => PackedQuantity >= Quantity;

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
