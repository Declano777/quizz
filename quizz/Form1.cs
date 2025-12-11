/*
Declan O'Neill
Make your own quizz
11,25,2025
*/

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;
using System.Net.Http.Headers; // Enables SoundPlayer for playing audio

namespace quizz
{
    public partial class Form1 : Form
    {
        SoundPlayer incorrect = new SoundPlayer(Properties.Resources.incorrect);
        SoundPlayer correct = new SoundPlayer(Properties.Resources.correct);
        int currentQuestion = 0;
        double totalTime = 0;
        double questionTime = 7;
        int score = 0;
        public Form1()
        {
       
            InitializeComponent();
        }

        private void answer1_Click(object sender, EventArgs e)
        {
            if (currentQuestion == 1 || currentQuestion == 5)
            {
                correct.Play();
                backLable.BackColor = Color.Green;
                score = score + 1;
            }
            else
            {
                incorrect.Play();
                backLable.BackColor = Color.Red;
            }
            nextQuestion();
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            startButton.Visible = false;
            currentQuestion = 1;
            quizzTimmer.Start();
            questionTimmer.Start();
            questionLable.Text = "who was the 2021 F1 World champion";
            answer1.Visible = true;
            answer1.Image = Properties.Resources.dududud;
            answer2.Visible = true;
            answer2.Image = Properties.Resources.lewis;
            answer3.Visible = true;
            answer3.Image = Properties.Resources.alonso;
            answer4.Visible = true;
            answer4.Image = Properties.Resources.lat;
            answer1.Text = "Max Verstapen";
            answer2.Text = "Lewis Hamilton";
            answer3.Text = "Fernando Alonso";
            answer4.Text = "Nicolas Latifi";

        }

        private void answer2_Click(object sender, EventArgs e)
        {
            if (currentQuestion == 3)
            {
                correct.Play();
                backLable.BackColor = Color.Green;
                score = score + 1;

            }
            else
            {
                incorrect.Play();
                backLable.BackColor = Color.Red;
            }
            nextQuestion();
        }

        private void answer3_Click(object sender, EventArgs e)
        {
            if (currentQuestion == 4)
            {
                correct.Play();
                backLable.BackColor = Color.Green;
                score = score + 1;

            }
            else
            {
                incorrect.Play();
                backLable.BackColor = Color.Red;
            }
            nextQuestion();

        }

        private void answer4_Click(object sender, EventArgs e)
        {
            if (currentQuestion == 2)
            {
                correct.Play();
                backLable.BackColor = Color.Green;
                score = score + 1;

            }
            else
            {
                incorrect.Play();
                backLable.BackColor = Color.Red;
            }
            nextQuestion();

        }

        private void quizzTimmer_Tick(object sender, EventArgs e)
        {
            totalTime = totalTime + 0.10;
            quizzTimeLable.Text = totalTime.ToString("F2");
        }

        private void questionTimmer_Tick(object sender, EventArgs e)
        {
            questionTime = questionTime - 0.10;
            questioTimeLable.Text = questionTime.ToString("F2");
            if (questionTime <= 0)
            {
                BackColor = Color.Red;
                Refresh();
              //  Thread.Sleep(1000);
                BackColor = Color.White;
                nextQuestion();
            }

        }

        private void nextQuestion()
        {
            backLable.Refresh();
            answer1.Refresh();
            answer2.Refresh();
            answer3.Refresh();
            answer4.Refresh();
            Thread.Sleep(1000);

            currentQuestion = currentQuestion + 1;
            questionTime = 7;

            backLable.BackColor = Color.White;
            answer1.BackColor = Color.White;
            answer2.BackColor = Color.White;
            answer3.BackColor = Color.White;
            answer4.BackColor = Color.White;


            if (currentQuestion == 2)
            {
                answer1.ForeColor = Color.White;
                answer2.ForeColor = Color.White;
                answer3.ForeColor = Color.White;
                answer4.ForeColor = Color.Black;

                answer1.Image = Properties.Resources.mclaren_f1;
                answer2.Image = Properties.Resources.ferrari;
                answer3.Image = Properties.Resources.mercedes_f1;
                answer4.Image = Properties.Resources.dududud;

                questionLable.Text = "who was second in the 2023 F1 Constructoes championschip";

                answer1.Text = "Mclaren";
                answer2.Text = "ferrari";
                answer3.Text = "Mercedes";
                answer4.Text = "Max Verstapen";
            }
            else if (currentQuestion == 3)
            {
                answer4.ForeColor = Color.White;
                answer3.ForeColor = Color.Black;
                answer2.ForeColor = Color.Black;


                answer1.Image = Properties.Resources.nando;
                answer2.Image = Properties.Resources.pasytry;
                answer3.Image = Properties.Resources.dududud;
                answer4.Image = Properties.Resources.lanse;
                questionLable.Text = "Who will win the 2025 F1 Drivers Championship";

                answer1.Text = "Lando Noris";
                answer2.Text = "Oscar Pastry";
                answer3.Text = "Max Verstapen";
                answer4.Text = "Lanc Stroll";

            }
            else if (currentQuestion == 4)
            {
                answer1.ForeColor = Color.Black;
                answer3.ForeColor = Color.White;
                answer2.ForeColor = Color.White;

                answer1.Image = Properties.Resources.cultard;
                answer2.Image = Properties.Resources.kimi;
                answer3.Image = Properties.Resources.shue;
                answer4.Image = Properties.Resources.alonso;
                questionLable.Text = "Who was the 2002 F1 Drivers Champion";

                answer1.Text = "David Coulthard";
                answer2.Text = "Kimi Räikkönen";
                answer3.Text = "Michael Schumacher";
                answer4.Text = "Fernando Alonso";

            }
            else if (currentQuestion == 5)
            {


                answer1.Image = Properties.Resources.lewis;
                answer2.Image = Properties.Resources.shue;
                answer3.Image = Properties.Resources.lanse;
                answer4.Image = Properties.Resources.fia;
                questionLable.Text = "Who is the GOAT of F1";

                answer1.Text = "Lewis Hamilton";
                answer2.Text = "Michael Schumacher";
                answer3.Text = "lanc stroll";
                answer4.Text = "";



            }
            else
            {
                questionTimmer.Stop();
                quizzTimmer.Stop();
                answer1.Visible = false;
                answer2.Visible = false;
                answer3.Visible = false;
                answer4.Visible = false;
                questionLable.Text = "you got " + score + "/5 in " + totalTime.ToString("F2");
                restartButton.Visible = true;

            }
        }

        private void restartButton_Click(object sender, EventArgs e)
        {
            restartButton.Visible = false;
            startButton.Visible = true;
            questionLable.Text = "Answer as fast as posible";
            quizzTimeLable.Text = "";
            questioTimeLable.Text = "";
            currentQuestion = 0;
            totalTime = 0;
            questionTime = 10;
            score = 0;
        }
    }
}
