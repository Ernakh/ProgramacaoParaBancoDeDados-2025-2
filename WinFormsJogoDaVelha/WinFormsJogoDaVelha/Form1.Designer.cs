namespace WinFormsJogoDaVelha
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            btnRecomecar = new Button();
            label1 = new Label();
            lblVez = new Label();
            lblJogadas = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(160, 114);
            button1.Name = "button1";
            button1.Size = new Size(74, 49);
            button1.TabIndex = 0;
            button1.UseVisualStyleBackColor = true;
            button1.Click += ClickBotoes;
            // 
            // button2
            // 
            button2.Location = new Point(240, 114);
            button2.Name = "button2";
            button2.Size = new Size(77, 49);
            button2.TabIndex = 1;
            button2.UseVisualStyleBackColor = true;
            button2.Click += ClickBotoes;
            // 
            // button3
            // 
            button3.Location = new Point(323, 114);
            button3.Name = "button3";
            button3.Size = new Size(77, 49);
            button3.TabIndex = 2;
            button3.UseVisualStyleBackColor = true;
            button3.Click += ClickBotoes;
            // 
            // button4
            // 
            button4.Location = new Point(323, 169);
            button4.Name = "button4";
            button4.Size = new Size(77, 49);
            button4.TabIndex = 5;
            button4.UseVisualStyleBackColor = true;
            button4.Click += ClickBotoes;
            // 
            // button5
            // 
            button5.Location = new Point(240, 169);
            button5.Name = "button5";
            button5.Size = new Size(77, 49);
            button5.TabIndex = 4;
            button5.UseVisualStyleBackColor = true;
            button5.Click += ClickBotoes;
            // 
            // button6
            // 
            button6.Location = new Point(160, 169);
            button6.Name = "button6";
            button6.Size = new Size(74, 49);
            button6.TabIndex = 3;
            button6.UseVisualStyleBackColor = true;
            button6.Click += ClickBotoes;
            // 
            // button7
            // 
            button7.Location = new Point(323, 224);
            button7.Name = "button7";
            button7.Size = new Size(77, 49);
            button7.TabIndex = 8;
            button7.UseVisualStyleBackColor = true;
            button7.Click += ClickBotoes;
            // 
            // button8
            // 
            button8.Location = new Point(240, 224);
            button8.Name = "button8";
            button8.Size = new Size(77, 49);
            button8.TabIndex = 7;
            button8.UseVisualStyleBackColor = true;
            button8.Click += ClickBotoes;
            // 
            // button9
            // 
            button9.Location = new Point(160, 224);
            button9.Name = "button9";
            button9.Size = new Size(74, 49);
            button9.TabIndex = 6;
            button9.UseVisualStyleBackColor = true;
            button9.Click += ClickBotoes;
            // 
            // btnRecomecar
            // 
            btnRecomecar.Location = new Point(12, 12);
            btnRecomecar.Name = "btnRecomecar";
            btnRecomecar.Size = new Size(75, 23);
            btnRecomecar.TabIndex = 9;
            btnRecomecar.Text = "Recomeçar";
            btnRecomecar.UseVisualStyleBackColor = true;
            btnRecomecar.Click += btnRecomecar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold);
            label1.Location = new Point(160, 41);
            label1.Name = "label1";
            label1.Size = new Size(72, 40);
            label1.TabIndex = 10;
            label1.Text = "Vez:";
            // 
            // lblVez
            // 
            lblVez.AutoSize = true;
            lblVez.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold);
            lblVez.Location = new Point(238, 41);
            lblVez.Name = "lblVez";
            lblVez.Size = new Size(39, 40);
            lblVez.TabIndex = 11;
            lblVez.Text = "O";
            // 
            // lblJogadas
            // 
            lblJogadas.AutoSize = true;
            lblJogadas.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold);
            lblJogadas.Location = new Point(600, 54);
            lblJogadas.Name = "lblJogadas";
            lblJogadas.Size = new Size(34, 40);
            lblJogadas.TabIndex = 13;
            lblJogadas.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold);
            label3.Location = new Point(457, 54);
            label3.Name = "label3";
            label3.Size = new Size(137, 40);
            label3.TabIndex = 12;
            label3.Text = "Jogadas:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblJogadas);
            Controls.Add(label3);
            Controls.Add(lblVez);
            Controls.Add(label1);
            Controls.Add(btnRecomecar);
            Controls.Add(button7);
            Controls.Add(button8);
            Controls.Add(button9);
            Controls.Add(button4);
            Controls.Add(button5);
            Controls.Add(button6);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button btnRecomecar;
        private Label label1;
        private Label lblVez;
        private Label lblJogadas;
        private Label label3;
    }
}
