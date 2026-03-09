
namespace WinFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox textBoxTask;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.ListBox ListBox;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.Button buttonSummary;
        private System.Windows.Forms.Button buttonUnDone;
        private System.Windows.Forms.Button buttonClear;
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            textBoxTask = new TextBox();
            buttonAdd = new Button();
            ListBox = new ListBox();
            buttonDelete = new Button();
            buttonDone = new Button();
            buttonSummary = new Button();
            guna2AnimateWindow1 = new Guna.UI2.WinForms.Guna2AnimateWindow(components);
            colorDialog1 = new ColorDialog();
            buttonUnDone = new Button();
            buttonClear = new Button();
            SuspendLayout();
            // 
            // textBoxTask
            // 
            textBoxTask.Location = new Point(12, 23);
            textBoxTask.Name = "textBoxTask";
            textBoxTask.Size = new Size(277, 27);
            textBoxTask.TabIndex = 0;
            textBoxTask.TextChanged += textBoxTask_TextChanged;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(331, 21);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(120, 30);
            buttonAdd.TabIndex = 1;
            buttonAdd.Text = "Додати";
            buttonAdd.Click += buttonAdd_Click;
            // 
            // ListBox
            // 
            ListBox.BackColor = Color.White;
            ListBox.Location = new Point(12, 65);
            ListBox.Name = "ListBox";
            ListBox.Size = new Size(277, 404);
            ListBox.TabIndex = 2;
            ListBox.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(331, 244);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(120, 30);
            buttonDelete.TabIndex = 3;
            buttonDelete.Text = "Видалити";
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(331, 91);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(120, 30);
            buttonDone.TabIndex = 4;
            buttonDone.Text = "Виконано";
            buttonDone.Click += buttonDone_Click;
            // 
            // buttonSummary
            // 
            buttonSummary.Location = new Point(331, 439);
            buttonSummary.Name = "buttonSummary";
            buttonSummary.Size = new Size(120, 30);
            buttonSummary.TabIndex = 5;
            buttonSummary.Text = "Підсумок";
            buttonSummary.Click += buttonSummary_Click;
            // 
            // buttonUnDone
            // 
            buttonUnDone.Location = new Point(331, 144);
            buttonUnDone.Name = "buttonUnDone";
            buttonUnDone.Size = new Size(120, 30);
            buttonUnDone.TabIndex = 4;
            buttonUnDone.Text = "Не виконано";
            buttonUnDone.Click += buttonUnDone_Click;
            // 
            // buttonClear
            // 
            buttonClear.Location = new Point(331, 297);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(120, 30);
            buttonClear.TabIndex = 5;
            buttonClear.Text = "Очистити лист";
            buttonClear.Click += buttonClear_Click;
            // 
            // Form1
            // 
            BackColor = Color.FromArgb(252, 143, 198);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(478, 485);
            Controls.Add(textBoxTask);
            Controls.Add(buttonAdd);
            Controls.Add(ListBox);
            Controls.Add(buttonDelete);
            Controls.Add(buttonDone);
            Controls.Add(buttonSummary);
            Controls.Add(buttonUnDone);
            Controls.Add(buttonClear);
            ForeColor = Color.Black;
            Name = "Form1";
            Text = "ToDo List";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }
        private Guna.UI2.WinForms.Guna2AnimateWindow guna2AnimateWindow1;
        private ColorDialog colorDialog1;
    }
    public class EditForm : Form
    {
        public TextBox txtEdit;
        public EditForm(string currentText)
        {
            this.Text = "Редагування";
            this.Size = new System.Drawing.Size(300, 150);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            txtEdit = new TextBox { Left = 20, Top = 20, Width = 240, Text = currentText };
            Button btnOk = new Button { Text = "ОК", Left = 185, Top = 60, DialogResult = DialogResult.OK };
            this.Controls.Add(txtEdit);
            this.Controls.Add(btnOk);
        }
    }
}