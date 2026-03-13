namespace WindowsFormsApp2
{
    partial class TransportForm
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
            this.txtId = new System.Windows.Forms.TextBox();
            this.txtCapacity = new System.Windows.Forms.TextBox();
            this.LbId = new System.Windows.Forms.Label();
            this.LbType = new System.Windows.Forms.Label();
            this.LbCom = new System.Windows.Forms.Label();
            this.LbPrice = new System.Windows.Forms.Label();
            this.LbStatus = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.Company = new System.Windows.Forms.Label();
            this.txtCompany = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.Search = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtRegNumber = new System.Windows.Forms.TextBox();
            this.Back = new System.Windows.Forms.Button();
            this.Next = new System.Windows.Forms.Button();
            this.cbType = new System.Windows.Forms.ComboBox();
            this.dgvTransports = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransports)).BeginInit();
            this.SuspendLayout();
            // 
            // txtId
            // 
            this.txtId.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtId.Location = new System.Drawing.Point(276, 95);
            this.txtId.Multiline = true;
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(179, 40);
            this.txtId.TabIndex = 0;
            this.txtId.UseWaitCursor = true;
            // 
            // txtCapacity
            // 
            this.txtCapacity.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtCapacity.Location = new System.Drawing.Point(276, 206);
            this.txtCapacity.Multiline = true;
            this.txtCapacity.Name = "txtCapacity";
            this.txtCapacity.Size = new System.Drawing.Size(179, 40);
            this.txtCapacity.TabIndex = 1;
            this.txtCapacity.UseWaitCursor = true;
            // 
            // LbId
            // 
            this.LbId.BackColor = System.Drawing.SystemColors.Control;
            this.LbId.Location = new System.Drawing.Point(45, 95);
            this.LbId.Name = "LbId";
            this.LbId.Size = new System.Drawing.Size(185, 40);
            this.LbId.TabIndex = 3;
            this.LbId.Text = " TransportId";
            this.LbId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.LbId.UseWaitCursor = true;
            // 
            // LbType
            // 
            this.LbType.BackColor = System.Drawing.SystemColors.Control;
            this.LbType.Location = new System.Drawing.Point(45, 152);
            this.LbType.Name = "LbType";
            this.LbType.Size = new System.Drawing.Size(185, 33);
            this.LbType.TabIndex = 4;
            this.LbType.Text = "TransportType";
            this.LbType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.LbType.UseWaitCursor = true;
            // 
            // LbCom
            // 
            this.LbCom.BackColor = System.Drawing.SystemColors.Control;
            this.LbCom.Location = new System.Drawing.Point(45, 201);
            this.LbCom.Name = "LbCom";
            this.LbCom.Size = new System.Drawing.Size(185, 40);
            this.LbCom.TabIndex = 5;
            this.LbCom.Text = "Compacity";
            this.LbCom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.LbCom.UseWaitCursor = true;
            // 
            // LbPrice
            // 
            this.LbPrice.BackColor = System.Drawing.SystemColors.Control;
            this.LbPrice.Location = new System.Drawing.Point(45, 264);
            this.LbPrice.Name = "LbPrice";
            this.LbPrice.Size = new System.Drawing.Size(185, 39);
            this.LbPrice.TabIndex = 6;
            this.LbPrice.Text = "Price/Day";
            this.LbPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.LbPrice.UseWaitCursor = true;
            // 
            // LbStatus
            // 
            this.LbStatus.BackColor = System.Drawing.SystemColors.Control;
            this.LbStatus.Location = new System.Drawing.Point(45, 323);
            this.LbStatus.Name = "LbStatus";
            this.LbStatus.Size = new System.Drawing.Size(185, 35);
            this.LbStatus.TabIndex = 7;
            this.LbStatus.Text = "Status";
            this.LbStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.LbStatus.UseWaitCursor = true;
            // 
            // txtPrice
            // 
            this.txtPrice.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtPrice.Location = new System.Drawing.Point(276, 267);
            this.txtPrice.Multiline = true;
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(179, 36);
            this.txtPrice.TabIndex = 8;
            this.txtPrice.UseWaitCursor = true;
            // 
            // cbStatus
            // 
            this.cbStatus.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.cbStatus.FormattingEnabled = true;
            this.cbStatus.Location = new System.Drawing.Point(276, 325);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(179, 33);
            this.cbStatus.TabIndex = 10;
            this.cbStatus.UseWaitCursor = true;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.Black;
            this.btnAdd.Location = new System.Drawing.Point(255, 387);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(102, 39);
            this.btnAdd.TabIndex = 12;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.UseWaitCursor = true;
            this.btnAdd.BackColorChanged += new System.EventHandler(this.btnAdd_Click);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.Black;
            this.btnDelete.Location = new System.Drawing.Point(624, 387);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(102, 39);
            this.btnDelete.TabIndex = 15;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.UseWaitCursor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.Black;
            this.btnUpdate.Location = new System.Drawing.Point(376, 387);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(102, 39);
            this.btnUpdate.TabIndex = 16;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.UseWaitCursor = true;
            this.btnUpdate.BackColorChanged += new System.EventHandler(this.btnAdd_Click);
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.Black;
            this.btnClear.Location = new System.Drawing.Point(502, 387);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(102, 39);
            this.btnClear.TabIndex = 17;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.UseWaitCursor = true;
            this.btnClear.BackColorChanged += new System.EventHandler(this.btnAdd_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Location = new System.Drawing.Point(293, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(460, 50);
            this.label1.TabIndex = 19;
            this.label1.Text = " Transport for Tour";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.UseWaitCursor = true;
            // 
            // Company
            // 
            this.Company.BackColor = System.Drawing.SystemColors.Control;
            this.Company.Location = new System.Drawing.Point(517, 95);
            this.Company.Name = "Company";
            this.Company.Size = new System.Drawing.Size(185, 40);
            this.Company.TabIndex = 21;
            this.Company.Text = "Company";
            this.Company.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Company.UseWaitCursor = true;
            // 
            // txtCompany
            // 
            this.txtCompany.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtCompany.Location = new System.Drawing.Point(738, 95);
            this.txtCompany.Multiline = true;
            this.txtCompany.Name = "txtCompany";
            this.txtCompany.Size = new System.Drawing.Size(179, 40);
            this.txtCompany.TabIndex = 22;
            this.txtCompany.UseWaitCursor = true;
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtSearch.Location = new System.Drawing.Point(738, 268);
            this.txtSearch.Multiline = true;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(179, 35);
            this.txtSearch.TabIndex = 24;
            this.txtSearch.UseWaitCursor = true;
            // 
            // Search
            // 
            this.Search.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.Search.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Search.ForeColor = System.Drawing.Color.Black;
            this.Search.Location = new System.Drawing.Point(581, 267);
            this.Search.Name = "Search";
            this.Search.Size = new System.Drawing.Size(112, 39);
            this.Search.TabIndex = 25;
            this.Search.Text = "Search";
            this.Search.UseVisualStyleBackColor = false;
            this.Search.UseWaitCursor = true;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.SystemColors.Control;
            this.label3.Location = new System.Drawing.Point(517, 155);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(185, 38);
            this.label3.TabIndex = 26;
            this.label3.Text = "Reg Number";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label3.UseWaitCursor = true;
            // 
            // txtRegNumber
            // 
            this.txtRegNumber.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtRegNumber.Location = new System.Drawing.Point(738, 147);
            this.txtRegNumber.Multiline = true;
            this.txtRegNumber.Name = "txtRegNumber";
            this.txtRegNumber.Size = new System.Drawing.Size(179, 38);
            this.txtRegNumber.TabIndex = 27;
            this.txtRegNumber.UseWaitCursor = true;
            // 
            // Back
            // 
            this.Back.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.Back.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Back.ForeColor = System.Drawing.Color.Black;
            this.Back.Location = new System.Drawing.Point(825, 525);
            this.Back.Name = "Back";
            this.Back.Size = new System.Drawing.Size(102, 39);
            this.Back.TabIndex = 28;
            this.Back.Text = "Back";
            this.Back.UseVisualStyleBackColor = false;
            this.Back.UseWaitCursor = true;
            this.Back.BackColorChanged += new System.EventHandler(this.btnBack_Click);
            this.Back.ClientSizeChanged += new System.EventHandler(this.btnBack_Click);
            // 
            // Next
            // 
            this.Next.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.Next.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Next.ForeColor = System.Drawing.Color.Black;
            this.Next.Location = new System.Drawing.Point(933, 525);
            this.Next.Name = "Next";
            this.Next.Size = new System.Drawing.Size(102, 39);
            this.Next.TabIndex = 29;
            this.Next.Text = "Next";
            this.Next.UseVisualStyleBackColor = false;
            this.Next.UseWaitCursor = true;
            this.Next.BackColorChanged += new System.EventHandler(this.btnNext_Click);
            this.Next.ClientSizeChanged += new System.EventHandler(this.btnNext_Click);
            // 
            // cbType
            // 
            this.cbType.FormattingEnabled = true;
            this.cbType.Location = new System.Drawing.Point(276, 155);
            this.cbType.Name = "cbType";
            this.cbType.Size = new System.Drawing.Size(179, 33);
            this.cbType.TabIndex = 30;
            // 
            // dgvTransports
            // 
            this.dgvTransports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTransports.Location = new System.Drawing.Point(23, 457);
            this.dgvTransports.Name = "dgvTransports";
            this.dgvTransports.Size = new System.Drawing.Size(788, 245);
            this.dgvTransports.TabIndex = 31;

            // 
            // TransportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImage = global::Tour.Properties.Resources.trn_48;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1047, 714);
            this.Controls.Add(this.dgvTransports);
            this.Controls.Add(this.cbType);
            this.Controls.Add(this.Next);
            this.Controls.Add(this.Back);
            this.Controls.Add(this.txtRegNumber);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Search);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.txtCompany);
            this.Controls.Add(this.Company);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.cbStatus);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.LbStatus);
            this.Controls.Add(this.LbPrice);
            this.Controls.Add(this.LbCom);
            this.Controls.Add(this.LbType);
            this.Controls.Add(this.LbId);
            this.Controls.Add(this.txtCapacity);
            this.Controls.Add(this.txtId);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "TransportForm";
            this.Text = "TransportForm";
            this.TransparencyKey = System.Drawing.Color.White;
            this.UseWaitCursor = true;
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransports)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtCapacity;
        private System.Windows.Forms.Label LbId;
        private System.Windows.Forms.Label LbType;
        private System.Windows.Forms.Label LbCom;
        private System.Windows.Forms.Label LbPrice;
        private System.Windows.Forms.Label LbStatus;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label Company;
        private System.Windows.Forms.TextBox txtCompany;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button Search;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtRegNumber;
        private System.Windows.Forms.Button Back;
        private System.Windows.Forms.Button Next;
        private System.Windows.Forms.ComboBox cbType;
        private System.Windows.Forms.DataGridView dgvTransports;
    }
}