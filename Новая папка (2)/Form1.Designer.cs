namespace LabeledTextBoxDecoratorApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.TextBox txtHeading;
        private System.Windows.Forms.Label lblValue;
        private System.Windows.Forms.TextBox txtValue;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnConsole;
        private System.Windows.Forms.Button btnVisual;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblVisualTitle;
        private System.Windows.Forms.Panel pnlVisual;
        private System.Windows.Forms.Label lblVisualHeading;
        private System.Windows.Forms.Label lblVisualValue;
        private System.Windows.Forms.Label lblOutputTitle;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.Label lblInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeading = new System.Windows.Forms.Label();
            this.txtHeading = new System.Windows.Forms.TextBox();
            this.lblValue = new System.Windows.Forms.Label();
            this.txtValue = new System.Windows.Forms.TextBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnConsole = new System.Windows.Forms.Button();
            this.btnVisual = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblVisualTitle = new System.Windows.Forms.Label();
            this.pnlVisual = new System.Windows.Forms.Panel();
            this.lblVisualHeading = new System.Windows.Forms.Label();
            this.lblVisualValue = new System.Windows.Forms.Label();
            this.lblOutputTitle = new System.Windows.Forms.Label();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.lblInfo = new System.Windows.Forms.Label();
            this.pnlVisual.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(58)))), ((int)(((byte)(78)))));
            this.lblHeading.Location = new System.Drawing.Point(32, 36);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(120, 19);
            this.lblHeading.TabIndex = 1;
            this.lblHeading.Text = "Заголовок поля";
            // 
            // txtHeading
            // 
            this.txtHeading.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtHeading.Location = new System.Drawing.Point(32, 64);
            this.txtHeading.Name = "txtHeading";
            this.txtHeading.Size = new System.Drawing.Size(390, 27);
            this.txtHeading.TabIndex = 2;
            this.txtHeading.Text = "Ваше ім\'я";
            // 
            // lblValue
            // 
            this.lblValue.AutoSize = true;
            this.lblValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(58)))), ((int)(((byte)(78)))));
            this.lblValue.Location = new System.Drawing.Point(32, 116);
            this.lblValue.Name = "lblValue";
            this.lblValue.Size = new System.Drawing.Size(145, 19);
            this.lblValue.TabIndex = 3;
            this.lblValue.Text = "Текст для введення";
            // 
            // txtValue
            // 
            this.txtValue.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtValue.Location = new System.Drawing.Point(32, 144);
            this.txtValue.Name = "txtValue";
            this.txtValue.Size = new System.Drawing.Size(390, 27);
            this.txtValue.TabIndex = 4;
            // 
            // btnCreate
            // 
            this.btnCreate.BackColor = System.Drawing.Color.White;
            this.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCreate.ForeColor = System.Drawing.Color.Black;
            this.btnCreate.Location = new System.Drawing.Point(32, 201);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(185, 43);
            this.btnCreate.TabIndex = 5;
            this.btnCreate.Text = "Створити поле";
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnConsole
            // 
            this.btnConsole.BackColor = System.Drawing.Color.White;
            this.btnConsole.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsole.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnConsole.ForeColor = System.Drawing.Color.Black;
            this.btnConsole.Location = new System.Drawing.Point(230, 201);
            this.btnConsole.Name = "btnConsole";
            this.btnConsole.Size = new System.Drawing.Size(192, 43);
            this.btnConsole.TabIndex = 6;
            this.btnConsole.Text = "Вивести у консоль";
            this.btnConsole.UseVisualStyleBackColor = false;
            this.btnConsole.Click += new System.EventHandler(this.btnConsole_Click);
            // 
            // btnVisual
            // 
            this.btnVisual.BackColor = System.Drawing.Color.White;
            this.btnVisual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVisual.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnVisual.ForeColor = System.Drawing.Color.Black;
            this.btnVisual.Location = new System.Drawing.Point(32, 256);
            this.btnVisual.Name = "btnVisual";
            this.btnVisual.Size = new System.Drawing.Size(185, 43);
            this.btnVisual.TabIndex = 7;
            this.btnVisual.Text = "Візуалізувати";
            this.btnVisual.UseVisualStyleBackColor = false;
            this.btnVisual.Click += new System.EventHandler(this.btnVisual_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.White;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.Black;
            this.btnClear.Location = new System.Drawing.Point(230, 256);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(192, 43);
            this.btnClear.TabIndex = 8;
            this.btnClear.Text = "Очистити";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(91)))), ((int)(((byte)(112)))));
            this.lblStatus.Location = new System.Drawing.Point(32, 316);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(390, 42);
            this.lblStatus.TabIndex = 9;
            this.lblStatus.Text = "Спочатку створіть поле введення";
            // 
            // lblVisualTitle
            // 
            this.lblVisualTitle.AutoSize = true;
            this.lblVisualTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblVisualTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(58)))), ((int)(((byte)(78)))));
            this.lblVisualTitle.Location = new System.Drawing.Point(475, 36);
            this.lblVisualTitle.Name = "lblVisualTitle";
            this.lblVisualTitle.Size = new System.Drawing.Size(184, 19);
            this.lblVisualTitle.TabIndex = 10;
            this.lblVisualTitle.Text = "Візуальне відображення";
            // 
            // pnlVisual
            // 
            this.pnlVisual.BackColor = System.Drawing.Color.White;
            this.pnlVisual.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlVisual.Controls.Add(this.lblVisualHeading);
            this.pnlVisual.Controls.Add(this.lblVisualValue);
            this.pnlVisual.Location = new System.Drawing.Point(475, 64);
            this.pnlVisual.Name = "pnlVisual";
            this.pnlVisual.Size = new System.Drawing.Size(395, 180);
            this.pnlVisual.TabIndex = 11;
            // 
            // lblVisualHeading
            // 
            this.lblVisualHeading.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblVisualHeading.ForeColor = System.Drawing.Color.Black;
            this.lblVisualHeading.Location = new System.Drawing.Point(22, 28);
            this.lblVisualHeading.Name = "lblVisualHeading";
            this.lblVisualHeading.Size = new System.Drawing.Size(345, 28);
            this.lblVisualHeading.TabIndex = 0;
            this.lblVisualHeading.Text = "Заголовок поля з\'явиться тут";
            // 
            // lblVisualValue
            // 
            this.lblVisualValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblVisualValue.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblVisualValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.lblVisualValue.Location = new System.Drawing.Point(22, 68);
            this.lblVisualValue.Name = "lblVisualValue";
            this.lblVisualValue.Padding = new System.Windows.Forms.Padding(9);
            this.lblVisualValue.Size = new System.Drawing.Size(345, 65);
            this.lblVisualValue.TabIndex = 1;
            this.lblVisualValue.Text = "Введений текст з\'явиться тут";
            // 
            // lblOutputTitle
            // 
            this.lblOutputTitle.AutoSize = true;
            this.lblOutputTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOutputTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(58)))), ((int)(((byte)(78)))));
            this.lblOutputTitle.Location = new System.Drawing.Point(475, 271);
            this.lblOutputTitle.Name = "lblOutputTitle";
            this.lblOutputTitle.Size = new System.Drawing.Size(222, 19);
            this.lblOutputTitle.TabIndex = 12;
            this.lblOutputTitle.Text = "Результат роботи декораторів";
            // 
            // txtOutput
            // 
            this.txtOutput.BackColor = System.Drawing.Color.White;
            this.txtOutput.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtOutput.Location = new System.Drawing.Point(475, 299);
            this.txtOutput.Multiline = true;
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.ReadOnly = true;
            this.txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtOutput.Size = new System.Drawing.Size(395, 190);
            this.txtOutput.TabIndex = 13;
            // 
            // lblInfo
            // 
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(105)))), ((int)(((byte)(124)))));
            this.lblInfo.Location = new System.Drawing.Point(32, 406);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(390, 75);
            this.lblInfo.TabIndex = 14;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(920, 620);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.txtOutput);
            this.Controls.Add(this.lblOutputTitle);
            this.Controls.Add(this.pnlVisual);
            this.Controls.Add(this.lblVisualTitle);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnVisual);
            this.Controls.Add(this.btnConsole);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.txtValue);
            this.Controls.Add(this.lblValue);
            this.Controls.Add(this.txtHeading);
            this.Controls.Add(this.lblHeading);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(850, 650);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " Декоратор";
            this.pnlVisual.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
