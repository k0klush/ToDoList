using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private readonly IRepository<TaskItem> _repository;

        public Form1()
        {
            InitializeComponent();
            _repository = new TaskRepository();
            textBoxTask.KeyDown += textBoxTask_KeyDown;
            UpdateTaskList();
        }

        private void textBoxTask_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                AddTask();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            AddTask();
        }

        private bool ValidateTask(TaskItem task, out string errorMessage)
        {
            var context = new ValidationContext(task, serviceProvider: null, items: null);
            var results = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(task, context, results, true);
            if (!isValid)
            {
                errorMessage = string.Join("\n", results.Select(r => r.ErrorMessage));
                return false;
            }
            errorMessage = string.Empty;
            return true;
        }

        private void AddTask()
        {
            TaskItem newTask = new TaskItem(textBoxTask.Text.Trim());
            if (!ValidateTask(newTask, out string validationError))
            {
                MessageBox.Show(validationError, "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            bool isDuplicate = _repository.GetAll().Any(t => t.Text.Equals(newTask.Text, StringComparison.OrdinalIgnoreCase));
            if (isDuplicate)
            {
                MessageBox.Show("Така задача вже існує у списку!", "Порушення бізнес-правила", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _repository.Add(newTask);
            textBoxTask.Clear();
            UpdateTaskList();
        }

        private void UpdateTaskList()
        {
            ListBox.Items.Clear();
            List<TaskItem> tasks = _repository.GetAll().ToList();
            for (int i = 0; i < tasks.Count; i++)
            {
                ListBox.Items.Add($"{i + 1}. {tasks[i]}");
            }
            if (tasks.Count > 0 && tasks.All(t => t.IsDone))
            {
                ShowStatistics();
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (ListBox.SelectedIndex != -1)
            {
                List<TaskItem> tasks = _repository.GetAll().ToList();
                TaskItem taskToEdit = tasks[ListBox.SelectedIndex];
                string newText = Microsoft.VisualBasic.Interaction.InputBox("Редагуйте задачу:", "Редагування", taskToEdit.Text);
                if (!string.IsNullOrWhiteSpace(newText))
                {
                    TaskItem tempTask = new TaskItem(newText.Trim());
                    if (ValidateTask(tempTask, out string validationError))
                    {
                        taskToEdit.Text = tempTask.Text;
                        _repository.Save();
                        UpdateTaskList();
                    }
                    else
                    {
                        MessageBox.Show(validationError, "Помилка при редагуванні", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (ListBox.SelectedIndex != -1)
            {
                List<TaskItem> tasks = _repository.GetAll().ToList();
                TaskItem taskToDelete = tasks[ListBox.SelectedIndex];
                _repository.Remove(taskToDelete);
                UpdateTaskList();
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            if (ListBox.SelectedIndex != -1)
            {
                List<TaskItem> tasks = _repository.GetAll().ToList();
                tasks[ListBox.SelectedIndex].IsDone = !tasks[ListBox.SelectedIndex].IsDone;
                _repository.Save();
                UpdateTaskList();
            }
        }

        private void buttonUnDone_Click(object sender, EventArgs e)
        {
            if (ListBox.SelectedIndex != -1)
            {
                List<TaskItem> tasks = _repository.GetAll().ToList();
                tasks[ListBox.SelectedIndex].IsDone = false;
                _repository.Save();
                UpdateTaskList();
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            _repository.Clear();
            UpdateTaskList();
        }

        private void buttonSummary_Click(object sender, EventArgs e)
        {
            ShowStatistics();
        }

        private void ShowStatistics()
        {
            List<TaskItem> tasks = _repository.GetAll().ToList();
            int done = tasks.Count(t => t.IsDone);
            int notDone = tasks.Count(t => !t.IsDone);
            MessageBox.Show($"Підсумок дня: \n\nВиконано: {done} \nНе виконано: {notDone}", "Статистика");
        }

        private void textBoxTask_TextChanged(object sender, EventArgs e) { }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
    }

    public enum TaskStatus
    {
        NotDone,
        Done
    }

    public class TaskItem
    {
        private string text;
        private TaskStatus status;

        [Required(ErrorMessage = "Текст задачі не може бути порожнім.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Довжина задачі має бути від 3 до 100 символів.")]
        public string Text
        {
            get { return text; }
            set { text = value; }
        }

        public TaskStatus Status
        {
            get { return status; }
            set { status = value; }
        }

        [JsonIgnore]
        public bool IsDone
        {
            get { return status == TaskStatus.Done; }
            set { status = value ? TaskStatus.Done : TaskStatus.NotDone; }
        }

        public TaskItem() { }

        public TaskItem(string text)
        {
            this.text = text;
            status = TaskStatus.NotDone;
        }

        public override string ToString()
        {
            string mark = status == TaskStatus.Done ? "[✔]" : "[✖]";
            return $"{mark} {text}";
        }
    }

    public interface IRepository<T>
    {
        void Add(T item);
        void Remove(T item);
        void Clear();
        IEnumerable<T> GetAll();
        void Save();
    }

    public class TaskRepository : IRepository<TaskItem>
    {
        private List<TaskItem> _tasks = new List<TaskItem>();
        private readonly string _filePath = "tasks.json";

        public TaskRepository()
        {
            Load();
        }

        public void Add(TaskItem item)
        {
            _tasks.Add(item);
            Save();
        }

        public void Remove(TaskItem item)
        {
            _tasks.Remove(item);
            Save();
        }

        public void Clear()
        {
            _tasks.Clear();
            Save();
        }

        public IEnumerable<TaskItem> GetAll() => _tasks;

        public void Save()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(_tasks, options);
            File.WriteAllText(_filePath, jsonString);
        }

        private void Load()
        {
            if (File.Exists(_filePath))
            {
                string jsonString = File.ReadAllText(_filePath);
                if (!string.IsNullOrWhiteSpace(jsonString))
                {
                    _tasks = JsonSerializer.Deserialize<List<TaskItem>>(jsonString) ?? new List<TaskItem>();
                }
            }
        }
    }
}
