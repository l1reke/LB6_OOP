namespace oop6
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
            label1 = new Label();
            label2 = new Label();
            txtHours = new TextBox();
            txtMinutes = new TextBox();
            btnCalculate = new Button();
            lblResult = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 20);
            label1.Name = "label1";
            label1.Size = new Size(60, 20);
            label1.TabIndex = 0;
            label1.Text = "Години";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 60);
            label2.Name = "label2";
            label2.Size = new Size(70, 20);
            label2.TabIndex = 1;
            label2.Text = "Хвилини";
            // 
            // txtHours
            // 
            txtHours.Location = new Point(79, 20);
            txtHours.Name = "txtHours";
            txtHours.Size = new Size(125, 27);
            txtHours.TabIndex = 2;
            // 
            // txtMinutes
            // 
            txtMinutes.Location = new Point(79, 57);
            txtMinutes.Name = "txtMinutes";
            txtMinutes.Size = new Size(125, 27);
            txtMinutes.TabIndex = 3;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(79, 90);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(125, 29);
            btnCalculate.TabIndex = 4;
            btnCalculate.Text = "Тисни";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(252, 45);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(75, 20);
            lblResult.TabIndex = 5;
            lblResult.Text = "Результат";
            lblResult.Click += lblResult_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(btnCalculate);
            Controls.Add(txtMinutes);
            Controls.Add(txtHours);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtHours;
        private TextBox txtMinutes;
        private Button btnCalculate;
        private Label lblResult;
    }
}
