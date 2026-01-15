using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Student_3_O_form
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
            this.AutoScroll = true;
            this.MaximizeBox = false;//having a uniform sizing in order for a proper orientation of components
            checkBox1.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_TWO);
            checkBox2.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_TWO);
            checkBox3.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_TWO);
            checkBox4.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_TWO);
            textBox1.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_TWO);
            dateTimePicker1.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_TWO);
            button1.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_TWO);
            richTextBox1.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_TWO);
            //loading/reading saved(written data into the form feilds)
            richTextBox1.Text = ProcessFields.getData("Form2_resolution");
            checkBox1.Checked = ProcessFields.getBool("Form2_cb1");
            checkBox2.Checked = ProcessFields.getBool("Form2_cb2");
            checkBox3.Checked = ProcessFields.getBool("Form2_cb3");
            checkBox4.Checked = ProcessFields.getBool("Form2_cb4");

            textBox1.Text = ProcessFields.getData("Form2_signature");
            try
            {
                dateTimePicker1.Value = DateTime.Parse(ProcessFields.getData("Form2_dateTimePicker"));
            }
            catch (Exception)
            {
                dateTimePicker1.Value = DateTime.Now;

            }

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            RecordClassStage_.nextStage();//increments the current stage.

            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Close();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            ProcessFields.setData("Form2_resolution", richTextBox1.Text);
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            ProcessFields.setData("Form2_cb1", checkBox1.Checked ? "true" : "false");
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            ProcessFields.setData("Form2_cb2", checkBox2.Checked ? "true" : "false");
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            ProcessFields.setData("Form2_cb3", checkBox3.Checked ? "true" : "false");
        }
        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            ProcessFields.setData("Form2_cb4", checkBox4.Checked ? "true" : "false");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ProcessFields.setData("Form2_signature", textBox1.Text);
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            ProcessFields.setData("Form2_dateTimePicker", dateTimePicker1.Value.ToString());
        }

    }
}
