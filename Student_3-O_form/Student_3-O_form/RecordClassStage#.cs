using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Student_3_O_form
{
    public class RecordClassStage_
    {
        /**
         * ways of approaching this record class
         * 1. This class keeps a track of what stage is user currently* On.
         *    -Its test cases. what if theres no stage user had accessed
         *    -If the form is completed
         * 2. Automatically, updates the file from edit to read only
         *    -When the button in each respective form is clicked
         * 3. This allows us to enable user to navigate 
         *    -To and from the admin page
         *    -Open edit/read the froms if completed
         *    -Opens buttons if a new form
         **/
        public const int STUDENTFORM_ONE = 0;
        public const int STUDENTFORM_TWO = 1;
        public const int INSTRUCTOR_FORM = 2;
        public const int CHAIR_FORM = 3;
        public const int DEAN_FORM = 4;


        public static int getStage()
        {
            //Stores the value of dictionary key returend into a
            //temp variable.
            string temp = ProcessFields.getData("stage");
            try
            {
                return int.Parse(temp);
            }
            catch (Exception excp)
            {
                return STUDENTFORM_ONE;//if no stage has been stored we go to default
            }
            

        }
        public static void nextStage()
        {
            
            int stage = getStage();
            stage += 1;
            ProcessFields.setData("stage", "" + stage);
        }




        ToolBarButtonClickEventArgs buttonClick;

    }
}
