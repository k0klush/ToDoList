using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
namespace WinFormsApp1{
    public enum TaskStatus{
        NotDone,
        Done
    }
    public partial class Form1 : Form{
        private List<TaskItem> tasks = new List<TaskItem>();
        public Form1(){
            InitializeComponent();
            textBoxTask.KeyDown += textBoxTask_KeyDown;
            ListBox.DoubleClick += listBox1_DoubleClick;
        }
        private void textBoxTask_KeyDown(object sender, KeyEventArgs e){
            if (e.KeyCode == Keys.Enter){
                AddTask();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
        private void buttonAdd_Click(object sender, EventArgs e){
            AddTask();
        }
        private void AddTask(){
            if (!string.IsNullOrWhiteSpace(textBoxTask.Text)){
                tasks.Add(new TaskItem(textBoxTask.Text));
                textBoxTask.Clear();
                UpdateTaskList();
            }else{
                MessageBox.Show("Введіть задачу!");
            }
        }
        private void UpdateTaskList(){
            ListBox.Items.Clear();
            for (int i = 0; i < tasks.Count; i++){
                ListBox.Items.Add($"{i + 1}. {tasks[i]}");
            }
            if (tasks.Count > 0 && tasks.All(t => t.IsDone)){
                ShowStatistics();
            }
        }
        private void listBox1_DoubleClick(object sender, EventArgs e){
            if (ListBox.SelectedIndex != -1){
                int index = ListBox.SelectedIndex;
                using (EditForm editForm = new EditForm(tasks[index].Text)){
                    if (editForm.ShowDialog() == DialogResult.OK){
                        string newText = editForm.txtEdit.Text;

                        if (!string.IsNullOrWhiteSpace(newText)){
                            tasks[index].Text = newText;
                            UpdateTaskList();
                        }
                    }
                }
            }
        }
        private void buttonDelete_Click(object sender, EventArgs e){
            if (ListBox.SelectedIndex != -1){
                tasks.RemoveAt(ListBox.SelectedIndex);
                UpdateTaskList();
            }
        }
        private void buttonDone_Click(object sender, EventArgs e){
            if (ListBox.SelectedIndex != -1){
                int index = ListBox.SelectedIndex;
                tasks[index].IsDone = !tasks[index].IsDone;
                UpdateTaskList();
            }
        }
        private void buttonUnDone_Click(object sender, EventArgs e){
            if (ListBox.SelectedIndex != -1){
                int index = ListBox.SelectedIndex;
                tasks[index].IsDone = false;
                UpdateTaskList();
            }
        }
        private void buttonClear_Click(object sender, EventArgs e)
        {
            ListBox.Items.Clear();
        }
        private void buttonSummary_Click(object sender, EventArgs e){
            ShowStatistics();
        }
        private void ShowStatistics(){
            int done = tasks.Count(t => t.IsDone);
            int notDone = tasks.Count(t => !t.IsDone);

            MessageBox.Show(
                $"Підсумок дня: \n\nВиконано: {done} \nНе виконано: {notDone}",
                "Статистика");
        }
        private void textBoxTask_TextChanged(object sender, EventArgs e) { }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
        public class TaskItem{
            private string text;
            private TaskStatus status;
            public string Text{
                get { return text; }
                set { text = value; }
            }
            public TaskStatus Status{
                get { return status; }
                set { status = value; }
            }
            public bool IsDone{
                get { return status == TaskStatus.Done; }
                set { status = value ? TaskStatus.Done : TaskStatus.NotDone; }
            }
            public TaskItem(string text){
                this.text = text;
                status = TaskStatus.NotDone;
            }
            public override string ToString()
            {
                string mark = status == TaskStatus.Done ? "[✔]" : "[✖]";
                return $"{mark} {text}";
            }
        }
    }
}