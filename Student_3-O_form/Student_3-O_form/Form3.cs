using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Student_3_O_form
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            int stage=RecordClassStage_.getStage();

            button1.Enabled = ProcessFields.isLoaded(); 
            button5.Enabled = (stage >= RecordClassStage_.STUDENTFORM_TWO);
            button2.Enabled = (stage >= RecordClassStage_.INSTRUCTOR_FORM);
            button3.Enabled = (stage >= RecordClassStage_.CHAIR_FORM);
            button4.Enabled = (stage >= RecordClassStage_.DEAN_FORM);
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ProcessFields.isLoaded() == false)
            {
                return;
            }
            Form1 form1 = new Form1(); 
            form1.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
            this.Hide();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7(); 
            form7.Show();   
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }
        //StreamWriter sWrite = new StreamWriter($"C:\\Users\\T00743614\\OneDrive - Thompson Rivers University\\Programming Methods Project\\Student_3-O_form\\.txt");
        //String OutLine =
        private void button8_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "txt files (*.txt)| *.txt|All files(*.*)|*.*";
            openFileDialog1.ShowDialog(this);
            /**
             * 2 ways to acess a var.   1.Statically , 2.Instance of that class 
             * here we referenced a static variable that is instantaited to have name
             * of file created, though this voilates the principle of encapsulation.
             * but it easier to implement, but it's less pain in the butt, and saves
             * memory .
             */
            try
            {
                string path = new FileInfo(openFileDialog1.FileName).FullName;
                
                ProcessFields.loadData(path);
                Form1 form1 = new Form1();
                form1.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

        }

        private void button7_Click(object sender, EventArgs e)
        {
            
            saveFileDialog1.Filter = "txt files (*.txt)| *.txt|All files(*.*)|*.*"  ;
            saveFileDialog1.ShowDialog(this);
            /**
             * 2 ways to acess a var.   1.Statically , 2.Instance of that class 
             * here we referenced a static variable that is instantaited to have name
             * of file created, though this voilates the principle of encapsulation.
             * but it easier to implement, but it's less pain in the butt, and saves
             * memory .
             */
            try
            {
                string path = new FileInfo(saveFileDialog1.FileName).FullName;
                 
                ProcessFields.loadData(path);
                Form1 form1 = new Form1();
                form1.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }
    }
}
