namespace DIAZ_IT202WMT_LABACT2_MIDTERM
{
    partial class DoctorForm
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
            this.txtSpecialization = new System.Windows.Forms.TextBox();
            this.txtDoctorName = new System.Windows.Forms.TextBox();
            this.lblSpecialization = new System.Windows.Forms.Label();
            this.lblDoctorName = new System.Windows.Forms.Label();
            this.btnClearDoctor = new System.Windows.Forms.Button();
            this.btnSaveDoctor = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtSpecialization
            // 
            this.txtSpecialization.Location = new System.Drawing.Point(162, 76);
            this.txtSpecialization.Name = "txtSpecialization";
            this.txtSpecialization.Size = new System.Drawing.Size(100, 20);
            this.txtSpecialization.TabIndex = 9;
            // 
            // txtDoctorName
            // 
            this.txtDoctorName.Location = new System.Drawing.Point(162, 51);
            this.txtDoctorName.Name = "txtDoctorName";
            this.txtDoctorName.Size = new System.Drawing.Size(100, 20);
            this.txtDoctorName.TabIndex = 8;
            // 
            // lblSpecialization
            // 
            this.lblSpecialization.AutoSize = true;
            this.lblSpecialization.Location = new System.Drawing.Point(36, 79);
            this.lblSpecialization.Name = "lblSpecialization";
            this.lblSpecialization.Size = new System.Drawing.Size(72, 13);
            this.lblSpecialization.TabIndex = 7;
            this.lblSpecialization.Text = "Specialization";
            // 
            // lblDoctorName
            // 
            this.lblDoctorName.AutoSize = true;
            this.lblDoctorName.Location = new System.Drawing.Point(36, 54);
            this.lblDoctorName.Name = "lblDoctorName";
            this.lblDoctorName.Size = new System.Drawing.Size(70, 13);
            this.lblDoctorName.TabIndex = 6;
            this.lblDoctorName.Text = "Doctor Name";
            // 
            // btnClearDoctor
            // 
            this.btnClearDoctor.Location = new System.Drawing.Point(162, 125);
            this.btnClearDoctor.Name = "btnClearDoctor";
            this.btnClearDoctor.Size = new System.Drawing.Size(75, 23);
            this.btnClearDoctor.TabIndex = 11;
            this.btnClearDoctor.Text = "Clear";
            this.btnClearDoctor.UseVisualStyleBackColor = true;
            // 
            // btnSaveDoctor
            // 
            this.btnSaveDoctor.Location = new System.Drawing.Point(51, 125);
            this.btnSaveDoctor.Name = "btnSaveDoctor";
            this.btnSaveDoctor.Size = new System.Drawing.Size(75, 23);
            this.btnSaveDoctor.TabIndex = 10;
            this.btnSaveDoctor.Text = "Save";
            this.btnSaveDoctor.UseVisualStyleBackColor = true;
            // 
            // DoctorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnClearDoctor);
            this.Controls.Add(this.btnSaveDoctor);
            this.Controls.Add(this.txtSpecialization);
            this.Controls.Add(this.txtDoctorName);
            this.Controls.Add(this.lblSpecialization);
            this.Controls.Add(this.lblDoctorName);
            this.Name = "DoctorForm";
            this.Text = "DoctorForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtSpecialization;
        private System.Windows.Forms.TextBox txtDoctorName;
        private System.Windows.Forms.Label lblSpecialization;
        private System.Windows.Forms.Label lblDoctorName;
        private System.Windows.Forms.Button btnClearDoctor;
        private System.Windows.Forms.Button btnSaveDoctor;
    }
}