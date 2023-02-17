using System.Text;
using System.Linq;
using System.Text.RegularExpressions;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Reflection.Emit;
using System.Globalization;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Reflection;


namespace M.ActiveBarPositioning
{
    public partial class Form1 : Form
    {

        readonly System.Windows.Forms.Timer myTimer = new System.Windows.Forms.Timer();
        private int tickCounter;

        public Form1()
        {
            // Develop - BU Soft ROGIERS - Daan Verhoost
            // Latest revision: 2023.02.16

            this.SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.DoubleBuffer,
            true);


            InitializeComponent();

            // Using a timer to automatically start the analysis of bar positions
            myTimer.Interval = (int)TimeSpan.FromSeconds(5).TotalMilliseconds;  // Setting timer to XX seconds

            // Settings visibility of green bars to OFF - only activate in condition futher below
            GreenBar1.Visible = false;
            GreenBar2.Visible = false;
            GreenBar3.Visible = false;
            GreenBar4.Visible = false;
            GreenBar5.Visible = false;
            GreenBar6.Visible = false;
            GreenBar7.Visible = false;
            GreenBar8.Visible = false;
            GreenBar9.Visible = false;
            GreenBar10.Visible = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Use code to check if APC/A or APC/A is empty, the WAIT to exectue the timer






            TimerForMyClock.Start();    // only used for digital clock
            MyTimer();      // Used to restart method after XX seconds
            // RunBarReading();
        }

        public void RefreshButton_Click(object sender, EventArgs e)
        {
            myTimer.Enabled = false;
            MyTimer();  // Restarting the timer
        }

        public void MyTimer()
        {
            tickCounter = -1;    // This resets the counter to '0'
            myTimer.Tick += StartMethodTimer;
            //CycleCounter.Text = "(Re)started!";
            myTimer.Enabled = true;
        }

        private void StartMethodTimer(object sender, EventArgs e)
        {
            RunBarReading();
            tickCounter++;
            //CycleCounter.Text = "R: " + tickCounter;
        }

