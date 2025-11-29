namespace lab10
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dataGridViewX0;
        private System.Windows.Forms.DataGridView dataGridViewX;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelEps;
        private System.Windows.Forms.Label labelKMax;
        private System.Windows.Forms.TextBox textBoxEps;
        private System.Windows.Forms.TextBox textBoxKMax;
        private System.Windows.Forms.Button buttonSolve;
        private System.Windows.Forms.Label labelIter;
        private System.Windows.Forms.TextBox textBoxIter;

        /// <summary>
        /// Очищення ресурсів
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, згенерований конструктором форм Windows

        private void InitializeComponent()
        {
            this.dataGridViewX0 = new System.Windows.Forms.DataGridView();
            this.dataGridViewX = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.labelEps = new System.Windows.Forms.Label();
            this.labelKMax = new System.Windows.Forms.Label();
            this.textBoxEps = new System.Windows.Forms.TextBox();
            this.textBoxKMax = new System.Windows.Forms.TextBox();
            this.buttonSolve = new System.Windows.Forms.Button();
            this.labelIter = new System.Windows.Forms.Label();
            this.textBoxIter = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewX0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewX)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewX0
            // 
            this.dataGridViewX0.AllowUserToAddRows = false;
            this.dataGridViewX0.AllowUserToDeleteRows = false;
            this.dataGridViewX0.AllowUserToResizeColumns = false;
            this.dataGridViewX0.AllowUserToResizeRows = false;
            this.dataGridViewX0.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewX0.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewX0.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewX0.ColumnHeadersVisible = false;
            this.dataGridViewX0.GridColor = System.Drawing.Color.OldLace;
            this.dataGridViewX0.Location = new System.Drawing.Point(24, 56);
            this.dataGridViewX0.Name = "dataGridViewX0";
            this.dataGridViewX0.RowHeadersVisible = false;
            this.dataGridViewX0.RowHeadersWidth = 60;
            this.dataGridViewX0.RowTemplate.Height = 24;
            this.dataGridViewX0.Size = new System.Drawing.Size(230, 230);
            this.dataGridViewX0.TabIndex = 0;
            // 
            // dataGridViewX
            // 
            this.dataGridViewX.AllowUserToAddRows = false;
            this.dataGridViewX.AllowUserToDeleteRows = false;
            this.dataGridViewX.AllowUserToResizeColumns = false;
            this.dataGridViewX.AllowUserToResizeRows = false;
            this.dataGridViewX.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewX.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewX.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewX.ColumnHeadersVisible = false;
            this.dataGridViewX.GridColor = System.Drawing.Color.OldLace;
            this.dataGridViewX.Location = new System.Drawing.Point(366, 56);
            this.dataGridViewX.Name = "dataGridViewX";
            this.dataGridViewX.RowHeadersVisible = false;
            this.dataGridViewX.RowHeadersWidth = 60;
            this.dataGridViewX.RowTemplate.Height = 24;
            this.dataGridViewX.Size = new System.Drawing.Size(233, 230);
            this.dataGridViewX.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Monoid", 7.8F);
            this.label1.Location = new System.Drawing.Point(21, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(183, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "Початковий вектор X₀";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Monoid", 7.8F);
            this.label2.Location = new System.Drawing.Point(363, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(260, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "Розв\'язок X* (метод Ньютона)";
            // 
            // labelEps
            // 
            this.labelEps.AutoSize = true;
            this.labelEps.Font = new System.Drawing.Font("Monoid", 7.8F);
            this.labelEps.Location = new System.Drawing.Point(12, 328);
            this.labelEps.Name = "labelEps";
            this.labelEps.Size = new System.Drawing.Size(107, 17);
            this.labelEps.TabIndex = 4;
            this.labelEps.Text = "Точність ε:";
            // 
            // labelKMax
            // 
            this.labelKMax.AutoSize = true;
            this.labelKMax.Font = new System.Drawing.Font("Monoid", 7.8F);
            this.labelKMax.Location = new System.Drawing.Point(12, 365);
            this.labelKMax.Name = "labelKMax";
            this.labelKMax.Size = new System.Drawing.Size(242, 17);
            this.labelKMax.TabIndex = 5;
            this.labelKMax.Text = "Макс. к-сть ітерацій Kmax:";
            // 
            // textBoxEps
            // 
            this.textBoxEps.Font = new System.Drawing.Font("Monoid", 7.8F);
            this.textBoxEps.Location = new System.Drawing.Point(260, 320);
            this.textBoxEps.Name = "textBoxEps";
            this.textBoxEps.Size = new System.Drawing.Size(159, 25);
            this.textBoxEps.TabIndex = 2;
            // 
            // textBoxKMax
            // 
            this.textBoxKMax.Font = new System.Drawing.Font("Monoid", 7.8F);
            this.textBoxKMax.Location = new System.Drawing.Point(260, 357);
            this.textBoxKMax.Name = "textBoxKMax";
            this.textBoxKMax.Size = new System.Drawing.Size(159, 25);
            this.textBoxKMax.TabIndex = 3;
            // 
            // buttonSolve
            // 
            this.buttonSolve.BackColor = System.Drawing.Color.PaleVioletRed;
            this.buttonSolve.Font = new System.Drawing.Font("Monoid", 7.8F);
            this.buttonSolve.Location = new System.Drawing.Point(473, 342);
            this.buttonSolve.Name = "buttonSolve";
            this.buttonSolve.Size = new System.Drawing.Size(159, 53);
            this.buttonSolve.TabIndex = 4;
            this.buttonSolve.Text = "Розв\'язати";
            this.buttonSolve.UseVisualStyleBackColor = false;
            this.buttonSolve.Click += new System.EventHandler(this.buttonSolve_Click);
            // 
            // labelIter
            // 
            this.labelIter.AutoSize = true;
            this.labelIter.Font = new System.Drawing.Font("Monoid", 7.8F);
            this.labelIter.Location = new System.Drawing.Point(21, 407);
            this.labelIter.Name = "labelIter";
            this.labelIter.Size = new System.Drawing.Size(197, 17);
            this.labelIter.TabIndex = 9;
            this.labelIter.Text = "Кількість ітерацій N:";
            // 
            // textBoxIter
            // 
            this.textBoxIter.Font = new System.Drawing.Font("Monoid", 7.8F);
            this.textBoxIter.Location = new System.Drawing.Point(260, 399);
            this.textBoxIter.Name = "textBoxIter";
            this.textBoxIter.ReadOnly = true;
            this.textBoxIter.Size = new System.Drawing.Size(159, 25);
            this.textBoxIter.TabIndex = 10;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LavenderBlush;
            this.ClientSize = new System.Drawing.Size(723, 462);
            this.Controls.Add(this.textBoxIter);
            this.Controls.Add(this.labelIter);
            this.Controls.Add(this.buttonSolve);
            this.Controls.Add(this.textBoxKMax);
            this.Controls.Add(this.textBoxEps);
            this.Controls.Add(this.labelKMax);
            this.Controls.Add(this.labelEps);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridViewX);
            this.Controls.Add(this.dataGridViewX0);
            this.Name = "Form1";
            this.Text = "Метод Ньютона для СНР";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewX0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewX)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}
