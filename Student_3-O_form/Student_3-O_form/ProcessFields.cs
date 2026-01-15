using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

/**
 * This class loads and saves the various fields used in 
 * different forms 
 * 
 */
namespace Student_3_O_form
{
    
    public static class ProcessFields
    {   
        //only set path when we load data
        //initially our path is set to null, until a file is selected
        //that helps ensure a nice flow of control
        private static string path = null;//We dont need any form to set path
        
        private static Dictionary<string, string> dataFields = new Dictionary<string, string>();
        //two methods: accessors and mutators, they would be the wrapper 
        //methods for accessing and updating this dictionary and maps

        //It has two params, key and value
        /**
         * 
         * key would be the text label/ form and the data would be our
         * data entered by the user in the subsequent textbox.
         * */
        public static void setData(string key, string data)
        {
            //think of map/dictionary as an array then the key is 
            //the hypothetical index and data is the actual data
            //dataFields.Add(key,data);
            dataFields[key] = data;
            saveData();//every single time an update occurs , I save data
            //this made time consumption too much windows cant handle 
            //nvm this wasnt the issue it was not closing the create function
        }
        public static string getData(string key)
        {
            //Checks if the data key exists before returning 
            if(!dataFields.ContainsKey(key))
                return "";
            return dataFields[key];
        }
        //here when we  get the data, circling back to how we stored, we stored this as string
        //so if its checked it will return either "true" or "false" and for that reason 
        //bool.Parse works like a charm as it converts and expects the same from the string 
        //first time it runs getData will be an empty string 
        //so in order to catch the exception and default to false 
        //use a try catch block
        public static bool getBool(string key)
        {
            try 
            {
                return bool .Parse(getData(key));
            }
            catch
            {
                return false; 
            }
        }

        /**
         * I have two more methods for this class 
         * read our dictionary from the file and save the data to the file 
         */
        public static void saveData()
        {
            //we create a for loop, and the for loop iterates over 
            //the key value pair on the dictionary
            //using an enhanced 
            //were iterating over all of the keyvalue pairs in the 
            //dictionary
            string temp = "";//this holds the string values of key and data until the data is saved
            foreach (KeyValuePair<string, string> entry in dataFields)
            {
                //flattening/mapping our data out
                byte[] t = Encoding.UTF8.GetBytes(entry.Value);
                temp += entry.Key + "\t" + Convert.ToBase64String(t) + "\n" ;
               // temp += entry.Key + "\t" + entry.Value + "\n";
            }
            //after the loops done iterating we call the save method to write it
            //to a file
            writeFile(path,temp);
            //This will iterate thru the dictionary and write it to our 
            //specified file path that the user chose when file was created
            //in a well formatted mannor.

        }
        public static void loadData(string filepath)
        {
            path = filepath;//Whenever we call the loadData method, we set the path to disired location
            dataFields.Clear();//That'll clear any data that is or might have been there and load it properly every single time it loads
            string lines = readFile(path);//stores all of the lines of text in the file 
            string[] tempArray =lines.Split('\n');                //now we have an array that stores every single line as an array
            foreach (string line in tempArray)
            {
                //in an off chance where the user has multiple tabs
                int index = line.IndexOf("\t");
                if (index < 0)
                {
                    continue;
                }
                string key = line.Substring(0, index);
                string value = line.Substring(index + 1);
                byte[] t = Convert.FromBase64String(value);
                value = Encoding.UTF8.GetString(t);

                //dataFields.Add(key, value);
                dataFields[key] = value;

            }
        }
        /**
         * Write file method, made static as it will be reused across the program multiple
         * times, 
         * writeFile takes two params path and data, first one describes path to write 
         * second one is the data being written
         **/


        /**
         * If the file doesn't exist we get the path to the directory, 
         * and create all those directories.
         * I did this becuase it ensures that all the folders that lead 
         * to our data file exists.In an off chance of unexpected deletion of files
         * 
         */

        public static void writeFile(string path, string data)
        {
            //Gets skipped if file exists
            if (!File.Exists(path))
            {
                string dirName = Path.GetDirectoryName(path);
                Directory.CreateDirectory(dirName);
                File.Create(path).Close();
            }
            /**
             * The way the data will be written using base64 encoding
             * beacuse it helps in safe and efficient handling of data 
             * for text based environments.
             * also primarily it, helps with ASCII characters, keeps the text
             * string readable across platforms, languages and system,
             * hence here if the user tries to enter special characters 
             * like enter it identifies and ignores it 
             */
            try
            {
                using (StreamWriter writer = new StreamWriter(path, false))
                {
                    writer.Write(data);
                    writer.Flush();
                    writer.Close();
                }
            }
            catch (IOException e)
            {
                MessageBox.Show(e.Message + e.StackTrace);
                // if another process is using the file we can't write to it
                // so do nothing this time and wait for other process to stop using it
            }
        }
        //
        public static string readFile(string path)
        {
            if (!File.Exists(path))
            {
                return "";
            }
            using (StreamReader reader = new StreamReader(path))
            {
                return reader.ReadToEnd();
            }
        }

        internal static bool isLoaded()
        { 
            return path != null;
        }

        internal static string getPath()
        {
            return path;
        }
    }
}
