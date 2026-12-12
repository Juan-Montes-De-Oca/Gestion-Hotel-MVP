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
        Color navyDark = Color.FromArgb(20, 33, 61);
        Color goldAccent = Color.FromArgb(217, 155, 38);
        Color slateBlue = Color.FromArgb(43, 84, 126);
        Color coralDanger = Color.FromArgb(192, 57, 43);
        Color bgCanvas = Color.FromArgb(244, 246, 249);
        Color cardWhite = Color.White;
        Color textDark = Color.FromArgb(33, 37, 41);

        this.Text = "StayCore — Sistema de Gestión y Registro de Habitaciones de Hotel";
        this.Size = new Size(1380, 820);
        this.MinimumSize = new Size(1180, 740);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = bgCanvas;
        this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

        pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 68,
            BackColor = navyDark,
            Padding = new Padding(24, 12, 24, 12)
        };

        lblBrand = new Label
        {
            Text = "STAYCORE",
            ForeColor = goldAccent,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            Location = new Point(24, 10),
            AutoSize = true
        };

        lblSubtitle = new Label
        {
            Text = "Suite de Gestión de Habitaciones, Tarifas y Disponibilidad Hotelera",
            ForeColor = Color.FromArgb(220, 226, 235),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
            Location = new Point(26, 40),
            AutoSize = true
        };

        pnlHeader.Controls.Add(lblBrand);
        pnlHeader.Controls.Add(lblSubtitle);
        this.Controls.Add(pnlHeader);

        pnlFormCard = new Panel
        {
            Location = new Point(20, 88),
            Size = new Size(345, 675),
            BackColor = cardWhite,
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left
        };
        pnlFormCard.Paint += PnlFormCard_Paint;
        this.Controls.Add(pnlFormCard);

        lblSectionTitle = new Label
        {
            Text = "Ficha de Habitación y Huésped",
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = navyDark,
            Location = new Point(20, 14),
            AutoSize = true
        };
        pnlFormCard.Controls.Add(lblSectionTitle);

        divider = new Panel
        {
            BackColor = goldAccent,
            Location = new Point(20, 40),
            Size = new Size(45, 3)
        };
        pnlFormCard.Controls.Add(divider);

        int leftLabel = 20;
        int leftInput = 135;
        int top = 54;
        int stepY = 34;

        pnlFormCard.Controls.Add(new Label { Text = "N.º Habitación:", ForeColor = textDark, Location = new Point(leftLabel, top + 4), AutoSize = true });
        txtRoomNumber = new TextBox { Location = new Point(leftInput, top), Width = 185, BorderStyle = BorderStyle.FixedSingle };
        pnlFormCard.Controls.Add(txtRoomNumber);

        top += stepY;
        pnlFormCard.Controls.Add(new Label { Text = "Tipo:", ForeColor = textDark, Location = new Point(leftLabel, top + 4), AutoSize = true });
        cmbRoomType = new ComboBox
        {
            Location = new Point(leftInput, top),
            Width = 185,
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat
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
        pnlFormCard.Controls.Add(cmbRoomType);

        top += stepY;
        pnlFormCard.Controls.Add(new Label { Text = "Tarifa / Noche:", ForeColor = textDark, Location = new Point(leftLabel, top + 4), AutoSize = true });
        txtPricePerNight = new TextBox { Location = new Point(leftInput, top), Width = 185, Text = "40", BorderStyle = BorderStyle.FixedSingle };
        pnlFormCard.Controls.Add(txtPricePerNight);

        top += stepY;
        pnlFormCard.Controls.Add(new Label { Text = "Noches (Días):", ForeColor = textDark, Location = new Point(leftLabel, top + 4), AutoSize = true });
        txtDays = new TextBox { Location = new Point(leftInput, top), Width = 185, Text = "1", BorderStyle = BorderStyle.FixedSingle };
        pnlFormCard.Controls.Add(txtDays);

        top += stepY;
        pnlFormCard.Controls.Add(new Label { Text = "Estado:", ForeColor = textDark, Location = new Point(leftLabel, top + 4), AutoSize = true });
        cmbStatus = new ComboBox
        {
            Location = new Point(leftInput, top),
            Width = 185,
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat
        };
        cmbStatus.Items.AddRange(new object[] { "Disponible", "Ocupada", "Mantenimiento", "Limpieza" });
        cmbStatus.SelectedIndex = 0;
        pnlFormCard.Controls.Add(cmbStatus);

        top += stepY;
        pnlFormCard.Controls.Add(new Label { Text = "Detalles:", ForeColor = textDark, Location = new Point(leftLabel, top + 4), AutoSize = true });
        txtDetails = new TextBox { Location = new Point(leftInput, top), Width = 185, Text = "Estándar", BorderStyle = BorderStyle.FixedSingle };
        pnlFormCard.Controls.Add(txtDetails);

        top += stepY;
        pnlFormCard.Controls.Add(new Label { Text = "Piso:", ForeColor = textDark, Location = new Point(leftLabel, top + 4), AutoSize = true });
        txtFloorLevel = new TextBox { Location = new Point(leftInput, top), Width = 60, Text = "1", BorderStyle = BorderStyle.FixedSingle };
        pnlFormCard.Controls.Add(txtFloorLevel);

        pnlFormCard.Controls.Add(new Label { Text = "Camas:", ForeColor = textDark, Location = new Point(210, top + 4), AutoSize = true });
        txtBedCount = new TextBox { Location = new Point(265, top), Width = 55, Text = "1", BorderStyle = BorderStyle.FixedSingle };
        pnlFormCard.Controls.Add(txtBedCount);

        top += stepY;
        chkJacuzzi = new CheckBox { Text = "Jacuzzi (+10%)", ForeColor = textDark, Location = new Point(leftInput, top), AutoSize = true };
        chkBalcony = new CheckBox { Text = "Balcón", ForeColor = textDark, Location = new Point(252, top), AutoSize = true };
        pnlFormCard.Controls.Add(chkJacuzzi);
        pnlFormCard.Controls.Add(chkBalcony);

        // SUBSECCIÓN: HUÉSPED ASIGNADO
        top += stepY + 2;
        Label lblGuestTitle = new Label
        {
            Text = "Huésped Asignado",
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = navyDark,
            Location = new Point(leftLabel, top),
            AutoSize = true
        };
        pnlFormCard.Controls.Add(lblGuestTitle);

        top += 26;
        pnlFormCard.Controls.Add(new Label { Text = "Nombre:", ForeColor = textDark, Location = new Point(leftLabel, top + 4), AutoSize = true });
        txtOccupantFirstName = new TextBox { Location = new Point(leftInput, top), Width = 185, BorderStyle = BorderStyle.FixedSingle };
        pnlFormCard.Controls.Add(txtOccupantFirstName);

        top += stepY;
        pnlFormCard.Controls.Add(new Label { Text = "Apellido:", ForeColor = textDark, Location = new Point(leftLabel, top + 4), AutoSize = true });
        txtOccupantLastName = new TextBox { Location = new Point(leftInput, top), Width = 185, BorderStyle = BorderStyle.FixedSingle };
        pnlFormCard.Controls.Add(txtOccupantLastName);

        top += stepY;
        pnlFormCard.Controls.Add(new Label { Text = "ID / Cédula:", ForeColor = textDark, Location = new Point(leftLabel, top + 4), AutoSize = true });
        txtOccupantId = new TextBox { Location = new Point(leftInput, top), Width = 185, BorderStyle = BorderStyle.FixedSingle };
        pnlFormCard.Controls.Add(txtOccupantId);

        top += stepY;
        pnlFormCard.Controls.Add(new Label { Text = "Edad:", ForeColor = textDark, Location = new Point(leftLabel, top + 4), AutoSize = true });
        txtOccupantAge = new TextBox { Location = new Point(leftInput, top), Width = 80, BorderStyle = BorderStyle.FixedSingle };
        pnlFormCard.Controls.Add(txtOccupantAge);

        // BOTONES ESTILIZADOS
        top += stepY + 8;
        btnRegister = StyleButton("Registrar", goldAccent, Color.White, new Point(20, top), new Size(300, 36));
        btnRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnRegister.Click += btnRegister_Click;
        pnlFormCard.Controls.Add(btnRegister);

        top += 42;
        btnUpdate = StyleButton("Modificar", slateBlue, Color.White, new Point(20, top), new Size(146, 34));
        btnDelete = StyleButton("Eliminar", coralDanger, Color.White, new Point(174, top), new Size(146, 34));
        btnUpdate.Click += btnUpdate_Click;
        btnDelete.Click += btnDelete_Click;
        pnlFormCard.Controls.Add(btnUpdate);
        pnlFormCard.Controls.Add(btnDelete);

        top += 40;
        btnRefresh = StyleButton("Actualizar Catálogo", Color.FromArgb(233, 236, 239), navyDark, new Point(20, top), new Size(300, 32));
        btnRefresh.Click += btnRefresh_Click;
        pnlFormCard.Controls.Add(btnRefresh);

        // PANEL DERECHO (BÚSQUEDA + ORDEN + CATÁLOGO)
        pnlSearchBar = new Panel
        {
            Location = new Point(385, 88),
            Size = new Size(955, 52),
            BackColor = cardWhite,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        pnlSearchBar.Paint += PnlSearchBar_Paint;
        this.Controls.Add(pnlSearchBar);

        txtSearch = new TextBox
        {
            Location = new Point(16, 14),
            Width = 588,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 10F),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            PlaceholderText = "Filtrar en vivo por habitación, huésped, ID, estado, tipo o característica..."
        };

        cmbSortBy = new ComboBox
        {
            Location = new Point(614, 13),
            Width = 192,
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        cmbSortBy.Items.AddRange(new object[]
        {
            "Ordenar: N.º (Asc)",
            "Ordenar: N.º (Desc)",
            "Ordenar: Total (Mayor a menor)",
            "Ordenar: Total (Menor a mayor)",
            "Ordenar: Tarifa (Mayor a menor)",
            "Ordenar: Estado (A-Z)",
            "Ordenar: Categoría (A-Z)"
        });
        cmbSortBy.SelectedIndex = 0;

        btnSearch = StyleButton("Buscar", navyDark, Color.White, new Point(816, 11), new Size(123, 30));
        btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSearch.Click += btnSearch_Click;

        pnlSearchBar.Controls.Add(txtSearch);
        pnlSearchBar.Controls.Add(cmbSortBy);
        pnlSearchBar.Controls.Add(btnSearch);

        dgvRooms = new DataGridView
        {
            Location = new Point(385, 152),
            Size = new Size(955, 611),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            BackgroundColor = cardWhite,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Color.FromArgb(235, 238, 242),
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            EnableHeadersVisualStyles = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
            RowTemplate = { Height = 36 }
        };

        dgvRooms.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = navyDark,
            ForeColor = Color.White,
            SelectionBackColor = navyDark,
            SelectionForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Padding = new Padding(8, 6, 8, 6),
            Alignment = DataGridViewContentAlignment.MiddleLeft
        };
        dgvRooms.ColumnHeadersHeight = 40;
        dgvRooms.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

        dgvRooms.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = textDark,
            SelectionBackColor = Color.FromArgb(252, 243, 224),
            SelectionForeColor = navyDark,
            Padding = new Padding(8, 4, 8, 4),
            Font = new Font("Segoe UI", 9.5F)
        };

        dgvRooms.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(248, 250, 252)
        };

        this.Controls.Add(dgvRooms);
    }

    private Panel pnlHeader = null!;
    private Label lblBrand = null!;
    private Label lblSubtitle = null!;
    private Panel pnlFormCard = null!;
    private Label lblSectionTitle = null!;
    private Panel divider = null!;
    private Panel pnlSearchBar = null!;
    private TextBox txtRoomNumber = null!;
    private ComboBox cmbRoomType = null!;
    private TextBox txtPricePerNight = null!;
    private TextBox txtDays = null!;
    private ComboBox cmbStatus = null!;
    private TextBox txtDetails = null!;
    private TextBox txtFloorLevel = null!;
    private TextBox txtBedCount = null!;
    private CheckBox chkJacuzzi = null!;
    private CheckBox chkBalcony = null!;
    private TextBox txtOccupantFirstName = null!;
    private TextBox txtOccupantLastName = null!;
    private TextBox txtOccupantId = null!;
    private TextBox txtOccupantAge = null!;
    private Button btnRegister = null!;
    private Button btnUpdate = null!;
    private Button btnDelete = null!;
    private Button btnRefresh = null!;
    private TextBox txtSearch = null!;
    private ComboBox cmbSortBy = null!;
    private Button btnSearch = null!;
    private DataGridView dgvRooms = null!;
}