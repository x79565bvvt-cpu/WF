using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace _18._1  // ← имя вашего проекта
{
    public partial class Form1 : Form
    {
        // Список задач
        private List<TaskItem> tasks;
        private BindingSource bindingSource;
        private string currentFile;

        // Контролы формы
        private DataGridView dgvTasks;
        private TextBox txtTitle, txtDescription, txtCategory;
        private DateTimePicker dtpDueDate;
        private NumericUpDown numPriority, numProgress;
        private CheckBox chkImportant;
        private Button btnAdd, btnEdit, btnDelete, btnSave, btnLoad, btnExport;
        private Label lblTotal, lblActive, lblCompleted;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;

        public Form1()
        {
            InitializeComponent();
            InitializeData();
            CreateUI();
            LoadTasks();
        }

        private void InitializeData()
        {
            tasks = new List<TaskItem>();
            bindingSource = new BindingSource();
            currentFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "tasks.json");
        }

        private void CreateUI()
        {
            this.Text = "Менеджер задач";
            this.Size = new Size(1100, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // ========== Верхняя панель ввода ==========
            Panel inputPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 170,
                BackColor = Color.FromArgb(240, 248, 255),
                Padding = new Padding(10)
            };

            int y = 10;

            // Название
            Label lblTitle = new Label { Text = "Название:", Location = new Point(10, y), Size = new Size(70, 25) };
            txtTitle = new TextBox { Location = new Point(85, y), Size = new Size(200, 25) };
            inputPanel.Controls.Add(lblTitle);
            inputPanel.Controls.Add(txtTitle);

            // Категория
            Label lblCategory = new Label { Text = "Категория:", Location = new Point(310, y), Size = new Size(70, 25) };
            txtCategory = new TextBox { Location = new Point(385, y), Size = new Size(150, 25), Text = "Работа" };
            inputPanel.Controls.Add(lblCategory);
            inputPanel.Controls.Add(txtCategory);

            y += 35;

            // Описание
            Label lblDescription = new Label { Text = "Описание:", Location = new Point(10, y), Size = new Size(70, 25) };
            txtDescription = new TextBox { Location = new Point(85, y), Size = new Size(450, 60), Multiline = true };
            inputPanel.Controls.Add(lblDescription);
            inputPanel.Controls.Add(txtDescription);

            y += 70;

            // Срок выполнения
            Label lblDueDate = new Label { Text = "Срок:", Location = new Point(10, y), Size = new Size(70, 25) };
            dtpDueDate = new DateTimePicker { Location = new Point(85, y), Size = new Size(130, 25), Format = DateTimePickerFormat.Short };
            dtpDueDate.Value = DateTime.Now.AddDays(7);
            inputPanel.Controls.Add(lblDueDate);
            inputPanel.Controls.Add(dtpDueDate);

            // Приоритет
            Label lblPriority = new Label { Text = "Приоритет (1-3):", Location = new Point(230, y), Size = new Size(90, 25) };
            numPriority = new NumericUpDown { Location = new Point(325, y), Size = new Size(50, 25), Minimum = 1, Maximum = 3, Value = 2 };
            inputPanel.Controls.Add(lblPriority);
            inputPanel.Controls.Add(numPriority);

            // Прогресс
            Label lblProgress = new Label { Text = "Прогресс %:", Location = new Point(390, y), Size = new Size(70, 25) };
            numProgress = new NumericUpDown { Location = new Point(465, y), Size = new Size(50, 25), Minimum = 0, Maximum = 100, Value = 0 };
            inputPanel.Controls.Add(lblProgress);
            inputPanel.Controls.Add(numProgress);

            // Важная
            chkImportant = new CheckBox { Text = "Важная задача", Location = new Point(530, y), Size = new Size(100, 25) };
            inputPanel.Controls.Add(chkImportant);

            y += 35;

            // Кнопки
            btnAdd = new Button { Text = "Добавить", Location = new Point(10, y), Size = new Size(90, 30), BackColor = Color.LightGreen, FlatStyle = FlatStyle.Flat };
            btnAdd.Click += BtnAdd_Click;
            inputPanel.Controls.Add(btnAdd);

            btnEdit = new Button { Text = "Редактировать", Location = new Point(110, y), Size = new Size(100, 30), BackColor = Color.LightBlue, FlatStyle = FlatStyle.Flat };
            btnEdit.Click += BtnEdit_Click;
            inputPanel.Controls.Add(btnEdit);

            btnDelete = new Button { Text = "Удалить", Location = new Point(220, y), Size = new Size(90, 30), BackColor = Color.LightCoral, FlatStyle = FlatStyle.Flat };
            btnDelete.Click += BtnDelete_Click;
            inputPanel.Controls.Add(btnDelete);

            this.Controls.Add(inputPanel);

            // ========== DataGridView ==========
            dgvTasks = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            // Настройка колонок
            dgvTasks.AutoGenerateColumns = false;
            dgvTasks.Columns.Clear();

            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", DataPropertyName = "Id", Width = 50 });
            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn { Name = "Title", HeaderText = "Название", DataPropertyName = "Title", Width = 200 });
            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn { Name = "Category", HeaderText = "Категория", DataPropertyName = "Category", Width = 100 });
            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn { Name = "PriorityText", HeaderText = "Приоритет", DataPropertyName = "PriorityText", Width = 80 });
            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn { Name = "DueDate", HeaderText = "Срок", DataPropertyName = "DueDateText", Width = 100 });
            dgvTasks.Columns.Add(new DataGridViewCheckBoxColumn { Name = "IsCompleted", HeaderText = "Выполнено", DataPropertyName = "IsCompleted", Width = 80 });
            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn { Name = "Progress", HeaderText = "Прогресс", DataPropertyName = "Progress", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Format = "0'%'" } });
            dgvTasks.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "Статус", DataPropertyName = "StatusText", Width = 100 });

            // Подсветка строк
            dgvTasks.RowPrePaint += DgvTasks_RowPrePaint;
            dgvTasks.CellDoubleClick += (s, e) => EditSelectedTask();

            dgvTasks.DataSource = bindingSource;
            this.Controls.Add(dgvTasks);

            // ========== Нижняя панель ==========
            Panel bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 45,
                BackColor = Color.FromArgb(240, 248, 255),
                Padding = new Padding(10)
            };

            int by = 12;

            lblTotal = new Label { Text = "Всего: 0", Location = new Point(10, by), Size = new Size(80, 25), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            lblActive = new Label { Text = "Активных: 0", Location = new Point(100, by), Size = new Size(100, 25) };
            lblCompleted = new Label { Text = "Выполнено: 0", Location = new Point(200, by), Size = new Size(100, 25) };

            btnSave = new Button { Text = "Сохранить JSON", Location = new Point(700, by - 2), Size = new Size(110, 30), BackColor = Color.LightBlue, FlatStyle = FlatStyle.Flat };
            btnSave.Click += BtnSave_Click;

            btnLoad = new Button { Text = "Загрузить JSON", Location = new Point(820, by - 2), Size = new Size(110, 30), BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat };
            btnLoad.Click += BtnLoad_Click;

            btnExport = new Button { Text = "Экспорт CSV", Location = new Point(940, by - 2), Size = new Size(100, 30), BackColor = Color.LightGreen, FlatStyle = FlatStyle.Flat };
            btnExport.Click += BtnExport_Click;

            bottomPanel.Controls.AddRange(new Control[] { lblTotal, lblActive, lblCompleted, btnSave, btnLoad, btnExport });
            this.Controls.Add(bottomPanel);

            // ========== Статусная строка ==========
            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel("Готов");
            statusStrip.Items.Add(lblStatus);
            this.Controls.Add(statusStrip);
        }

        private void DgvTasks_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvTasks.Rows[e.RowIndex].DataBoundItem is TaskItem task)
            {
                if (task.IsCompleted)
                {
                    dgvTasks.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Gray;
                    dgvTasks.Rows[e.RowIndex].DefaultCellStyle.Font = new Font(dgvTasks.Font, FontStyle.Strikeout);
                }
                else if (task.IsImportant)
                {
                    dgvTasks.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightYellow;
                }

                if (task.IsOverdue && !task.IsCompleted)
                {
                    dgvTasks.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightPink;
                }
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название задачи!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TaskItem task = new TaskItem
            {
                Id = tasks.Count > 0 ? tasks.Max(t => t.Id) + 1 : 1,
                Title = txtTitle.Text,
                Description = txtDescription.Text,
                Category = string.IsNullOrWhiteSpace(txtCategory.Text) ? "Общие" : txtCategory.Text,
                DueDate = dtpDueDate.Value,
                Priority = (int)numPriority.Value,
                Progress = (double)numProgress.Value,
                IsImportant = chkImportant.Checked
            };

            tasks.Add(task);
            RefreshData();
            ClearInputs();
            UpdateStatus($"Задача \"{task.Title}\" добавлена");
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            EditSelectedTask();
        }

        private void EditSelectedTask()
        {
            if (dgvTasks.CurrentRow?.DataBoundItem is TaskItem task)
            {
                txtTitle.Text = task.Title;
                txtDescription.Text = task.Description;
                txtCategory.Text = task.Category;
                dtpDueDate.Value = task.DueDate ?? DateTime.Now.AddDays(7);
                numPriority.Value = task.Priority;
                numProgress.Value = (decimal)task.Progress;
                chkImportant.Checked = task.IsImportant;

                btnAdd.Enabled = false;
                btnEdit.Enabled = false;

                Button btnUpdate = new Button
                {
                    Text = "Обновить",
                    Location = btnAdd.Location,
                    Size = btnAdd.Size,
                    BackColor = Color.Orange,
                    FlatStyle = FlatStyle.Flat
                };
                btnUpdate.Click += (s, e) =>
                {
                    task.Title = txtTitle.Text;
                    task.Description = txtDescription.Text;
                    task.Category = txtCategory.Text;
                    task.DueDate = dtpDueDate.Value;
                    task.Priority = (int)numPriority.Value;
                    task.Progress = (double)numProgress.Value;
                    task.IsImportant = chkImportant.Checked;

                    RefreshData();
                    ClearInputs();
                    btnAdd.Enabled = true;
                    btnEdit.Enabled = true;
                    btnUpdate.Dispose();
                    UpdateStatus($"Задача \"{task.Title}\" обновлена");
                };

                Panel parent = btnAdd.Parent as Panel;
                parent.Controls.Add(btnUpdate);
                btnUpdate.BringToFront();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTasks.CurrentRow?.DataBoundItem is TaskItem task)
            {
                if (MessageBox.Show($"Удалить задачу \"{task.Title}\"?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    tasks.Remove(task);
                    RefreshData();
                    UpdateStatus($"Задача \"{task.Title}\" удалена");
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "JSON файлы (*.json)|*.json",
                DefaultExt = "json",
                FileName = "tasks.json"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                SaveToJson(dialog.FileName);
                currentFile = dialog.FileName;
                UpdateStatus($"Сохранено в {Path.GetFileName(dialog.FileName)}");
            }
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "JSON файлы (*.json)|*.json|Все файлы (*.*)|*.*"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadFromJson(dialog.FileName);
                currentFile = dialog.FileName;
                UpdateStatus($"Загружено из {Path.GetFileName(dialog.FileName)}");
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv",
                DefaultExt = "csv",
                FileName = "tasks_export.csv"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                ExportToCsv(dialog.FileName);
                UpdateStatus($"Экспортировано в {Path.GetFileName(dialog.FileName)}");
            }
        }

        private void SaveToJson(string filePath)
        {
            var settings = new JsonSerializerSettings
            {
                Formatting = Formatting.Indented,
                DateFormatString = "yyyy-MM-dd HH:mm:ss"
            };
            string json = JsonConvert.SerializeObject(tasks, settings);
            File.WriteAllText(filePath, json);
            MessageBox.Show("Данные сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadFromJson(string filePath)
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                var settings = new JsonSerializerSettings { DateFormatString = "yyyy-MM-dd HH:mm:ss" };
                tasks = JsonConvert.DeserializeObject<List<TaskItem>>(json, settings) ?? new List<TaskItem>();
                RefreshData();
            }
        }

        private void ExportToCsv(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
                writer.WriteLine("ID,Название,Описание,Категория,Приоритет,Срок,Прогресс,Важная,Статус");
                foreach (var task in tasks)
                {
                    writer.WriteLine($"{task.Id},\"{task.Title}\",\"{task.Description?.Replace("\"", "\"\"")}\"," +
                        $"{task.Category},{task.PriorityText},{task.DueDateText},{task.Progress}%," +
                        $"{(task.IsImportant ? "Да" : "Нет")},{task.StatusText}");
                }
            }
            MessageBox.Show($"Экспортировано {tasks.Count} задач в CSV!", "Успех",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadTasks()
        {
            // Добавляем примеры задач
            tasks.Add(new TaskItem { Id = 1, Title = "Изучить C#", Category = "Учеба", Priority = 3, DueDate = DateTime.Now.AddDays(7), Description = "Прочитать книгу по C#", Progress = 30 });
            tasks.Add(new TaskItem { Id = 2, Title = "Сделать домашнее задание", Category = "Учеба", Priority = 3, DueDate = DateTime.Now.AddDays(3), Progress = 0 });
            tasks.Add(new TaskItem { Id = 3, Title = "Купить продукты", Category = "Дом", Priority = 2, DueDate = DateTime.Now.AddDays(1), Progress = 0 });
            tasks.Add(new TaskItem { Id = 4, Title = "Позвонить родителям", Category = "Личное", Priority = 2, IsImportant = true, Progress = 0 });
            tasks.Add(new TaskItem { Id = 5, Title = "Записаться в спортзал", Category = "Здоровье", Priority = 1, DueDate = DateTime.Now.AddDays(14), Progress = 0 });

            RefreshData();
        }

        private void RefreshData()
        {
            bindingSource.DataSource = null;
            bindingSource.DataSource = tasks;

            // Обновляем статистику
            lblTotal.Text = $"Всего: {tasks.Count}";
            lblActive.Text = $"Активных: {tasks.Count(t => !t.IsCompleted)}";
            lblCompleted.Text = $"Выполнено: {tasks.Count(t => t.IsCompleted)}";
        }

        private void ClearInputs()
        {
            txtTitle.Clear();
            txtDescription.Clear();
            txtCategory.Text = "Работа";
            dtpDueDate.Value = DateTime.Now.AddDays(7);
            numPriority.Value = 2;
            numProgress.Value = 0;
            chkImportant.Checked = false;
        }

        private void UpdateStatus(string message)
        {
            lblStatus.Text = message;
        }
    }

    // ==================== КЛАСС ЗАДАЧИ ====================
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Category { get; set; } = "Общие";
        public DateTime? DueDate { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsImportant { get; set; }
        public int Priority { get; set; } = 2;
        public double Progress { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public string PriorityText => Priority == 1 ? "Низкий" : (Priority == 2 ? "Средний" : "Высокий");
        public string StatusText => IsCompleted ? "✓ Выполнено" : "○ В процессе";
        public string DueDateText => DueDate?.ToString("dd.MM.yyyy") ?? "Не указан";
        public bool IsOverdue => !IsCompleted && DueDate.HasValue && DueDate.Value.Date < DateTime.Today;
    }
}