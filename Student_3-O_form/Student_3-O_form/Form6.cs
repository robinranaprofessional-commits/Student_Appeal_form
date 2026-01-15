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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
            textBox1.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.DEAN_FORM);
            richTextBox1.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.DEAN_FORM);
            button1.Enabled = (RecordClassStage_.getStage() == RecordClassStage_.DEAN_FORM);
            textBox3.Enabled = false; 

            //loading data
            textBox1.Text = ProcessFields.getData("Form5_deanName");
            richTextBox1.Text = ProcessFields.getData("Form5_resolution");
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            RecordClassStage_.nextStage();//increments the current stage.

            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        private void Form6_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3(); 
            form3.Show();
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ProcessFields.setData("Form5_deanName", textBox1.Text);

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            ProcessFields.setData("Form5_resolution", richTextBox1.Text);
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void button3_Click(object sender, EventArgs e)
        {
            {
                // 1. Run python with the word to search
                string output = PythonConnector.search(textBox2.Text); // textBox2 = search word

                // 2. Split into lines
                string[] lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                // 3. Create dictionary to store Form Count
                Dictionary<string, int> formCounts = new Dictionary<string, int>();

                foreach (string line in lines)
                {
                    if (!line.Contains("=")) continue;

                    string[] parts = line.Split('=');
                    string formName = parts[0];
                    int count = int.Parse(parts[1]);

                    formCounts[formName] = count;
                }

                StringBuilder sb = new StringBuilder();
                foreach (var item in formCounts)
                {
                    sb.AppendLine($"{item.Key}: {item.Value} occurrences");
                }

                // 5. Show result
                MessageBox.Show(sb.ToString(), "Search Results");
            }
        }
    }
    
}
