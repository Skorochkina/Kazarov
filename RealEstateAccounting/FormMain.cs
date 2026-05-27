using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace RealEstateAccounting
{
    public partial class FormMain : Form
    {
        private string currentUserRole;
        private DataGridView dgvProperties;
        private TextBox txtSearch;
        private ComboBox cmbType;
        private Button btnFilter, btnAdd, btnEdit, btnDelete, btnPrint, btnRefresh;
        private Label lblStatus;

        // Для печати
        private PrintDocument printDocument;
        private PrintPreviewDialog printPreviewDialog;

        public FormMain(string role)
        {
            currentUserRole = role;
            InitializeComponent();
            this.Text = "Городское БТИ - Единый реестр недвижимости";
            try { this.Icon = new Icon("logo.ico"); } catch { }

            // Настройка печати
            printDocument = new PrintDocument();
            printDocument.PrintPage += new PrintPageEventHandler(printDocument_PrintPage);
            printPreviewDialog = new PrintPreviewDialog();
            printPreviewDialog.Document = printDocument;

            LoadData();

            // Если не администратор, скрываем кнопки добавления, редактирования, удаления
            if (currentUserRole != "Administrator")
            {
                btnAdd.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = false;
            }
        }

        private void InitializeComponent()
        {
            this.dgvProperties = new System.Windows.Forms.DataGridView();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.btnFilter = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProperties)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvProperties
            // 
            this.dgvProperties.AllowUserToAddRows = false;
            this.dgvProperties.AllowUserToDeleteRows = false;
            this.dgvProperties.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProperties.BackgroundColor = System.Drawing.Color.White;
            this.dgvProperties.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProperties.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.dgvProperties.Location = new System.Drawing.Point(12, 80);
            this.dgvProperties.Name = "dgvProperties";
            this.dgvProperties.ReadOnly = true;
            this.dgvProperties.RowTemplate.Height = 35;
            this.dgvProperties.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProperties.Size = new System.Drawing.Size(1060, 400);
            this.dgvProperties.TabIndex = 0;
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtSearch.Location = new System.Drawing.Point(12, 30);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(250, 29);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.Text = "Поиск по адресу или владельцу...";
            this.txtSearch.Enter += (s, e) => { if (txtSearch.Text == "Поиск по адресу или владельцу...") txtSearch.Text = ""; };
            this.txtSearch.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtSearch.Text)) txtSearch.Text = "Поиск по адресу или владельцу..."; };
            // 
            // cmbType
            // 
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbType.Items.AddRange(new object[] { "Все", "Квартира", "Частный дом", "Коммерция" });
            this.cmbType.Location = new System.Drawing.Point(275, 29);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(140, 29);
            this.cmbType.TabIndex = 2;
            this.cmbType.SelectedIndex = 0;
            // 
            // btnFilter
            // 
            this.btnFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
            this.btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilter.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnFilter.ForeColor = System.Drawing.Color.White;
            this.btnFilter.Location = new System.Drawing.Point(430, 27);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(100, 35);
            this.btnFilter.TabIndex = 3;
            this.btnFilter.Text = "🔍 Фильтр";
            this.btnFilter.UseVisualStyleBackColor = false;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(540, 27);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 35);
            this.btnAdd.TabIndex = 4;
            this.btnAdd.Text = "➕ Добавить";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.Black;
            this.btnEdit.Location = new System.Drawing.Point(650, 27);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(100, 35);
            this.btnEdit.TabIndex = 5;
            this.btnEdit.Text = "✏ Редакт.";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(760, 27);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 35);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "🗑 Удалить";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(870, 27);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(100, 35);
            this.btnPrint.TabIndex = 7;
            this.btnPrint.Text = "🖨 Печать";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(58)))), ((int)(((byte)(64)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(980, 27);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 35);
            this.btnRefresh.TabIndex = 8;
            this.btnRefresh.Text = "⟳ Обновить";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStatus.Location = new System.Drawing.Point(12, 495);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 19);
            this.lblStatus.TabIndex = 9;
            // 
            // FormMain
            // 
            this.ClientSize = new System.Drawing.Size(1094, 531);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.cmbType);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.dgvProperties);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            ((System.ComponentModel.ISupportInitialize)(this.dgvProperties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadData()
        {
            var data = DBInfo.GetAllProperties();
            dgvProperties.DataSource = null;
            dgvProperties.DataSource = data;
            dgvProperties.Columns["Id"].HeaderText = "ID";
            dgvProperties.Columns["Address"].HeaderText = "Адрес";
            dgvProperties.Columns["Type"].HeaderText = "Тип";
            dgvProperties.Columns["Area"].HeaderText = "Площадь (кв.м)";
            dgvProperties.Columns["Owner"].HeaderText = "Правообладатель";
            dgvProperties.Columns["CadastralValue"].HeaderText = "Кадастр. стоимость (руб)";

            // Форматирование отображения стоимости
            dgvProperties.Columns["CadastralValue"].DefaultCellStyle.Format = "N0";
            dgvProperties.Columns["Area"].DefaultCellStyle.Format = "N1";

            lblStatus.Text = $"Всего объектов: {data.Count} | Пользователь: {currentUserRole}";
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text;
            if (search == "Поиск по адресу или владельцу...") search = "";
            string type = cmbType.SelectedItem.ToString();
            if (type == "Все") type = "";

            var filtered = DBInfo.FilterProperties(search, type);
            dgvProperties.DataSource = null;
            dgvProperties.DataSource = filtered;
            lblStatus.Text = $"Найдено объектов: {filtered.Count}";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
            txtSearch.Text = "Поиск по адресу или владельцу...";
            cmbType.SelectedIndex = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            FormAddEditProperty addForm = new FormAddEditProperty();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
                MessageBox.Show("Объект успешно добавлен!", "Уведомление", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvProperties.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите объект для редактирования!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedId = (int)dgvProperties.SelectedRows[0].Cells["Id"].Value;
            var property = DBInfo.GetAllProperties().Find(p => p.Id == selectedId);

            if (property != null)
            {
                FormAddEditProperty editForm = new FormAddEditProperty(property);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                    MessageBox.Show("Объект успешно обновлен!", "Уведомление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProperties.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите объект для удаления!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedId = (int)dgvProperties.SelectedRows[0].Cells["Id"].Value;
            string address = dgvProperties.SelectedRows[0].Cells["Address"].Value.ToString();

            DialogResult result = MessageBox.Show($"Вы действительно хотите удалить объект по адресу:\n{address}?\n\nЭто действие невозможно отменить!",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                DBInfo.DeleteProperty(selectedId);
                LoadData();
                MessageBox.Show("Объект успешно удален!", "Уведомление", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvProperties.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для печати!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            printPreviewDialog.WindowState = FormWindowState.Maximized;
            printPreviewDialog.ShowDialog();
        }

        private void printDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Заголовок
            Font titleFont = new Font("Segoe UI", 18, FontStyle.Bold);
            Font headerFont = new Font("Segoe UI", 12, FontStyle.Bold);
            Font cellFont = new Font("Segoe UI", 10);
            Brush brush = Brushes.Black;

            float y = e.MarginBounds.Top;
            float x = e.MarginBounds.Left;
            float lineHeight = 25;

            // Рисуем заголовок
            string title = "ООО «Городское БТИ» - Реестр объектов недвижимости";
            SizeF titleSize = e.Graphics.MeasureString(title, titleFont);
            e.Graphics.DrawString(title, titleFont, brush, (e.MarginBounds.Width - titleSize.Width) / 2 + x, y);
            y += titleSize.Height + 10;

            // Дата печати
            string date = $"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}";
            e.Graphics.DrawString(date, cellFont, brush, x, y);
            y += lineHeight + 5;

            // Рисуем линию
            e.Graphics.DrawLine(Pens.Black, x, y, e.MarginBounds.Right, y);
            y += 10;

            // Заголовки столбцов
            string[] headers = { "ID", "Адрес", "Тип", "Площадь", "Владелец", "Стоимость (руб)" };
            float[] colWidths = { 40, 250, 80, 70, 150, 120 };
            float currentX = x;

            for (int i = 0; i < headers.Length; i++)
            {
                e.Graphics.DrawString(headers[i], headerFont, brush, currentX, y);
                currentX += colWidths[i];
            }
            y += lineHeight;

            // Рисуем линию под заголовками
            e.Graphics.DrawLine(Pens.Black, x, y, e.MarginBounds.Right, y);
            y += 5;

            // Данные
            for (int row = 0; row < dgvProperties.Rows.Count; row++)
            {
                currentX = x;

                // Проверяем, не вышли ли за пределы страницы
                if (y + lineHeight > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }

                // ID
                e.Graphics.DrawString(dgvProperties.Rows[row].Cells["Id"].Value.ToString(), cellFont, brush, currentX, y);
                currentX += colWidths[0];

                // Адрес
                string address = dgvProperties.Rows[row].Cells["Address"].Value.ToString();
                e.Graphics.DrawString(address, cellFont, brush, currentX, y);
                currentX += colWidths[1];

                // Тип
                e.Graphics.DrawString(dgvProperties.Rows[row].Cells["Type"].Value.ToString(), cellFont, brush, currentX, y);
                currentX += colWidths[2];

                // Площадь
                string area = string.Format("{0:N1}", dgvProperties.Rows[row].Cells["Area"].Value);
                e.Graphics.DrawString(area, cellFont, brush, currentX, y);
                currentX += colWidths[3];

                // Владелец
                e.Graphics.DrawString(dgvProperties.Rows[row].Cells["Owner"].Value.ToString(), cellFont, brush, currentX, y);
                currentX += colWidths[4];

                // Стоимость
                string cost = string.Format("{0:N0}", dgvProperties.Rows[row].Cells["CadastralValue"].Value);
                e.Graphics.DrawString(cost, cellFont, brush, currentX, y);

                y += lineHeight;
            }

            // Рисуем нижнюю линию и подпись
            e.Graphics.DrawLine(Pens.Black, x, y, e.MarginBounds.Right, y);
            y += 15;

            string footer = $"Всего объектов в реестре: {dgvProperties.Rows.Count}";
            e.Graphics.DrawString(footer, cellFont, brush, x, y);

            y += 20;
            string sign = "Генеральный директор ООО «Городское БТИ» __________________ А.В. Казаров";
            e.Graphics.DrawString(sign, cellFont, brush, x, y);
        }
    }
}