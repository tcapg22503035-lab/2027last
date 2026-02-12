namespace MemoApp
{
    partial class Form1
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtContent = new TextBox();
            btnAdd = new Button();
            btnDelete = new Button();
            btnLoad = new Button();
            listBox1 = new ListBox();
            SuspendLayout();
            // 
            // txtContent
            // 
            txtContent.Location = new Point(30, 30);
            txtContent.Multiline = true;
            txtContent.Name = "txtContent";
            txtContent.Size = new Size(300, 200);
            txtContent.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(360, 30);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 30);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(360, 80);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 30);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(360, 130);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(75, 30);
            btnLoad.TabIndex = 3;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(460, 30);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(300, 191);
            listBox1.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 300);
            Controls.Add(listBox1);
            Controls.Add(btnLoad);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(txtContent);
            Name = "Form1";
            Text = "MemoApp";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtContent;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnLoad;
        private ListBox listBox1;
    }
}
