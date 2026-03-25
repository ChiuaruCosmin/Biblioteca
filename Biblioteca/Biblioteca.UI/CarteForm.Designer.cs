
namespace Biblioteca.UI
{
    partial class CarteForm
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.txtDescriere = new System.Windows.Forms.TextBox();
            this.labelTitlu = new System.Windows.Forms.Label();
            this.labelDescriere = new System.Windows.Forms.Label();
            this.labelEditura = new System.Windows.Forms.Label();
            this.labelAutori = new System.Windows.Forms.Label();
            this.txtTitlu = new System.Windows.Forms.TextBox();
            this.labelAn = new System.Windows.Forms.Label();
            this.numAn = new System.Windows.Forms.NumericUpDown();
            this.cboEditura = new System.Windows.Forms.ComboBox();
            this.clbAutori = new System.Windows.Forms.CheckedListBox();
            this.btnSalveaza = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAn)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 75F));
            this.tableLayoutPanel1.Controls.Add(this.txtDescriere, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.labelTitlu, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.labelDescriere, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.labelEditura, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.labelAutori, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.txtTitlu, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.labelAn, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.numAn, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.cboEditura, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.clbAutori, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.btnSalveaza, 1, 5);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(10);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 6;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.75847F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.75847F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 26.48305F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.75847F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 26.48305F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.75847F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(484, 461);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // txtDescriere
            // 
            this.txtDescriere.BackColor = System.Drawing.Color.White;
            this.txtDescriere.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.txtDescriere.Location = new System.Drawing.Point(124, 111);
            this.txtDescriere.Multiline = true;
            this.txtDescriere.Name = "txtDescriere";
            this.txtDescriere.Size = new System.Drawing.Size(230, 109);
            this.txtDescriere.TabIndex = 7;
            // 
            // labelTitlu
            // 
            this.labelTitlu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelTitlu.AutoSize = true;
            this.labelTitlu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.labelTitlu.Location = new System.Drawing.Point(84, 5);
            this.labelTitlu.Margin = new System.Windows.Forms.Padding(5);
            this.labelTitlu.Name = "labelTitlu";
            this.labelTitlu.Size = new System.Drawing.Size(32, 13);
            this.labelTitlu.TabIndex = 0;
            this.labelTitlu.Text = "Titlu:";
            // 
            // labelDescriere
            // 
            this.labelDescriere.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelDescriere.AutoSize = true;
            this.labelDescriere.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.labelDescriere.Location = new System.Drawing.Point(59, 113);
            this.labelDescriere.Margin = new System.Windows.Forms.Padding(5);
            this.labelDescriere.Name = "labelDescriere";
            this.labelDescriere.Size = new System.Drawing.Size(57, 13);
            this.labelDescriere.TabIndex = 2;
            this.labelDescriere.Text = "Descriere:";
            // 
            // labelEditura
            // 
            this.labelEditura.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelEditura.AutoSize = true;
            this.labelEditura.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.labelEditura.Location = new System.Drawing.Point(69, 235);
            this.labelEditura.Margin = new System.Windows.Forms.Padding(5);
            this.labelEditura.Name = "labelEditura";
            this.labelEditura.Size = new System.Drawing.Size(47, 13);
            this.labelEditura.TabIndex = 3;
            this.labelEditura.Text = "Editura:";
            // 
            // labelAutori
            // 
            this.labelAutori.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelAutori.AutoSize = true;
            this.labelAutori.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.labelAutori.Location = new System.Drawing.Point(74, 289);
            this.labelAutori.Margin = new System.Windows.Forms.Padding(5);
            this.labelAutori.Name = "labelAutori";
            this.labelAutori.Size = new System.Drawing.Size(42, 13);
            this.labelAutori.TabIndex = 4;
            this.labelAutori.Text = "Autori:";
            // 
            // txtTitlu
            // 
            this.txtTitlu.BackColor = System.Drawing.Color.White;
            this.txtTitlu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.txtTitlu.Location = new System.Drawing.Point(124, 3);
            this.txtTitlu.Name = "txtTitlu";
            this.txtTitlu.Size = new System.Drawing.Size(230, 22);
            this.txtTitlu.TabIndex = 5;
            // 
            // labelAn
            // 
            this.labelAn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelAn.AutoSize = true;
            this.labelAn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.labelAn.Location = new System.Drawing.Point(42, 59);
            this.labelAn.Margin = new System.Windows.Forms.Padding(5);
            this.labelAn.Name = "labelAn";
            this.labelAn.Size = new System.Drawing.Size(74, 13);
            this.labelAn.TabIndex = 1;
            this.labelAn.Text = "An Publicare:";
            // 
            // numAn
            // 
            this.numAn.BackColor = System.Drawing.Color.White;
            this.numAn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.numAn.Location = new System.Drawing.Point(124, 57);
            this.numAn.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numAn.Name = "numAn";
            this.numAn.Size = new System.Drawing.Size(230, 22);
            this.numAn.TabIndex = 6;
            // 
            // cboEditura
            // 
            this.cboEditura.BackColor = System.Drawing.Color.White;
            this.cboEditura.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEditura.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.cboEditura.FormattingEnabled = true;
            this.cboEditura.Location = new System.Drawing.Point(124, 233);
            this.cboEditura.Name = "cboEditura";
            this.cboEditura.Size = new System.Drawing.Size(230, 21);
            this.cboEditura.TabIndex = 8;
            // 
            // clbAutori
            // 
            this.clbAutori.BackColor = System.Drawing.Color.White;
            this.clbAutori.CheckOnClick = true;
            this.clbAutori.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.clbAutori.FormattingEnabled = true;
            this.clbAutori.Location = new System.Drawing.Point(124, 287);
            this.clbAutori.Name = "clbAutori";
            this.clbAutori.Size = new System.Drawing.Size(230, 109);
            this.clbAutori.TabIndex = 9;
            // 
            // btnSalveaza
            // 
            this.btnSalveaza.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSalveaza.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(120)))), ((int)(((byte)(246)))));
            this.btnSalveaza.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalveaza.FlatAppearance.BorderSize = 0;
            this.btnSalveaza.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(99)))), ((int)(((byte)(230)))));
            this.btnSalveaza.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(150)))), ((int)(((byte)(249)))));
            this.btnSalveaza.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalveaza.ForeColor = System.Drawing.Color.White;
            this.btnSalveaza.Location = new System.Drawing.Point(399, 428);
            this.btnSalveaza.Margin = new System.Windows.Forms.Padding(10);
            this.btnSalveaza.Name = "btnSalveaza";
            this.btnSalveaza.Size = new System.Drawing.Size(75, 23);
            this.btnSalveaza.TabIndex = 10;
            this.btnSalveaza.Text = "Salveaza";
            this.btnSalveaza.UseVisualStyleBackColor = false;
            this.btnSalveaza.Click += new System.EventHandler(this.btnSalveaza_Click);
            // 
            // CarteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(484, 461);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CarteForm";
            this.Text = "CarteForm";
            this.Load += new System.EventHandler(this.CarteForm_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAn)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label labelTitlu;
        private System.Windows.Forms.Label labelAn;
        private System.Windows.Forms.Label labelDescriere;
        private System.Windows.Forms.Label labelEditura;
        private System.Windows.Forms.Label labelAutori;
        private System.Windows.Forms.TextBox txtTitlu;
        private System.Windows.Forms.TextBox txtDescriere;
        private System.Windows.Forms.NumericUpDown numAn;
        private System.Windows.Forms.ComboBox cboEditura;
        private System.Windows.Forms.CheckedListBox clbAutori;
        private System.Windows.Forms.Button btnSalveaza;
    }
}