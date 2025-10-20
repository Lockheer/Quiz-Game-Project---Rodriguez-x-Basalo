using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Quiz_Game_Project
{
    public partial class Form1 : Form
    {
        //Variables
        int correctAnswer;
        int questionNumber = 1;
        int score;
        int percentage;
        int totalQuestions;

        int seconds = 0;
        
        public Form1()
        {
            InitializeComponent();
            
            askQuestions(questionNumber);

            totalQuestions = 20;

        }

        private void checkAnswerEvent(object sender, EventArgs e) //CLICK EVENT
        {        
            var senderObject = (Button)sender;   
            int buttonTag = Convert.ToInt32(senderObject.Tag);
        
            if (buttonTag == correctAnswer)
            {
                score++;
            }
            if (questionNumber == totalQuestions)
            {
                //Getting the Percentage
                
                this.Hide();
              
                percentage = (int)Math.Round((double)(score * 100) / totalQuestions);

                MessageBox.Show ("Congratulations! \n You have answered " + score + " questions correctly. \n Your total percentage is " + percentage + "%", "Quiz Ended", MessageBoxButtons.OK, MessageBoxIcon.Information);
                /*("Quiz Ended" + "Congratulations!" + " " + Environment.NewLine +
                    "You have answered " + score + " questions correctly." + Environment.NewLine + 
                    "Your total percentage is " + percentage + "%" + Environment.NewLine)*/

                score = 0;
                questionNumber = 0;
                askQuestions(questionNumber);       
            }
            questionNumber++;
            askQuestions(questionNumber);         
        }

        private void askQuestions(int qnum) //QUESTIONS
        {
            seconds = 10;
            countdownTimer.Start();
      
            switch (qnum) //questions
            {
                case 1:
                    pictureBox1.Image = Properties.Resources.Nelson_facts2_min;

                    lblQuestion.Text = "He is an Admiral who was known as a Naval Hero during the Napoleonic Wars.";

                    button1.Text = "George Washington";
                    button2.Text = "Horatio Nelson";
                    button3.Text = "Kent Lagunay";
                    button4.Text = "Carolus Rex";

                    correctAnswer = 2; //tag

                    break;

                case 2:
                    pictureBox1.Image = Properties.Resources.Bismarck_Otto_Von;

                    lblQuestion.Text = "He is known as the Great Unifier of Germany and was considered to be their best chancellor.";

                    button1.Text = "George Washington";
                    button2.Text = "Kyle Orbiso";
                    button3.Text = "Adolf Hitler";
                    button4.Text = "Otto Von Bismarck";

                    correctAnswer = 4;

                    break;

                case 3:
                    pictureBox1.Image = Properties.Resources.friedrich;

                    lblQuestion.Text = "Because of him, Prussia greatly expanded its territorities \n and he earned himself the nickname, FRIEDRICH DER GROSSE";

                    button1.Text = "Adolf Hitler";
                    button2.Text = "Kaiser Wilhelm";
                    button3.Text = "Frederick II";
                    button4.Text = "Carolus Rex";

                    correctAnswer = 3;

                    break;

                case 4:
                    pictureBox1.Image = Properties.Resources.Bismarck;

                    lblQuestion.Text = "A warship from the Kriegsmarine and considered to be the Terror of the Seas during WW2";

                    button1.Text = "HMS Hood";
                    button2.Text = "SN Sovetskaya Belorussiya";
                    button3.Text = "RN Vittorio Veneto";
                    button4.Text = "KMS Bismarck";

                    correctAnswer = 4;

                    break;

                case 5:
                    pictureBox1.Image = Properties.Resources.Togo;

                    lblQuestion.Text = "An Admiral of the Imperial Japanese Navy and one of Japan's greatest naval hero.";

                    button1.Text = "Keiji Maeda";
                    button2.Text = "Togo Heihachiro";
                    button3.Text = "Nobunaga Oda";
                    button4.Text = "Mitsuhide Akechi";

                    correctAnswer = 2;

                    break;

                case 6:
                    pictureBox1.Image = Properties.Resources.Question;

                    lblQuestion.Text = "What is the Capital City of Sweden?";

                    button1.Text = "Stockholm";
                    button2.Text = "Manila";
                    button3.Text = "Tokyo";
                    button4.Text = "Ohio";

                    correctAnswer = 1;

                    break;

                case 7:
                    pictureBox1.Image = Properties.Resources.Question;

                    lblQuestion.Text = "Who made this program?";

                    button1.Text = "Kyle and Kent Lester";
                    button2.Text = "Raul Vincent and Danica";
                    button3.Text = "Jaycell Jayme and Lalyn";
                    button4.Text = "John Gilbert and Joey Jay";

                    correctAnswer = 2;

                    break;

                case 8:
                    pictureBox1.Image = Properties.Resources.Question;

                    lblQuestion.Text = "Who is our current teacher in this particular subject?";

                    button1.Text = "Sir Glipa";
                    button2.Text = "Sir Jay";
                    button3.Text = "Sir Nialal";
                    button4.Text = "Sir Base";

                    correctAnswer = 4;

                    break;

                case 9:
                    pictureBox1.Image = Properties.Resources.Franz_Ferdinand;

                    lblQuestion.Text = "An Austrian Archduke whose death triggered the first World War.";

                    button1.Text = "Kaiser Wilhelm";
                    button2.Text = "Franz Ferdinand";
                    button3.Text = "Leonardo Da Vinci";
                    button4.Text = "Adolf Hitler";

                    correctAnswer = 2;

                    break;

                case 10:
                    pictureBox1.Image = Properties.Resources.napoleon_on_st_bernhard;

                    lblQuestion.Text = "Guess the name of the person above.";

                    button1.Text = "Julius Caesar";
                    button2.Text = "Nero";
                    button3.Text = "George Washington";
                    button4.Text = "Napoleon Bonaparte";

                    correctAnswer = 4;

                    break;

                case 11:
                    pictureBox1.Image = Properties.Resources.Jose_Rizal_full;

                    lblQuestion.Text = "What is the full name of Dr. Jose Rizal?";

                    button1.Text = "Jose Rodriguez";
                    button2.Text = "Jose Potassium Realonda";
                    button3.Text = "Jose Protasio Rizal Mercado Y Alonso Realonda";
                    button4.Text = "Jose Mercedez Benz";

                    correctAnswer = 3;

                    break;

                case 12:
                    pictureBox1.Image = Properties.Resources.Question;

                    lblQuestion.Text = "What year did Magellan arrived in the Philippines?";

                    button1.Text = "1912";
                    button2.Text = "1521";
                    button3.Text = "1603";
                    button4.Text = "1567";

                    correctAnswer = 2;

                    break;

                case 13:
                    pictureBox1.Image = Properties.Resources.Titanic;

                    lblQuestion.Text = "What ship class does the Titanic belong to?";

                    button1.Text = "Bismarck Class";
                    button2.Text = "Titanic Class";
                    button3.Text = "Kaiser Class";
                    button4.Text = "Olympic Class";

                    correctAnswer = 4;

                    break;

                case 14:
                    pictureBox1.Image = Properties.Resources.Romanov;

                    lblQuestion.Text = "Guess the family from the picture above.";

                    button1.Text = "Rodriguez Family";
                    button2.Text = "Lagunay Family";
                    button3.Text = "Romanov Family";
                    button4.Text = "Madrigal Family";

                    correctAnswer = 3;

                    break;

                case 15:
                    pictureBox1.Image = Properties.Resources.Rasputin;

                    lblQuestion.Text = "Guess the name of the person above.";

                    button1.Text = "Kyle Orbiso";
                    button2.Text = "Kentsu";
                    button3.Text = "Rasputin";
                    button4.Text = "Sir Nialal";

                    correctAnswer = 3;

                    break;


                case 16:
                    pictureBox1.Image = Properties.Resources._1639323788684;

                    lblQuestion.Text = "What group do these people belong to?";

                    button1.Text = "The Kentsu Kult";
                    button2.Text = "Illuminati";
                    button3.Text = "Kakampinks";
                    button4.Text = "Uniteam";

                    correctAnswer = 1;

                    break;


                case 17:
                    pictureBox1.Image = Properties.Resources.me;

                    lblQuestion.Text = "Guess the name of the person above.";

                    button1.Text = "Kyle Orbiso";
                    button2.Text = "Kent Lester Lagunay";
                    button3.Text = "Raul Vincent Rodriguez";
                    button4.Text = "Sir Nialal";

                    correctAnswer = 3;

                    break;

                case 18:
                    pictureBox1.Image = Properties.Resources.Hitler;

                    lblQuestion.Text = "Guess the name of the person above.";

                    button1.Text = "Adolf Hitler";
                    button2.Text = "Kent Lester Lagunay";
                    button3.Text = "Charlie Chaplin";
                    button4.Text = "Joey Jay Generalao";

                    correctAnswer = 1;

                    break;

                case 19:
                    pictureBox1.Image = Properties.Resources.fantasy_nature_tree_scenery_digital_art_4k_wallpaper_3840x2160_uhdpaper_com_599_0_b;

                    lblQuestion.Text = "Guess the genre of the photo above.";

                    button1.Text = "Fantasy";
                    button2.Text = "Horror";
                    button3.Text = "Sci-Fi";
                    button4.Text = "Vintage";

                    correctAnswer = 1;

                    break;

                case 20:
                    pictureBox1.Image = Properties.Resources.wl_op_1s;

                    lblQuestion.Text = "Who created this artwork?";

                    button1.Text = "Sakimi-chan";
                    button2.Text = "Kentsu";
                    button3.Text = "Wlop";
                    button4.Text = "Senchou";

                    correctAnswer = 3;
                    
                    break;           
            }        

        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Are you sure?", "Proceed with caution", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            countdownTimer.Stop();

            if (dialogResult == DialogResult.Yes)
            {
                countdownTimer.Stop();
                this.Close();
            }
            else if (dialogResult == DialogResult.No)
            {
                return;
            }
        }

        private void countdownTimer_Tick(object sender, EventArgs e)
        {
            lblScreenTimer.Text = seconds--.ToString();
            if (seconds < 0)
            {
                countdownTimer.Stop();
                this.Hide();
                MessageBox.Show("Time has elapsed", "Times up!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            
        }
    }
}