        public void RunBarReading()
        {
            string APCFolder = @"C:\Program Files\SCM Group\Maestro Active\CoreConfiguration\apc\";
            if (!Directory.Exists(APCFolder)) throw new ArgumentException("GEEN GELDIGE FILE OF MAP GEVONDEN!");
            string APCFolderA = @"C:\Program Files\SCM Group\Maestro Active\CoreConfiguration\apc\a\";
            if (!Directory.Exists(APCFolderA)) throw new ArgumentException("GEEN GELDIGE FILE OF MAP GEVONDEN!");
            string APCFolderD = @"C:\Program Files\SCM Group\Maestro Active\CoreConfiguration\apc\d\";
            if (!Directory.Exists(APCFolderD)) throw new ArgumentException("GEEN GELDIGE FILE OF MAP GEVONDEN!");

            string FileExtension = "*.v**p";    // Setting file extension with wildcard to also search ".v00p", ".v01p", ".v02p", ".v03p", ... [when Mixx files are used]


            // Settings visibility of green bars to OFF - only activate in condition futher below
            GreenBar1.Visible = false;
            GreenBar2.Visible = false;
            GreenBar3.Visible = false;
            GreenBar4.Visible = false;
            GreenBar5.Visible = false;
            GreenBar6.Visible = false;
            GreenBar7.Visible = false;
            GreenBar8.Visible = false;
            GreenBar9.Visible = false;
            GreenBar10.Visible = false;


            // Get all latest files "*.v**p" from APC and SUBFOLDERS
            listBox2.Items.Clear();
            string[] FilesWithCorrectExtension = Directory.GetFiles(APCFolder, FileExtension, SearchOption.AllDirectories);
            //CODE BELOW IS ONLY TO SHOW IN TEXTBOX - CAN BE HIDDEN
            List<string> ff = new List<string>(FilesWithCorrectExtension);
            for (int i = 0; i < ff.Count; i++)
            {
                listBox2.Items.Add(ff[i]);
            }


            // After filtering, search for the last written file and give the first result back
            var selector = from i in FilesWithCorrectExtension
                           orderby new FileInfo(i).LastWriteTime descending
                           select i;
            var FilteredSelector = selector.FirstOrDefault();
            FullFilePath.Text = FilteredSelector;


            // On top of program, only visualize the FILENAME and not the full path APC-A else it's folder APC-D
            string ProgramNameA;
            if (FilteredSelector.Contains(APCFolderA) == true)  //Check the lastwrite file for name, and split the filepath from that
            {
                string SearchOnlyName = APCFolderA;
                string codeA = FilteredSelector.Substring(FilteredSelector.IndexOf(SearchOnlyName) + SearchOnlyName.Length);
                int indexA = codeA.IndexOf(".");    // Split - cut [".v00p"] the file extension name
                ProgramNameA = codeA.Substring(0, indexA); 
                TextboxProgrammaNaam.Text = ProgramNameA;
            }
            else
            {
                string ProgramNameD;
                string SearchOnlyName = APCFolderD;
                string codeD = FilteredSelector.Substring(FilteredSelector.IndexOf(SearchOnlyName) + SearchOnlyName.Length);
                int indexD = codeD.IndexOf(".");
                ProgramNameD = codeD.Substring(0, indexD); 
                TextboxProgrammaNaam.Text = ProgramNameD;
            }
            

            // Reading bar positioning          
            string St = File.ReadAllText(FilteredSelector);

            string NoBarPosition = "----";
            string FaultyBarPosition = "9999";

            // Bar 1
            string FinalPosB1;
            if (St.Contains("X1=") == true)
            {
                string toBeSearched1 = "X1=";   // Searching for starting string and then execute the substring splitting on "." symbol to only retain numbers after the decimal point
                string code1 = St.Substring(St.IndexOf(toBeSearched1) + toBeSearched1.Length);
                int index1 = code1.IndexOf(".");    // Split - cut the info after decimal point
                FinalPosB1 = code1.Substring(0, index1); ValueB1.Text = FinalPosB1;
                if (FinalPosB1 == FaultyBarPosition) ValueB1.Text = NoBarPosition;     // MaestroActive only writes value if vacuum cup is positioned on a bar, else it writes value 9999.900 - confusing for operator, so print "----"
                // listBox1.Items.Add("X1= " + FinalPosB1);     //If exists, add the position to the list view - line by line
            }
            else
            { ValueB1.Text = NoBarPosition; }   // If String DOES NOT contain the searched value, print "---"

            // Bar 2
            string FinalPosB2;
            if (St.Contains("X2") == true)
            {
                string toBeSearched2 = "X2=";
                string code2 = St.Substring(St.IndexOf(toBeSearched2) + toBeSearched2.Length);
                int index2 = code2.IndexOf(".");
                FinalPosB2 = code2.Substring(0, index2); ValueB2.Text = FinalPosB2;
                if (FinalPosB2 == FaultyBarPosition) ValueB2.Text = NoBarPosition;
            }
            else
            { ValueB2.Text = NoBarPosition; }

            // Bar 3
            string FinalPosB3;
            if (St.Contains("X3") == true)
            {
                string toBeSearched3 = "X3=";
                string code3 = St.Substring(St.IndexOf(toBeSearched3) + toBeSearched3.Length);
                int index3 = code3.IndexOf(".");
                FinalPosB3 = code3.Substring(0, index3); ValueB3.Text = FinalPosB3;
                if (FinalPosB3 == FaultyBarPosition) ValueB3.Text = NoBarPosition;
            }
            else
            { ValueB3.Text = NoBarPosition; }

            // Bar 4
            string FinalPosB4;
            if (St.Contains("X4") == true)
            {
                string toBeSearched4 = "X4=";
                string code4 = St.Substring(St.IndexOf(toBeSearched4) + toBeSearched4.Length);
                int index4 = code4.IndexOf(".");
                FinalPosB4 = code4.Substring(0, index4); ValueB4.Text = FinalPosB4;
                if (FinalPosB4 == FaultyBarPosition) ValueB4.Text = NoBarPosition;
            }
            else
            { ValueB4.Text = NoBarPosition; }

            // Bar 5
            string FinalPosB5;
            if (St.Contains("X5") == true)
            {
                string toBeSearched5 = "X5=";
                string code5 = St.Substring(St.IndexOf(toBeSearched5) + toBeSearched5.Length);
                int index5 = code5.IndexOf(".");
                FinalPosB5 = code5.Substring(0, index5); ValueB5.Text = FinalPosB5;
                if (FinalPosB5 == FaultyBarPosition) ValueB5.Text = NoBarPosition;
            }
            else
            { ValueB5.Text = NoBarPosition; }

            // Bar 6
            string FinalPosB6;
            if (St.Contains("X6") == true)
            {
                string toBeSearched6 = "X6=";
                string code6 = St.Substring(St.IndexOf(toBeSearched6) + toBeSearched6.Length);
                int index6 = code6.IndexOf(".");
                FinalPosB6 = code6.Substring(0, index6); ValueB6.Text = FinalPosB6;
                if (FinalPosB6 == FaultyBarPosition) ValueB6.Text = NoBarPosition;
            }
            else
            { ValueB6.Text = NoBarPosition; }

            // Bar 7
            string FinalPosB7;
            if (St.Contains("X7") == true)
            {
                string toBeSearched7 = "X7=";
                string code7 = St.Substring(St.IndexOf(toBeSearched7) + toBeSearched7.Length);
                int index7 = code7.IndexOf(".");
                FinalPosB7 = code7.Substring(0, index7); ValueB7.Text = FinalPosB7;
                if (FinalPosB7 == FaultyBarPosition) ValueB7.Text = NoBarPosition;
            }
            else
            { ValueB7.Text = NoBarPosition; }

            // Bar 8
            string FinalPosB8;
            if (St.Contains("X8") == true)
            {
                string toBeSearched8 = "X8=";
                string code8 = St.Substring(St.IndexOf(toBeSearched8) + toBeSearched8.Length);
                int index8 = code8.IndexOf(".");
                FinalPosB8 = code8.Substring(0, index8); ValueB8.Text = FinalPosB8;
                if (FinalPosB8 == FaultyBarPosition) ValueB8.Text = NoBarPosition;
            }
            else
            { ValueB8.Text = NoBarPosition; }

            // Bar 9
            string FinalPosB9;
            if (St.Contains("X9") == true)
            {
                string toBeSearched9 = "X9=";
                string code9 = St.Substring(St.IndexOf(toBeSearched9) + toBeSearched9.Length);
                int index9 = code9.IndexOf(".");
                FinalPosB9 = code9.Substring(0, index9); ValueB9.Text = FinalPosB9;
                if (FinalPosB9 == FaultyBarPosition) ValueB9.Text = NoBarPosition;
            }
            else
            { ValueB9.Text = NoBarPosition; }

            // Bar 10
            string FinalPosB10;
            if (St.Contains("X10") == true)
            {
                string toBeSearched10 = "X10=";
                string code10 = St.Substring(St.IndexOf(toBeSearched10) + toBeSearched10.Length);
                int index10 = code10.IndexOf(".");
                FinalPosB10 = code10.Substring(0, index10); ValueB10.Text = FinalPosB10;
                if (FinalPosB10 == FaultyBarPosition) ValueB10.Text = NoBarPosition;
            }
            else
            { ValueB10.Text = NoBarPosition; }


            // Output content of file "*.v**p" inside listbox to show in list form the bars
                    /////////////int lineNum = -1;
            listBox1.Items.Clear();
            var filelocation = File.ReadAllLines(FilteredSelector);  // Load the TXT in the listbox
            List<string> LinesInFile = new List<string>(filelocation);
            for (int i = 0; i < LinesInFile.Count; i++)
            {
                listBox1.Items.Add(LinesInFile[i].Split('.')[0]);  // Split = to only show content before '.' symbol
            }

            // Count the quantity of bars used - based on the fact if Textbox has value [is not empty or "----" or "9999"]
            int BarQty = 0;
            if ((ValueB1.Text != NoBarPosition) && (ValueB1.Text != FaultyBarPosition))
            {
                BarQty++;
                GreenBar1.Visible = true;   // If position exists, show bar in green color
            }
            if ((ValueB2.Text != NoBarPosition) && (ValueB2.Text != FaultyBarPosition))
            {
                BarQty++;
                GreenBar2.Visible = true;
            }
            if ((ValueB3.Text != NoBarPosition) && (ValueB3.Text != FaultyBarPosition))
            {
                BarQty++;
                GreenBar3.Visible = true;
            }
            if ((ValueB4.Text != NoBarPosition) && (ValueB4.Text != FaultyBarPosition))
            {
                BarQty++;
                GreenBar4.Visible = true;
            }
            if ((ValueB5.Text != NoBarPosition) && (ValueB5.Text != FaultyBarPosition))
            {
                BarQty++;
                GreenBar5.Visible = true;
            }
            if ((ValueB6.Text != NoBarPosition) && (ValueB6.Text != FaultyBarPosition))
            {
                BarQty++;
                GreenBar6.Visible = true;
            }
            if ((ValueB7.Text != NoBarPosition) && (ValueB7.Text != FaultyBarPosition))
            {
                BarQty++;
                GreenBar7.Visible = true;
            }
            if ((ValueB8.Text != NoBarPosition) && (ValueB8.Text != FaultyBarPosition))
            {
                BarQty++;
                GreenBar8.Visible = true;
            }
            if ((ValueB9.Text != NoBarPosition) && (ValueB9.Text != FaultyBarPosition))
            {
                BarQty++;
                GreenBar9.Visible = true;
            }
            if ((ValueB10.Text != NoBarPosition) && (ValueB10.Text != FaultyBarPosition))
            {
                BarQty++;
                GreenBar10.Visible = true;
            }

            // Show the total quantity of bars used
            BalkenAantal.Text = Convert.ToString(BarQty);

        }

        private void TimerForMyClock_Tick(object sender, EventArgs e)
        {
            DigitalClock.Text = DateTime.Now.ToString("T");
        }
    }
}