using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace MemoApp
{
    public partial class Form1 : Form
    {
        string filePath = "memo.txt";

        public Form1()
        {
            InitializeComponent();
        }

        // 添加
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtContent.Text))
            {
                MessageBox.Show("请输入内容");
                return;
            }

            File.AppendAllText(filePath, txtContent.Text + Environment.NewLine);
            txtContent.Clear();
            LoadData();
        }

        // 删除
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("请选择要删除的内容");
                return;
            }

            var lines = new List<string>(File.ReadAllLines(filePath));
            lines.Remove(listBox1.SelectedItem.ToString());
            File.WriteAllLines(filePath, lines);
            LoadData();
        }

        // 显示
        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        // 读取文件
        private void LoadData()
        {
            listBox1.Items.Clear();

            if (!File.Exists(filePath))
                return;

            foreach (var line in File.ReadAllLines(filePath))
            {
                listBox1.Items.Add(line);
            }
        }
    }
}

