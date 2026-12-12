using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel.WinForms;

public partial class MainForm : Form
{
    private static readonly HttpClient HttpClient = new HttpClient
    {
        BaseAddress = new Uri("http://localhost:5055")
    };

    private readonly BindingSource _roomsBindingSource = new BindingSource();
    private List<RoomDto> _allRooms = new List<RoomDto>();
    private string _sortColumn = nameof(RoomDto.Number);
    private bool _sortAscending = true;
    private bool _isSyncingFields = false;

    public MainForm()
    {
        InitializeComponent();
        ToggleRoomTypeFields();
        SyncStatusWithOccupant();

        dgvRooms.DataSource = _roomsBindingSource;

        Load += async (_, _) => await LoadRoomsAsync();
        dgvRooms.CellClick += dgvRooms_CellClick;
        dgvRooms.ColumnHeaderMouseClick += dgvRooms_ColumnHeaderMouseClick;
        txtSearch.TextChanged += (_, _) => ApplyFilterAndSort();
        cmbSortBy.SelectedIndexChanged += cmbSortBy_SelectedIndexChanged;

        txtOccupantFirstName.TextChanged += (_, _) => SyncStatusWithOccupant();
        txtOccupantLastName.TextChanged += (_, _) => SyncStatusWithOccupant();
        txtOccupantId.TextChanged += (_, _) => SyncStatusWithOccupant();
    }

    // Reglas de estado y campos dinámicos
    private bool HasOccupantAssigned()
    {
        return !string.IsNullOrWhiteSpace(txtOccupantFirstName.Text)
            || !string.IsNullOrWhiteSpace(txtOccupantLastName.Text)
            || !string.IsNullOrWhiteSpace(txtOccupantId.Text);
    }

    private void SyncStatusWithOccupant()
    {
        if (_isSyncingFields)
        {
            return;
        }

        if (HasOccupantAssigned())
        {
            cmbStatus.SelectedItem = "Ocupada";
        }
        else
        {
            string currentStatus = cmbStatus.SelectedItem?.ToString() ?? "Disponible";
            if (currentStatus == "Ocupada")
            {
                cmbStatus.SelectedItem = "Disponible";
            }
        }
    }

    private string ResolveSelectedStatus(bool hasOccupant)
    {
        if (hasOccupant)
        {
            return "Ocupada";
        }

        string selected = cmbStatus.SelectedItem?.ToString() ?? "Disponible";
        if (selected == "Mantenimiento" || selected == "Limpieza")
        {
            return selected;
        }

        return "Disponible";
    }

    private void cmbRoomType_SelectedIndexChanged(object? sender, EventArgs e)
    {
        ToggleRoomTypeFields();

        if (_isSyncingFields)
        {
            return;
        }

        string selectedType = cmbRoomType.SelectedItem?.ToString() ?? string.Empty;
        switch (selectedType)
        {
            case "Doble":
                txtPricePerNight.Text = "60";
                break;
            case "Matrimonial":
                txtPricePerNight.Text = "75";
                break;
            case "Suite Junior":
                txtPricePerNight.Text = "120";
                break;
            case "Suite Presidencial":
                txtPricePerNight.Text = "200";
                break;
            default:
                txtPricePerNight.Text = "40";
                break;
        }
    }

    private void ToggleRoomTypeFields()
    {
        string selectedType = cmbRoomType.SelectedItem?.ToString() ?? string.Empty;
        bool isSuite = selectedType.Contains("Suite", StringComparison.OrdinalIgnoreCase);

        txtFloorLevel.Enabled = !isSuite;
        txtBedCount.Enabled = !isSuite;
        chkJacuzzi.Enabled = isSuite;
        chkBalcony.Enabled = isSuite;

        if (isSuite)
        {
            txtFloorLevel.Clear();
            txtBedCount.Clear();
        }
        else
        {
            if (string.IsNullOrWhiteSpace(txtFloorLevel.Text))
            {
                txtFloorLevel.Text = "1";
            }

            if (string.IsNullOrWhiteSpace(txtBedCount.Text))
            {
                txtBedCount.Text = "1";
            }

            chkJacuzzi.Checked = false;
            chkBalcony.Checked = false;
        }
    }

