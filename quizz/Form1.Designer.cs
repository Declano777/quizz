namespace quizz
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.answer1 = new System.Windows.Forms.Button();
            this.questionLable = new System.Windows.Forms.Label();
            this.answer2 = new System.Windows.Forms.Button();
            this.answer3 = new System.Windows.Forms.Button();
            this.answer4 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.questionTimmer = new System.Windows.Forms.Timer(this.components);
            this.quizzTimmer = new System.Windows.Forms.Timer(this.components);
            this.startButton = new System.Windows.Forms.Button();
            this.quizzTimeLable = new System.Windows.Forms.Label();
            this.questioTimeLable = new System.Windows.Forms.Label();
            this.restartButton = new System.Windows.Forms.Button();
            this.backLable = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // answer1
            // 
            this.answer1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.answer1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.answer1.Location = new System.Drawing.Point(226, 141);
            this.answer1.Name = "answer1";
            this.answer1.Size = new System.Drawing.Size(167, 133);
            this.answer1.TabIndex = 0;
            this.answer1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.answer1.UseVisualStyleBackColor = true;
            this.answer1.Visible = false;
            this.answer1.Click += new System.EventHandler(this.answer1_Click);
            // 
            // questionLable
            // 
            this.questionLable.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.questionLable.Location = new System.Drawing.Point(89, 92);
            this.questionLable.Name = "questionLable";
            this.questionLable.Size = new System.Drawing.Size(767, 46);
            this.questionLable.TabIndex = 1;
            this.questionLable.Text = "Aswer as fast as posible";
            this.questionLable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // answer2
            // 
            this.answer2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.answer2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.answer2.Location = new System.Drawing.Point(544, 141);
            this.answer2.Name = "answer2";
            this.answer2.Size = new System.Drawing.Size(167, 133);
            this.answer2.TabIndex = 2;
            this.answer2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.answer2.UseVisualStyleBackColor = true;
            this.answer2.Visible = false;
            this.answer2.Click += new System.EventHandler(this.answer2_Click);
            // 
            // answer3
            // 
            this.answer3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.answer3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.answer3.Location = new System.Drawing.Point(226, 280);
            this.answer3.Name = "answer3";
            this.answer3.Size = new System.Drawing.Size(167, 133);
            this.answer3.TabIndex = 3;
            this.answer3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.answer3.UseVisualStyleBackColor = true;
            this.answer3.Visible = false;
            this.answer3.Click += new System.EventHandler(this.answer3_Click);
            // 
            // answer4
            // 
            this.answer4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.answer4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.answer4.Location = new System.Drawing.Point(544, 280);
            this.answer4.Name = "answer4";
            this.answer4.Size = new System.Drawing.Size(167, 133);
            this.answer4.TabIndex = 4;
            this.answer4.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.answer4.UseVisualStyleBackColor = true;
            this.answer4.Visible = false;
            this.answer4.Click += new System.EventHandler(this.answer4_Click);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(115, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(719, 73);
            this.label2.TabIndex = 5;
            this.label2.Text = "F1 Quizz";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // questionTimmer
            // 
            this.questionTimmer.Interval = 80;
            this.questionTimmer.Tick += new System.EventHandler(this.questionTimmer_Tick);
            // 
            // quizzTimmer
            // 
            this.quizzTimmer.Interval = 80;
            this.quizzTimmer.Tick += new System.EventHandler(this.quizzTimmer_Tick);
            // 
            // startButton
            // 
            this.startButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.startButton.Location = new System.Drawing.Point(383, 220);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(167, 133);
            this.startButton.TabIndex = 6;
            this.startButton.Text = "Start";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            // 
            // quizzTimeLable
            // 
            this.quizzTimeLable.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.quizzTimeLable.Location = new System.Drawing.Point(12, 220);
            this.quizzTimeLable.Name = "quizzTimeLable";
            this.quizzTimeLable.Size = new System.Drawing.Size(181, 96);
            this.quizzTimeLable.TabIndex = 7;
            this.quizzTimeLable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // questioTimeLable
            // 
            this.questioTimeLable.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.questioTimeLable.Location = new System.Drawing.Point(717, 220);
            this.questioTimeLable.Name = "questioTimeLable";
            this.questioTimeLable.Size = new System.Drawing.Size(181, 96);
            this.questioTimeLable.TabIndex = 8;
            this.questioTimeLable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // restartButton
            // 
            this.restartButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.restartButton.Location = new System.Drawing.Point(383, 220);
            this.restartButton.Name = "restartButton";
            this.restartButton.Size = new System.Drawing.Size(167, 133);
            this.restartButton.TabIndex = 9;
            this.restartButton.Text = "restart";
            this.restartButton.UseVisualStyleBackColor = true;
            this.restartButton.Visible = false;
            this.restartButton.Click += new System.EventHandler(this.restartButton_Click);
            // 
            // backLable
            // 
            this.backLable.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backLable.Location = new System.Drawing.Point(0, 0);
            this.backLable.Name = "backLable";
            this.backLable.Size = new System.Drawing.Size(928, 520);
            this.backLable.TabIndex = 10;
            this.backLable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(925, 516);
            this.Controls.Add(this.restartButton);
            this.Controls.Add(this.questioTimeLable);
            this.Controls.Add(this.quizzTimeLable);
            this.Controls.Add(this.startButton);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.answer4);
            this.Controls.Add(this.answer3);
            this.Controls.Add(this.answer2);
            this.Controls.Add(this.questionLable);
            this.Controls.Add(this.answer1);
            this.Controls.Add(this.backLable);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button answer1;
        private System.Windows.Forms.Label questionLable;
        private System.Windows.Forms.Button answer2;
        private System.Windows.Forms.Button answer3;
        private System.Windows.Forms.Button answer4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Timer questionTimmer;
        private System.Windows.Forms.Timer quizzTimmer;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Label quizzTimeLable;
        private System.Windows.Forms.Label questioTimeLable;
        private System.Windows.Forms.Button restartButton;
        private System.Windows.Forms.Label backLable;
    }
}

