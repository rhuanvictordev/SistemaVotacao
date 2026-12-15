namespace SistemaVotacao.UI
{
    partial class EleitoresDialog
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
            this.tbl1 = new System.Windows.Forms.DataGridView();
            this.uxMatricula = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.uxCPF = new System.Windows.Forms.TextBox();
            this.uxNome = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.uxSetor = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Matricula = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Setor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.tbl1)).BeginInit();
            this.SuspendLayout();
            // 
            // tbl1
            // 
            this.tbl1.AllowUserToAddRows = false;
            this.tbl1.AllowUserToDeleteRows = false;
            this.tbl1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tbl1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.Matricula,
            this.Nome,
            this.Setor});
            this.tbl1.Location = new System.Drawing.Point(12, 121);
            this.tbl1.Name = "tbl1";
            this.tbl1.ReadOnly = true;
            this.tbl1.Size = new System.Drawing.Size(771, 462);
            this.tbl1.TabIndex = 0;
            // 
            // uxMatricula
            // 
            this.uxMatricula.Location = new System.Drawing.Point(69, 12);
            this.uxMatricula.Name = "uxMatricula";
            this.uxMatricula.Size = new System.Drawing.Size(170, 20);
            this.uxMatricula.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Matrícula";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(36, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "CPF";
            // 
            // uxCPF
            // 
            this.uxCPF.Location = new System.Drawing.Point(69, 37);
            this.uxCPF.Name = "uxCPF";
            this.uxCPF.Size = new System.Drawing.Size(107, 20);
            this.uxCPF.TabIndex = 1;
            // 
            // uxNome
            // 
            this.uxNome.Location = new System.Drawing.Point(69, 63);
            this.uxNome.Name = "uxNome";
            this.uxNome.Size = new System.Drawing.Size(367, 20);
            this.uxNome.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(25, 66);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Nome";
            // 
            // uxSetor
            // 
            this.uxSetor.Location = new System.Drawing.Point(69, 89);
            this.uxSetor.Name = "uxSetor";
            this.uxSetor.Size = new System.Drawing.Size(239, 20);
            this.uxSetor.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(25, 92);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(32, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Setor";
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(581, 72);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 41);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "Adicionar";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(687, 72);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(96, 40);
            this.btnExit.TabIndex = 4;
            this.btnExit.Text = "SAIR";
            this.btnExit.UseVisualStyleBackColor = true;
            // 
            // ID
            // 
            this.ID.HeaderText = "ID";
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            // 
            // Matricula
            // 
            this.Matricula.HeaderText = "Matricula";
            this.Matricula.Name = "Matricula";
            this.Matricula.ReadOnly = true;
            // 
            // Nome
            // 
            this.Nome.HeaderText = "Nome";
            this.Nome.Name = "Nome";
            this.Nome.ReadOnly = true;
            // 
            // Setor
            // 
            this.Setor.HeaderText = "Setor";
            this.Setor.Name = "Setor";
            this.Setor.ReadOnly = true;
            // 
            // EleitoresDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(795, 595);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.uxSetor);
            this.Controls.Add(this.uxNome);
            this.Controls.Add(this.uxCPF);
            this.Controls.Add(this.uxMatricula);
            this.Controls.Add(this.tbl1);
            this.Name = "EleitoresDialog";
            this.Text = "EleitoresDialog";
            this.Load += new System.EventHandler(this.EleitoresDialog_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tbl1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView tbl1;
        private System.Windows.Forms.TextBox uxMatricula;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox uxCPF;
        private System.Windows.Forms.TextBox uxNome;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox uxSetor;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Matricula;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nome;
        private System.Windows.Forms.DataGridViewTextBoxColumn Setor;
    }
}