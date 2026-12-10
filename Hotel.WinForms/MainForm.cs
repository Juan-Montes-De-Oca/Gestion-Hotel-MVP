using System;
using System.Collections.Generic;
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

    public MainForm()
    {
        InitializeComponent();
        ToggleRoomTypeFields();
        Load += async (_, _) => await LoadRoomsAsync();
    }

    private void cmbRoomType_SelectedIndexChanged(object? sender, EventArgs e)
    {
        ToggleRoomTypeFields();

        txtPricePerNight.Text = cmbRoomType.SelectedItem?.ToString() switch
        {
            "Doble" => "60",
            "Matrimonial" => "75",
            "Suite Junior" => "120",
            "Suite Presidencial" => "200",
            _ => "40"
        };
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
            if (string.IsNullOrWhiteSpace(txtFloorLevel.Text)) txtFloorLevel.Text = "1";
            if (string.IsNullOrWhiteSpace(txtBedCount.Text)) txtBedCount.Text = "1";
            chkJacuzzi.Checked = false;
            chkBalcony.Checked = false;
        }
    }

    private async Task LoadRoomsAsync()
{
    try
    {
        var rooms = await HttpClient.GetFromJsonAsync<List<RoomDto>>("/api/rooms");
        dgvRooms.DataSource = rooms ?? new List<RoomDto>();

        if (dgvRooms.Columns.Count > 0)
        {
            dgvRooms.Columns["Id"]!.Visible = false;
            dgvRooms.Columns["DisplayLine"]!.Visible = false;
            dgvRooms.Columns["Number"]!.HeaderText = "N.º";
            dgvRooms.Columns["Category"]!.HeaderText = "Categoría";
            dgvRooms.Columns["Type"]!.HeaderText = "Tipo";
            dgvRooms.Columns["PricePerNight"]!.HeaderText = "Precio/Noche";
            dgvRooms.Columns["PricePerNight"]!.DefaultCellStyle.Format = "N2";
            dgvRooms.Columns["Days"]!.HeaderText = "Días";
            dgvRooms.Columns["Total"]!.HeaderText = "Total";
            dgvRooms.Columns["Total"]!.DefaultCellStyle.Format = "N2";
            dgvRooms.Columns["Status"]!.HeaderText = "Estado";
            dgvRooms.Columns["Details"]!.HeaderText = "Detalles";
            dgvRooms.Columns["Features"]!.HeaderText = "Características";
        }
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

    private async void btnRegister_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtRoomNumber.Text, out int number) || number <= 0)
        {
            MessageBox.Show("Ingrese un número de habitación válido mayor a 0.", "Validación");
            return;
        }

        string roomType = cmbRoomType.SelectedItem?.ToString() ?? "Individual (Single)";
        decimal pricePerNight = decimal.TryParse(txtPricePerNight.Text, out var p) && p > 0 ? p : 40m;
        int days = int.TryParse(txtDays.Text, out var d) && d > 0 ? d : 1;
        string status = cmbStatus.SelectedItem?.ToString() ?? "Disponible";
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
                    HasBalcony = chkBalcony.Checked
                });
            }
            else
            {
                int floor = int.TryParse(txtFloorLevel.Text, out var f) && f > 0 ? f : 1;
                int beds = int.TryParse(txtBedCount.Text, out var b) && b > 0 ? b : 1;

                response = await HttpClient.PostAsJsonAsync("/api/rooms/standard", new
                {
                    Number = number,
                    Type = roomType,
                    PricePerNight = pricePerNight,
                    Days = days,
                    Status = status,
                    Details = details,
                    FloorLevel = floor,
                    BedCount = beds
                });
            }

            string msg = (await response.Content.ReadAsStringAsync()).Trim('"');
            MessageBox.Show(msg, "Registro de Habitación");
            await LoadRoomsAsync();
        }
        catch (HttpRequestException)
        {
            MessageBox.Show("Inicie primero Hotel.Api en http://localhost:5055.", "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnSearch_Click(object? sender, EventArgs e)
    {
        string input = txtSearch.Text.Trim();
        if (string.IsNullOrWhiteSpace(input))
        {
            await LoadRoomsAsync();
            return;
        }

        string url = int.TryParse(input, out int roomNumber)
            ? $"/api/rooms/search?number={roomNumber}"
            : $"/api/rooms/search?keyword={Uri.EscapeDataString(input)}";

        try
        {
            var results = await HttpClient.GetFromJsonAsync<List<string>>(url) ?? new List<string>();
            if (results.Count == 0)
            {
                MessageBox.Show("No se encontraron habitaciones con ese criterio.", "Búsqueda");
                return;
            }

            MessageBox.Show(string.Join(Environment.NewLine, results), "Resultados de Búsqueda");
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

        decimal? newPrice = decimal.TryParse(txtPricePerNight.Text, out var p) && p > 0 ? p : null;
        int? newDays = int.TryParse(txtDays.Text, out var d) && d > 0 ? d : null;
        string status = cmbStatus.SelectedItem?.ToString() ?? "Disponible";

        try
        {
            var response = await HttpClient.PutAsJsonAsync($"/api/rooms/{number}", new
            {
                PricePerNight = newPrice,
                Days = newDays,
                Status = status
            });

            string msg = (await response.Content.ReadAsStringAsync()).Trim('"');
            MessageBox.Show(msg, "Modificar Habitación");
            await LoadRoomsAsync();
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

        try
        {
            var response = await HttpClient.DeleteAsync($"/api/rooms/{number}");
            string msg = (await response.Content.ReadAsStringAsync()).Trim('"');
            MessageBox.Show(msg, "Eliminar Habitación");
            await LoadRoomsAsync();
        }
        catch (HttpRequestException)
        {
            MessageBox.Show("Inicie primero Hotel.Api en http://localhost:5055.", "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnRefresh_Click(object? sender, EventArgs e) => await LoadRoomsAsync();

private record RoomDto(
    int Id,
    int Number,
    string Category,
    string Type,
    decimal PricePerNight,
    int Days,
    decimal Total,
    string Status,
    string Details,
    string DisplayLine
)
{
    public string Features
    {
        get
        {
            if (string.IsNullOrWhiteSpace(DisplayLine)) return string.Empty;
            int idx = DisplayLine.LastIndexOf('|');
            return idx >= 0 && idx + 1 < DisplayLine.Length
                ? DisplayLine[(idx + 1)..].Trim()
                : DisplayLine;
        }
    }
}
}