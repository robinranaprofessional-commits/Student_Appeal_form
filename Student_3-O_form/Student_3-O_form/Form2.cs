using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Student_3_O_form
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            richTextBox1.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.INSTRUCTOR_FORM);
            button1.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.INSTRUCTOR_FORM);

            //loading data
            richTextBox1.Text = ProcessFields.getData("Form3_Instructor");
        }
      
        private void button1_Click_1(object sender, EventArgs e)
        {
            RecordClassStage_.nextStage();
            Form3 form3 = new Form3();
            form3.Show(); 
            this.Hide();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            ProcessFields.setData("Form3_Instructor", richTextBox1.Text);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Close();
        }
    }
}
