namespace FitnesProje
{
    partial class VerilerForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblSonEklenenUye = new System.Windows.Forms.Label();
            this.lblToplamUye = new System.Windows.Forms.Label();
            this.lblSilinenUye = new System.Windows.Forms.Label();
            this.pnlLists = new System.Windows.Forms.Panel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.dgvOdemeler = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgvSilinen = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgvEklenen = new System.Windows.Forms.DataGridView();
            this.button4 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.pnlLists.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdemeler)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSilinen)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEklenen)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.lblSonEklenenUye);
            this.panel1.Controls.Add(this.lblToplamUye);
            this.panel1.Controls.Add(this.lblSilinenUye);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1357, 119);
            this.panel1.TabIndex = 0;
            // 
            // lblSonEklenenUye
            // 
            this.lblSonEklenenUye.AutoSize = true;
            this.lblSonEklenenUye.Location = new System.Drawing.Point(1005, 19);
            this.lblSonEklenenUye.Name = "lblSonEklenenUye";
            this.lblSonEklenenUye.Size = new System.Drawing.Size(152, 16);
            this.lblSonEklenenUye.TabIndex = 2;
            this.lblSonEklenenUye.Text = "Son Eklenen Üye sayısı:";
            // 
            // lblToplamUye
            // 
            this.lblToplamUye.AutoSize = true;
            this.lblToplamUye.Location = new System.Drawing.Point(40, 19);
            this.lblToplamUye.Name = "lblToplamUye";
            this.lblToplamUye.Size = new System.Drawing.Size(128, 16);
            this.lblToplamUye.TabIndex = 0;
            this.lblToplamUye.Text = "Toplam Üye Sayısı :";
            // 
            // lblSilinenUye
            // 
            this.lblSilinenUye.AutoSize = true;
            this.lblSilinenUye.Location = new System.Drawing.Point(525, 19);
            this.lblSilinenUye.Name = "lblSilinenUye";
            this.lblSilinenUye.Size = new System.Drawing.Size(140, 16);
            this.lblSilinenUye.TabIndex = 1;
            this.lblSilinenUye.Text = "Son Silinen Üye sayısı";
            // 
            // pnlLists
            // 
            this.pnlLists.Controls.Add(this.groupBox3);
            this.pnlLists.Controls.Add(this.groupBox2);
            this.pnlLists.Controls.Add(this.groupBox1);
            this.pnlLists.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLists.Location = new System.Drawing.Point(0, 119);
            this.pnlLists.Name = "pnlLists";
            this.pnlLists.Size = new System.Drawing.Size(708, 556);
            this.pnlLists.TabIndex = 1;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.dgvOdemeler);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox3.Location = new System.Drawing.Point(0, 360);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(708, 180);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Son Ödemeler";
            // 
            // dgvOdemeler
            // 
            this.dgvOdemeler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOdemeler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOdemeler.Location = new System.Drawing.Point(3, 18);
            this.dgvOdemeler.Name = "dgvOdemeler";
            this.dgvOdemeler.RowHeadersWidth = 51;
            this.dgvOdemeler.RowTemplate.Height = 24;
            this.dgvOdemeler.Size = new System.Drawing.Size(702, 159);
            this.dgvOdemeler.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgvSilinen);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox2.Location = new System.Drawing.Point(0, 180);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(708, 180);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Son Silinen Üyeler";
            // 
            // dgvSilinen
            // 
            this.dgvSilinen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSilinen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSilinen.Location = new System.Drawing.Point(3, 18);
            this.dgvSilinen.Name = "dgvSilinen";
            this.dgvSilinen.RowHeadersWidth = 51;
            this.dgvSilinen.RowTemplate.Height = 24;
            this.dgvSilinen.Size = new System.Drawing.Size(702, 159);
            this.dgvSilinen.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvEklenen);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(708, 180);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Son Eklenen Üyeler";
            // 
            // dgvEklenen
            // 
            this.dgvEklenen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEklenen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEklenen.Location = new System.Drawing.Point(3, 18);
            this.dgvEklenen.Name = "dgvEklenen";
            this.dgvEklenen.RowHeadersWidth = 51;
            this.dgvEklenen.RowTemplate.Height = 24;
            this.dgvEklenen.Size = new System.Drawing.Size(702, 159);
            this.dgvEklenen.TabIndex = 0;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.Crimson;
            this.button4.FlatAppearance.BorderSize = 0;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button4.ForeColor = System.Drawing.Color.White;
            this.button4.Location = new System.Drawing.Point(805, 387);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(128, 55);
            this.button4.TabIndex = 42;
            this.button4.Text = "Geri";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // VerilerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1357, 675);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.pnlLists);
            this.Controls.Add(this.panel1);
            this.Name = "VerilerForm";
            this.Text = "VerilerForm";
            this.Load += new System.EventHandler(this.VerilerForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlLists.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdemeler)).EndInit();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSilinen)).EndInit();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEklenen)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblSonEklenenUye;
        private System.Windows.Forms.Label lblSilinenUye;
        private System.Windows.Forms.Label lblToplamUye;
        private System.Windows.Forms.Panel pnlLists;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvEklenen;
        private System.Windows.Forms.DataGridView dgvOdemeler;
        private System.Windows.Forms.DataGridView dgvSilinen;
        private System.Windows.Forms.Button button4;
    }
}