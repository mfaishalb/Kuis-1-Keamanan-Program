namespace Kuis1
{
	partial class FormNotes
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
			this.txtTitle = new System.Windows.Forms.TextBox();
			this.txtCategory = new System.Windows.Forms.TextBox();
			this.txtContent = new System.Windows.Forms.TextBox();
			this.btnSave = new System.Windows.Forms.Button();
			this.dgvNotes = new System.Windows.Forms.DataGridView();
			this.lblTitle = new System.Windows.Forms.Label();
			this.lblCategory = new System.Windows.Forms.Label();
			this.lblContent = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.dgvNotes)).BeginInit();
			this.SuspendLayout();
			// 
			// txtTitle
			// 
			this.txtTitle.Location = new System.Drawing.Point(100, 20);
			this.txtTitle.Name = "txtTitle";
			this.txtTitle.Size = new System.Drawing.Size(300, 23);
			this.txtTitle.TabIndex = 0;
			// 
			// txtCategory
			// 
			this.txtCategory.Location = new System.Drawing.Point(100, 60);
			this.txtCategory.Name = "txtCategory";
			this.txtCategory.Size = new System.Drawing.Size(300, 23);
			this.txtCategory.TabIndex = 1;
			// 
			// txtContent
			// 
			this.txtContent.Location = new System.Drawing.Point(100, 100);
			this.txtContent.Multiline = true;
			this.txtContent.Name = "txtContent";
			this.txtContent.Size = new System.Drawing.Size(300, 100);
			this.txtContent.TabIndex = 2;
			// 
			// btnSave
			// 
			this.btnSave.Location = new System.Drawing.Point(100, 220);
			this.btnSave.Name = "btnSave";
			this.btnSave.Size = new System.Drawing.Size(100, 30);
			this.btnSave.TabIndex = 3;
			this.btnSave.Text = "Save";
			this.btnSave.UseVisualStyleBackColor = true;
			this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
			// 
			// dgvNotes
			// 
			this.dgvNotes.AllowUserToAddRows = false;
			this.dgvNotes.AllowUserToDeleteRows = false;
			this.dgvNotes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvNotes.Location = new System.Drawing.Point(100, 270);
			this.dgvNotes.Name = "dgvNotes";
			this.dgvNotes.ReadOnly = true;
			this.dgvNotes.Size = new System.Drawing.Size(600, 200);
			this.dgvNotes.TabIndex = 4;
			this.dgvNotes.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNotes_CellDoubleClick);
			// 
			// lblTitle
			// 
			this.lblTitle.AutoSize = true;
			this.lblTitle.Location = new System.Drawing.Point(20, 23);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(33, 15);
			this.lblTitle.TabIndex = 5;
			this.lblTitle.Text = "Title:";
			// 
			// lblCategory
			// 
			this.lblCategory.AutoSize = true;
			this.lblCategory.Location = new System.Drawing.Point(20, 63);
			this.lblCategory.Name = "lblCategory";
			this.lblCategory.Size = new System.Drawing.Size(58, 15);
			this.lblCategory.TabIndex = 6;
			this.lblCategory.Text = "Category:";
			// 
			// lblContent
			// 
			this.lblContent.AutoSize = true;
			this.lblContent.Location = new System.Drawing.Point(20, 103);
			this.lblContent.Name = "lblContent";
			this.lblContent.Size = new System.Drawing.Size(53, 15);
			this.lblContent.TabIndex = 7;
			this.lblContent.Text = "Content:";
			// 
			// FormNotes
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 500);
			this.Controls.Add(this.lblContent);
			this.Controls.Add(this.lblCategory);
			this.Controls.Add(this.lblTitle);
			this.Controls.Add(this.dgvNotes);
			this.Controls.Add(this.btnSave);
			this.Controls.Add(this.txtContent);
			this.Controls.Add(this.txtCategory);
			this.Controls.Add(this.txtTitle);
			this.Name = "FormNotes";
			this.Text = "Notes";
			((System.ComponentModel.ISupportInitialize)(this.dgvNotes)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		#endregion

		private System.Windows.Forms.TextBox txtTitle;
		private System.Windows.Forms.TextBox txtCategory;
		private System.Windows.Forms.TextBox txtContent;
		private System.Windows.Forms.Button btnSave;
		private System.Windows.Forms.DataGridView dgvNotes;
		private System.Windows.Forms.Label lblTitle;
		private System.Windows.Forms.Label lblCategory;
		private System.Windows.Forms.Label lblContent;
	}
}
