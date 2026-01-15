using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; 

namespace Student_3_O_form

    
{
    public partial class Form1 : Form
    {
       
       /**
        * Here we all the textboxes will be enabled only if the current class stage
        * is equalt to the one that user is currently present on, in case if they 
        * visited more that once every editable component is read only/immutable.
        */
        public Form1()
        {
            InitializeComponent();
            this.AutoScroll = true;

            //sets to read only if user returns to a previous stage
            textBox1.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_ONE);
            textBox2.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_ONE);
            textBox3.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_ONE);
            textBox4.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_ONE);
            textBox5.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_ONE);
            textBox6.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_ONE);
            textBox7.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_ONE);
            textBox8.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_ONE);
            richTextBox1.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_ONE);
            radioButton1.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_ONE);
            radioButton2.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_ONE);
            radioButton3.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_ONE);
            dateTimePicker1.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_ONE);
            //only enabled when the current satge is the stage user is on
            button1.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_ONE);

            //loading/reading saved(written data into the form feilds)
            textBox1.Text = ProcessFields.getData("Form1_studentName");
            textBox2.Text = ProcessFields.getData("Form1_studentID");
            textBox4.Text = ProcessFields.getData("Form1_CourseTitle");
            textBox3.Text = ProcessFields.getData("Form1_courseNumber");
            textBox5.Text = ProcessFields.getData("Form1_studentEmail");
            textBox6.Text = ProcessFields.getData("Form1_studentPhone");
            textBox7.Text = ProcessFields.getData("Form1_instructorName");
            textBox8.Text = ProcessFields.getData("Form1_courseYear");
            
             
            radioButton1.Checked = ProcessFields.getBool(("Form1_rb1"));
            radioButton2.Checked = ProcessFields.getBool(("Form1_rb2"));
            radioButton3.Checked = ProcessFields.getBool(("Form1_rb3"));

            richTextBox1.Text = ProcessFields.getData("Form1_summary");
            //In an off chance if the date isnt valid we put the current date time
            try
            {

                dateTimePicker1.Value = DateTime.Parse(ProcessFields.getData("Form1_dateTimePicker"));
            }
            catch (Exception)
            {
                dateTimePicker1.Value = DateTime.Now;
            }


        }
       
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        

        private void label6_Click(object sender, EventArgs e)
        {

        }
         

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ProcessFields.setData("Form1_studentName", textBox1.Text);
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            ProcessFields.setData("Form1_studentID", textBox2.Text);
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        { 
            ProcessFields.setData("Form1_CourseTitle", textBox4.Text);
        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            ProcessFields.setData("Form1_courseNumber", textBox3.Text);
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            ProcessFields.setData("Form1_studentEmail", textBox5.Text);
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            ProcessFields.setData("Form1_studentPhone", textBox6.Text);
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            ProcessFields.setData("Form1_instructorName", textBox7.Text);   
        }
        private void textBox8_TextChanged(object sender, EventArgs e)
        {
            ProcessFields.setData("Form1_courseYear", textBox8.Text);
        }





        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            //here it is tricky to store and retrieve values for radio buttons 
            //hence we convert bool values to string and cast them back to bool
            //upon loading and displaying,
            //if radio button 1 is checked we use conditional statements to convert it 
            //to a string based on the result.
            ProcessFields.setData("Form1_rb1", radioButton1.Checked ? "true" : "false");
        }
        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            ProcessFields.setData("Form1_rb2", radioButton2.Checked ? "true" : "false");
        }
        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            ProcessFields.setData("Form1_rb3", radioButton3.Checked ? "true" : "false");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            // the line below will take whatever the date time value is and converet it to string. 
            ProcessFields.setData("Form1_dateTimePicker", dateTimePicker1.Value.ToString());
        }
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            ProcessFields.setData("Form1_summary", richTextBox1.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if(String.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Student Name cannot be  Empty");
                return;
            }
            if (String.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("Student ID cannot be  Empty");
                return;
            }
            if (String.IsNullOrEmpty(textBox3.Text))
            {
                MessageBox.Show("Course Title cannot be  Empty");
                return;
            }
            if (String.IsNullOrEmpty(textBox4.Text))
            {
                MessageBox.Show("Course Number cannot be  Empty");
                return;
            }
            if (String.IsNullOrEmpty(textBox5.Text))
            {
                MessageBox.Show("Student Email cannot be  Empty");
                return;
            }
            if (String.IsNullOrEmpty(textBox6.Text))
            {
                MessageBox.Show("Student phone cannot be  Empty");
                return;
            }
            if (String.IsNullOrEmpty(textBox7.Text))
            {
                MessageBox.Show("Instructor Name cannot be  Empty");
                return;
            }
            if (radioButton1.Checked == false && radioButton2.Checked == false && radioButton3.Checked == false)
            {
                MessageBox.Show("Student Name cannot be  Empty");
                return;
            }
            if (String.IsNullOrEmpty(textBox8.Text))
            {
                MessageBox.Show("Course Year cannot be  Empty");
                return;
            }
            if (String.IsNullOrEmpty(richTextBox1.Text))
            {
                MessageBox.Show("Summary of appeal cannot be  Empty");
                return;
            }
            
            //you only wanna advance to next stage if the current stage is the current form
            if ((RecordClassStage_.getStage() == RecordClassStage_.STUDENTFORM_ONE))
            {
                RecordClassStage_.nextStage();//increments the current stage.
                //ProcessFields.saveData();
            }


            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
           
            Form3 form3 = new Form3();
            form3.Show();
            this.Close();
        }
    }

 }

