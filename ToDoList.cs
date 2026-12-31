using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using To_Do_List.Properties;

namespace To_Do_List
{
    public partial class ToDoList : Form
    {
        public ToDoList()
        {
            InitializeComponent();
        }
        class Task
        {
            public byte NumCompleted=0;
            public byte NumTasks=0;
        }
        Task task=new Task();
        public void UpdateTask()
        {
           task. NumCompleted=(byte)checkedListBox1.CheckedItems.Count;
            task.NumTasks = (byte)checkedListBox1.Items.Count;

            lbTaskCompleted.Text = task.NumCompleted.ToString();
            lbNumberTask.Text = task.NumTasks.ToString();
            int Progress;
            if(task.NumTasks == 0)
             Progress = 0;
            else
             { Progress = (task.NumCompleted * 100) / task.NumTasks; }
            lbProgress.Text =(Progress).ToString()+" %";
            progressBar1.Value=Progress;

        }
        private void button1_Click(object sender, EventArgs e)
        {
            if(txtAdd.Text!="")
            {
                checkedListBox1.Items.Add(txtAdd.Text);
            }
            UpdateTask();



        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                checkedListBox1.SetItemChecked(i, true);
            }
           
        }

        private void UnCheckAll_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                checkedListBox1.SetItemChecked(i, false);
            }
           
        }

        private void DeleteLastTask_Click(object sender, EventArgs e)
        {
            checkedListBox1.Items.RemoveAt(checkedListBox1.Items.Count - 1);

            UpdateTask();

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void checkedListBox1_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            BeginInvoke(new Action(UpdateTask)) ;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            checkedListBox1 .Items.Clear();
            UpdateTask();
        }
    }
}
