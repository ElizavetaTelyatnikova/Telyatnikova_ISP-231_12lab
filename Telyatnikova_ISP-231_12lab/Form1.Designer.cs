namespace Telyatnikova_ISP_231_12lab
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.clickBTN = new System.Windows.Forms.Button();
            this.resetBTN = new System.Windows.Forms.Button();
            this.timeLBL = new System.Windows.Forms.Label();
            this.clickLBL = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // clickBTN
            // 
            this.clickBTN.Image = global::Telyatnikova_ISP_231_12lab.Properties.Resources.mhrgEUUIoE1yX22fEJB6LYLVoXspnabX;
            this.clickBTN.Location = new System.Drawing.Point(39, 183);
            this.clickBTN.Name = "clickBTN";
            this.clickBTN.Size = new System.Drawing.Size(201, 200);
            this.clickBTN.TabIndex = 1;
            this.clickBTN.UseVisualStyleBackColor = true;
            this.clickBTN.Click += new System.EventHandler(this.clickBTN_Click);
            // 
            // resetBTN
            // 
            this.resetBTN.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.resetBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.resetBTN.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.resetBTN.Location = new System.Drawing.Point(338, 238);
            this.resetBTN.Name = "resetBTN";
            this.resetBTN.Size = new System.Drawing.Size(102, 90);
            this.resetBTN.TabIndex = 2;
            this.resetBTN.Text = "Reset";
            this.resetBTN.UseVisualStyleBackColor = false;
            this.resetBTN.Click += new System.EventHandler(this.resetBTN_Click);
            // 
            // timeLBL
            // 
            this.timeLBL.AutoSize = true;
            this.timeLBL.Font = new System.Drawing.Font("Bernard MT Condensed", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.timeLBL.Location = new System.Drawing.Point(33, 64);
            this.timeLBL.Name = "timeLBL";
            this.timeLBL.Size = new System.Drawing.Size(131, 31);
            this.timeLBL.TabIndex = 3;
            this.timeLBL.Text = "Время: 0";
            // 
            // clickLBL
            // 
            this.clickLBL.AutoSize = true;
            this.clickLBL.Font = new System.Drawing.Font("Bernard MT Condensed", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clickLBL.Location = new System.Drawing.Point(33, 125);
            this.clickLBL.Name = "clickLBL";
            this.clickLBL.Size = new System.Drawing.Size(162, 31);
            this.clickLBL.TabIndex = 4;
            this.clickLBL.Text = "Нажатий: 0";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(490, 403);
            this.Controls.Add(this.clickLBL);
            this.Controls.Add(this.timeLBL);
            this.Controls.Add(this.resetBTN);
            this.Controls.Add(this.clickBTN);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Кликер";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button clickBTN;
        private System.Windows.Forms.Button resetBTN;
        private System.Windows.Forms.Label timeLBL;
        private System.Windows.Forms.Label clickLBL;
        private System.Windows.Forms.Timer timer1;
    }
}

