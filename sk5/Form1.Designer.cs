namespace sk5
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
            this.left = new System.Windows.Forms.Button();
            this.Right = new System.Windows.Forms.Button();
            this.userControlName1 = new sk5.FolderforModel.UserControlName();
            this.userControlName2 = new sk5.FolderforModel.UserControlName();
            this.SuspendLayout();
            // 
            // left
            // 
            this.left.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.left.Location = new System.Drawing.Point(-1, 156);
            this.left.Name = "left";
            this.left.Size = new System.Drawing.Size(44, 63);
            this.left.TabIndex = 0;
            this.left.Text = "<";
            this.left.UseVisualStyleBackColor = true;
            this.left.Click += new System.EventHandler(this.left_Click);
            // 
            // Right
            // 
            this.Right.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Right.Location = new System.Drawing.Point(933, 156);
            this.Right.Name = "Right";
            this.Right.Size = new System.Drawing.Size(41, 63);
            this.Right.TabIndex = 1; 
            this.Right.Text = ">";
            this.Right.UseVisualStyleBackColor = true;
            this.Right.Click += new System.EventHandler(this.Right_Click);
            // 
            // userControlName1
            // 
            this.userControlName1.AutoSize = true;
            this.userControlName1.Location = new System.Drawing.Point(67, 11);
            this.userControlName1.Name = "userControlName1";
            this.userControlName1.Size = new System.Drawing.Size(412, 441);
            this.userControlName1.TabIndex = 2;
            this.userControlName1.Load += new System.EventHandler(this.userControlName1_Load);
            // 
            // userControlName2
            // 
            this.userControlName2.Location = new System.Drawing.Point(485, 11);
            this.userControlName2.Name = "userControlName2";
            this.userControlName2.Size = new System.Drawing.Size(428, 444);
            this.userControlName2.TabIndex = 3;
            this.userControlName2.Load += new System.EventHandler(this.userControlName2_Load);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1127, 467);
            this.Controls.Add(this.userControlName2);
            this.Controls.Add(this.userControlName1);
            this.Controls.Add(this.Right);
            this.Controls.Add(this.left);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button left;
        private System.Windows.Forms.Button Right;
        private FolderforModel.UserControlName userControlName1;
        private FolderforModel.UserControlName userControlName2;
    }
}