    // Estilos visuales llamados por el Designer
    private void PnlFormCard_Paint(object? sender, PaintEventArgs e)
    {
        ControlPaint.DrawBorder(
            e.Graphics,
            pnlFormCard.ClientRectangle,
            Color.FromArgb(222, 226, 230),
            ButtonBorderStyle.Solid);
    }

    private void PnlSearchBar_Paint(object? sender, PaintEventArgs e)
    {
        ControlPaint.DrawBorder(
            e.Graphics,
            pnlSearchBar.ClientRectangle,
            Color.FromArgb(222, 226, 230),
            ButtonBorderStyle.Solid);
    }

    private static Button StyleButton(string text, Color backColor, Color foreColor, Point location, Size size)
    {
        var btn = new Button
        {
            Text = text,
            BackColor = backColor,
            ForeColor = foreColor,
            Location = location,
            Size = size,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    // Carga, filtro y ordenamiento del catálogo
    private async Task LoadRoomsAsync()
    {
        try
        {
            var rooms = await HttpClient.GetFromJsonAsync<List<RoomDto>>("/api/rooms");
            _allRooms = rooms ?? new List<RoomDto>();

            ApplyFilterAndSort();
            ConfigureGridColumns();
        }
        catch (HttpRequestException)
        {
            MessageBox.Show(
                "No se pudo conectar con Hotel.Api en http://localhost:5055. Inicie primero el servidor API.",
                "Error de conexión",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void ApplyFilterAndSort()
    {
        string query = txtSearch.Text.Trim();
        IEnumerable<RoomDto> filtered = _allRooms;

        if (!string.IsNullOrWhiteSpace(query))
        {
            filtered = filtered.Where(r =>
                r.Number.ToString().Contains(query, StringComparison.OrdinalIgnoreCase) ||
                r.Category.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                r.Type.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                r.Status.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                r.Details.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                r.Features.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                r.Occupant.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (r.OccupantId != null && r.OccupantId.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                r.Total.ToString("N2").Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        IEnumerable<RoomDto> ordered;
        switch (_sortColumn)
        {
            case nameof(RoomDto.PricePerNight):
                ordered = _sortAscending ? filtered.OrderBy(r => r.PricePerNight) : filtered.OrderByDescending(r => r.PricePerNight);
                break;
            case nameof(RoomDto.Days):
                ordered = _sortAscending ? filtered.OrderBy(r => r.Days) : filtered.OrderByDescending(r => r.Days);
                break;
            case nameof(RoomDto.Total):
                ordered = _sortAscending ? filtered.OrderBy(r => r.Total) : filtered.OrderByDescending(r => r.Total);
                break;
            case nameof(RoomDto.Status):
                ordered = _sortAscending ? filtered.OrderBy(r => r.Status) : filtered.OrderByDescending(r => r.Status);
                break;
            case nameof(RoomDto.Category):
                ordered = _sortAscending ? filtered.OrderBy(r => r.Category) : filtered.OrderByDescending(r => r.Category);
                break;
            case nameof(RoomDto.Type):
                ordered = _sortAscending ? filtered.OrderBy(r => r.Type) : filtered.OrderByDescending(r => r.Type);
                break;
            case nameof(RoomDto.Occupant):
                ordered = _sortAscending ? filtered.OrderBy(r => r.Occupant) : filtered.OrderByDescending(r => r.Occupant);
                break;
            default:
                ordered = _sortAscending ? filtered.OrderBy(r => r.Number) : filtered.OrderByDescending(r => r.Number);
                break;
        }

        _roomsBindingSource.DataSource = new BindingList<RoomDto>(ordered.ToList());
    }

    private void ConfigureGridColumns()
    {
        if (dgvRooms.Columns.Count == 0)
        {
            return;
        }

        string[] hiddenColumns =
        {
            "Id",
            "DisplayLine",
            "FloorLevel",
            "BedCount",
            "HasJacuzzi",
            "HasBalcony",
            "OccupantFirstName",
            "OccupantLastName",
            "OccupantId",
            "OccupantAge"
        };

        foreach (string colName in hiddenColumns)
        {
            if (dgvRooms.Columns.Contains(colName))
            {
                dgvRooms.Columns[colName]!.Visible = false;
            }
        }

        dgvRooms.Columns["Number"]!.HeaderText = "N.º";
        dgvRooms.Columns["Category"]!.HeaderText = "Categoría";
        dgvRooms.Columns["Type"]!.HeaderText = "Tipo";
        dgvRooms.Columns["PricePerNight"]!.HeaderText = "Tarifa/Noche";
        dgvRooms.Columns["PricePerNight"]!.DefaultCellStyle.Format = "N2";
        dgvRooms.Columns["Days"]!.HeaderText = "Noches";
        dgvRooms.Columns["Total"]!.HeaderText = "Total";
        dgvRooms.Columns["Total"]!.DefaultCellStyle.Format = "N2";
        dgvRooms.Columns["Status"]!.HeaderText = "Estado";
        dgvRooms.Columns["Details"]!.HeaderText = "Detalles";
        dgvRooms.Columns["Occupant"]!.HeaderText = "Huésped";
        dgvRooms.Columns["Features"]!.HeaderText = "Características";
    }

    private void cmbSortBy_SelectedIndexChanged(object? sender, EventArgs e)
    {
        switch (cmbSortBy.SelectedIndex)
        {
            case 0:
                _sortColumn = nameof(RoomDto.Number);
                _sortAscending = true;
                break;
            case 1:
                _sortColumn = nameof(RoomDto.Number);
                _sortAscending = false;
                break;
            case 2:
                _sortColumn = nameof(RoomDto.Total);
                _sortAscending = false;
                break;
            case 3:
                _sortColumn = nameof(RoomDto.Total);
                _sortAscending = true;
                break;
            case 4:
                _sortColumn = nameof(RoomDto.PricePerNight);
                _sortAscending = false;
                break;
            case 5:
                _sortColumn = nameof(RoomDto.Status);
                _sortAscending = true;
                break;
            case 6:
                _sortColumn = nameof(RoomDto.Category);
                _sortAscending = true;
                break;
        }

        ApplyFilterAndSort();
    }

    private void dgvRooms_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.ColumnIndex < 0)
        {
            return;
        }

        string propertyName = dgvRooms.Columns[e.ColumnIndex].DataPropertyName;
        if (string.IsNullOrWhiteSpace(propertyName) || propertyName == nameof(RoomDto.Features))
        {
            return;
        }

        if (_sortColumn == propertyName)
        {
            _sortAscending = !_sortAscending;
        }
        else
        {
            _sortColumn = propertyName;
            _sortAscending = true;
        }

        ApplyFilterAndSort();
    }

    // Selección de fila en el catálogo
    private void dgvRooms_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvRooms.Rows[e.RowIndex].DataBoundItem is not RoomDto room)
        {
            return;
        }

        _isSyncingFields = true;
        try
        {
            txtRoomNumber.Text = room.Number.ToString();
            cmbRoomType.SelectedItem = room.Type;
            txtPricePerNight.Text = room.PricePerNight.ToString("0.##");
            txtDays.Text = room.Days.ToString();
            txtDetails.Text = room.Details;

            if (room.Category.Equals("Suite", StringComparison.OrdinalIgnoreCase))
            {
                chkJacuzzi.Checked = room.HasJacuzzi ?? false;
                chkBalcony.Checked = room.HasBalcony ?? false;
            }
            else
            {
                txtFloorLevel.Text = (room.FloorLevel ?? 1).ToString();
                txtBedCount.Text = (room.BedCount ?? 1).ToString();
            }

            txtOccupantFirstName.Text = room.OccupantFirstName ?? string.Empty;
            txtOccupantLastName.Text = room.OccupantLastName ?? string.Empty;
            txtOccupantId.Text = room.OccupantId ?? string.Empty;
            txtOccupantAge.Text = room.OccupantAge.HasValue ? room.OccupantAge.Value.ToString() : string.Empty;

            cmbStatus.SelectedItem = room.Status;
        }
        finally
        {
            _isSyncingFields = false;
        }
    }

    // Validación y limpieza de campos del huésped
    private bool TryReadOccupant(out string? firstName, out string? lastName, out string? id, out int? age)
    {
        firstName = string.IsNullOrWhiteSpace(txtOccupantFirstName.Text) ? null : txtOccupantFirstName.Text.Trim();
        lastName = string.IsNullOrWhiteSpace(txtOccupantLastName.Text) ? null : txtOccupantLastName.Text.Trim();
        id = string.IsNullOrWhiteSpace(txtOccupantId.Text) ? null : txtOccupantId.Text.Trim();
        age = null;

        if (!string.IsNullOrWhiteSpace(txtOccupantAge.Text))
        {
            if (!int.TryParse(txtOccupantAge.Text.Trim(), out int parsedAge) || parsedAge <= 0 || parsedAge > 125)
            {
                MessageBox.Show("Ingrese una edad válida para el huésped (entre 1 y 125).", "Validación");
                return false;
            }

            age = parsedAge;
        }

        return true;
    }

    private void ClearOccupantFields()
    {
        _isSyncingFields = true;
        try
        {
            txtOccupantFirstName.Clear();
            txtOccupantLastName.Clear();
            txtOccupantId.Clear();
            txtOccupantAge.Clear();
            cmbStatus.SelectedItem = "Disponible";
        }
        finally
        {
            _isSyncingFields = false;
        }
    }

    // Acciones CRUD
    private async void btnRegister_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtRoomNumber.Text, out int number) || number <= 0)
        {
            MessageBox.Show("Ingrese un número de habitación válido mayor a 0.", "Validación");
            return;
        }

        if (!TryReadOccupant(out string? firstName, out string? lastName, out string? occupantId, out int? occupantAge))
        {
            return;
        }

        bool hasOccupant = firstName != null || lastName != null || occupantId != null;
        string status = ResolveSelectedStatus(hasOccupant);

        string roomType = cmbRoomType.SelectedItem?.ToString() ?? "Individual (Single)";
        decimal pricePerNight = decimal.TryParse(txtPricePerNight.Text, out decimal parsedPrice) && parsedPrice > 0 ? parsedPrice : 40m;
        int days = int.TryParse(txtDays.Text, out int parsedDays) && parsedDays > 0 ? parsedDays : 1;
        string details = string.IsNullOrWhiteSpace(txtDetails.Text) ? "Estándar" : txtDetails.Text.Trim();
        bool isSuite = roomType.Contains("Suite", StringComparison.OrdinalIgnoreCase);

        try
        {
            HttpResponseMessage response;
            if (isSuite)
            {
                response = await HttpClient.PostAsJsonAsync("/api/rooms/suite", new
                {
                    Number = number,
                    Type = roomType,
                    PricePerNight = pricePerNight,
                    Days = days,
                    Status = status,
                    Details = details,
                    HasJacuzzi = chkJacuzzi.Checked,
                    HasBalcony = chkBalcony.Checked,
                    OccupantFirstName = firstName,
                    OccupantLastName = lastName,
                    OccupantId = occupantId,
                    OccupantAge = occupantAge
                });
            }
            else
            {
                int floor = int.TryParse(txtFloorLevel.Text, out int parsedFloor) && parsedFloor > 0 ? parsedFloor : 1;
                int beds = int.TryParse(txtBedCount.Text, out int parsedBeds) && parsedBeds > 0 ? parsedBeds : 1;

                response = await HttpClient.PostAsJsonAsync("/api/rooms/standard", new
                {
                    Number = number,
                    Type = roomType,
                    PricePerNight = pricePerNight,
                    Days = days,
                    Status = status,
                    Details = details,
                    FloorLevel = floor,
                    BedCount = beds,
                    OccupantFirstName = firstName,
                    OccupantLastName = lastName,
                    OccupantId = occupantId,
                    OccupantAge = occupantAge
                });
            }

            string msg = (await response.Content.ReadAsStringAsync()).Trim('"');
            MessageBox.Show(msg, "Registro de Habitación");

            if (response.IsSuccessStatusCode)
            {
                ClearOccupantFields();
                await LoadRoomsAsync();
            }
        }
        catch (HttpRequestException)
        {
            MessageBox.Show("Inicie primero Hotel.Api en http://localhost:5055.", "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtRoomNumber.Text, out int number) || number <= 0)
        {
            MessageBox.Show("Ingrese el número de habitación a modificar.", "Validación");
            return;
        }

        if (!TryReadOccupant(out string? firstName, out string? lastName, out string? occupantId, out int? occupantAge))
        {
            return;
        }

        bool hasOccupant = firstName != null || lastName != null || occupantId != null;
        string status = ResolveSelectedStatus(hasOccupant);

        decimal? newPrice = decimal.TryParse(txtPricePerNight.Text, out decimal parsedPrice) && parsedPrice > 0 ? parsedPrice : null;
        int? newDays = int.TryParse(txtDays.Text, out int parsedDays) && parsedDays > 0 ? parsedDays : null;

        try
        {
            var response = await HttpClient.PutAsJsonAsync($"/api/rooms/{number}", new
            {
                PricePerNight = newPrice,
                Days = newDays,
                Status = status,
                OccupantFirstName = firstName,
                OccupantLastName = lastName,
                OccupantId = occupantId,
                OccupantAge = occupantAge
            });

            string msg = (await response.Content.ReadAsStringAsync()).Trim('"');
            MessageBox.Show(msg, "Modificar Habitación");

            if (response.IsSuccessStatusCode)
            {
                await LoadRoomsAsync();
            }
        }
        catch (HttpRequestException)
        {
            MessageBox.Show("Inicie primero Hotel.Api en http://localhost:5055.", "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtRoomNumber.Text, out int number) || number <= 0)
        {
            MessageBox.Show("Ingrese el número de habitación a eliminar.", "Validación");
            return;
        }

        DialogResult confirm = MessageBox.Show(
            $"¿Está seguro de que desea eliminar la habitación #{number}?",
            "Confirmar eliminación",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        try
        {
            var response = await HttpClient.DeleteAsync($"/api/rooms/{number}");
            string msg = (await response.Content.ReadAsStringAsync()).Trim('"');
            MessageBox.Show(msg, "Eliminar Habitación");

            if (response.IsSuccessStatusCode)
            {
                ClearOccupantFields();
                await LoadRoomsAsync();
            }
        }
        catch (HttpRequestException)
        {
            MessageBox.Show("Inicie primero Hotel.Api en http://localhost:5055.", "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSearch_Click(object? sender, EventArgs e)
    {
        ApplyFilterAndSort();
    }

    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        await LoadRoomsAsync();
    }

    // DTO para mostrar los datos en el DataGridView
    private class RoomDto
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public decimal PricePerNight { get; set; }
        public int Days { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public string Features { get; set; } = string.Empty;
        public string DisplayLine { get; set; } = string.Empty;
        public int? FloorLevel { get; set; }
        public int? BedCount { get; set; }
        public bool? HasJacuzzi { get; set; }
        public bool? HasBalcony { get; set; }
        public string? OccupantFirstName { get; set; }
        public string? OccupantLastName { get; set; }
        public string? OccupantId { get; set; }
        public int? OccupantAge { get; set; }

        public string Occupant
        {
            get
            {
                string fullName = $"{OccupantFirstName} {OccupantLastName}".Trim();
                if (string.IsNullOrWhiteSpace(fullName) && string.IsNullOrWhiteSpace(OccupantId))
                {
                    return "Sin asignar";
                }

                string displayName = string.IsNullOrWhiteSpace(fullName) ? "Huésped" : fullName;
                string ageText = OccupantAge.HasValue ? $"{OccupantAge.Value} años" : "Edad N/D";
                string idText = string.IsNullOrWhiteSpace(OccupantId) ? string.Empty : $" | ID: {OccupantId}";
                return $"{displayName} ({ageText}){idText}";
            }
        }
    }
}
