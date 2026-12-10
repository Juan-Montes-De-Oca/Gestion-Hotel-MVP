using System;
using System.Drawing;
using System.Windows.Forms;

namespace Hotel.WinForms;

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

    private void InitializeComponent()
    {
        this.Text = "Sistema de Gestión de Habitaciones de Hotel";
        this.Size = new Size(1280, 660);
        this.StartPosition = FormStartPosition.CenterScreen;

        int leftLabel = 20;
        int leftInput = 145;
        int top = 20;
        int stepY = 36;

        this.Controls.Add(new Label { Text = "N.º Habitación:", Location = new Point(leftLabel, top + 4), AutoSize = true });
        txtRoomNumber = new TextBox { Location = new Point(leftInput, top), Width = 120 };
        this.Controls.Add(txtRoomNumber);

        top += stepY;
        this.Controls.Add(new Label { Text = "Tipo:", Location = new Point(leftLabel, top + 4), AutoSize = true });
        cmbRoomType = new ComboBox
        {
            Location = new Point(leftInput, top),
            Width = 180,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbRoomType.Items.AddRange(new object[]
        {
            "Individual (Single)",
            "Doble",
            "Matrimonial",
            "Suite Junior",
            "Suite Presidencial"
        });
        cmbRoomType.SelectedIndex = 0;
        cmbRoomType.SelectedIndexChanged += cmbRoomType_SelectedIndexChanged;
        this.Controls.Add(cmbRoomType);

        top += stepY;
        this.Controls.Add(new Label { Text = "Precio / Noche:", Location = new Point(leftLabel, top + 4), AutoSize = true });
        txtPricePerNight = new TextBox { Location = new Point(leftInput, top), Width = 120, Text = "40" };
        this.Controls.Add(txtPricePerNight);

        top += stepY;
        this.Controls.Add(new Label { Text = "Días:", Location = new Point(leftLabel, top + 4), AutoSize = true });
        txtDays = new TextBox { Location = new Point(leftInput, top), Width = 120, Text = "1" };
        this.Controls.Add(txtDays);

        top += stepY;
        this.Controls.Add(new Label { Text = "Estado:", Location = new Point(leftLabel, top + 4), AutoSize = true });
        cmbStatus = new ComboBox
        {
            Location = new Point(leftInput, top),
            Width = 160,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbStatus.Items.AddRange(new object[] { "Disponible", "Ocupada", "Mantenimiento", "Limpieza" });
        cmbStatus.SelectedIndex = 0;
        this.Controls.Add(cmbStatus);

        top += stepY;
        this.Controls.Add(new Label { Text = "Detalles:", Location = new Point(leftLabel, top + 4), AutoSize = true });
        txtDetails = new TextBox { Location = new Point(leftInput, top), Width = 180, Text = "Estándar" };
        this.Controls.Add(txtDetails);

        top += stepY;
        this.Controls.Add(new Label { Text = "Piso:", Location = new Point(leftLabel, top + 4), AutoSize = true });
        txtFloorLevel = new TextBox { Location = new Point(leftInput, top), Width = 70, Text = "1" };
        this.Controls.Add(txtFloorLevel);

        this.Controls.Add(new Label { Text = "Camas:", Location = new Point(225, top + 4), AutoSize = true });
        txtBedCount = new TextBox { Location = new Point(275, top), Width = 50, Text = "1" };
        this.Controls.Add(txtBedCount);

        top += stepY;
        chkJacuzzi = new CheckBox { Text = "Jacuzzi (+10%)", Location = new Point(leftInput, top), AutoSize = true };
        chkBalcony = new CheckBox { Text = "Balcón", Location = new Point(255, top), AutoSize = true };
        this.Controls.Add(chkJacuzzi);
        this.Controls.Add(chkBalcony);

        top += stepY + 6;
        btnRegister = new Button { Text = "Registrar", Location = new Point(20, top), Width = 95, Height = 32 };
        btnUpdate = new Button { Text = "Modificar", Location = new Point(122, top), Width = 95, Height = 32 };
        btnDelete = new Button { Text = "Eliminar", Location = new Point(224, top), Width = 95, Height = 32 };

        btnRegister.Click += btnRegister_Click;
        btnUpdate.Click += btnUpdate_Click;
        btnDelete.Click += btnDelete_Click;

        this.Controls.Add(btnRegister);
        this.Controls.Add(btnUpdate);
        this.Controls.Add(btnDelete);

        top += 40;
        btnRefresh = new Button { Text = "Listar / Actualizar", Location = new Point(20, top), Width = 299, Height = 32 };
        btnRefresh.Click += btnRefresh_Click;
        this.Controls.Add(btnRefresh);

        txtSearch = new TextBox
        {
            Location = new Point(350, 20),
            Width = 750,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            PlaceholderText = "Buscar por número o palabra clave (tipo, estado, detalle)..."
        };
        btnSearch = new Button
        {
            Text = "Buscar",
            Location = new Point(1110, 18),
            Width = 130,
            Height = 28,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        btnSearch.Click += btnSearch_Click;

        this.Controls.Add(txtSearch);
        this.Controls.Add(btnSearch);

        dgvRooms = new DataGridView
        {
            Location = new Point(350, 56),
            Size = new Size(890, 540),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            ReadOnly = true,
            AllowUserToAddRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        };
        this.Controls.Add(dgvRooms);
    }

    private TextBox txtRoomNumber;
    private ComboBox cmbRoomType;
    private TextBox txtPricePerNight;
    private TextBox txtDays;
    private ComboBox cmbStatus;
    private TextBox txtDetails;
    private TextBox txtFloorLevel;
    private TextBox txtBedCount;
    private CheckBox chkJacuzzi;
    private CheckBox chkBalcony;
    private Button btnRegister;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnRefresh;
    private TextBox txtSearch;
    private Button btnSearch;
    private DataGridView dgvRooms;
}