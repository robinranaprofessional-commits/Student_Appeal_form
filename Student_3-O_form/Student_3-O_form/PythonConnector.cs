using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_3_O_form
{
    public static class PythonConnector
    {
        public static string search(string word)
        {
            //string script = "C:\\Users\\Robin\\OneDrive - Thompson Rivers University\\Programming Methods Project\\Student_3-O_form\\Search.py";
            string script = "Search.py";
            string file = ProcessFields.getPath();
            var pstartinfo = new ProcessStartInfo();
            // path to python exe, because python is in the PATH only python is enough
            //pstartinfo.FileName = @"C:\Users\Robin\AppData\Local\Programs\Python\Python313\python.exe";
            pstartinfo.FileName = "python.exe";
            // first argument is python script
            // second argument is file to search
            // third argument is the word to look for in file
            pstartinfo.Arguments = $"\"{script}\" \"{file}\" \"{word}\"";

            // Copied from Dr. Brown's slides
            pstartinfo.UseShellExecute = false;
            pstartinfo.CreateNoWindow = true;
            pstartinfo.RedirectStandardOutput = true;
            pstartinfo.RedirectStandardError = true;

            var error = "";
            var output = "";

            using (Process process = Process.Start(pstartinfo))
            {
                error = process.StandardError.ReadToEnd();
                output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();
            }

            return output + error;

        }
    }
}
