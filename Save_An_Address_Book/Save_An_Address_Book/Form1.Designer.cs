namespace Save_An_Address_Book
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonSearch = new Button();
            textBoxName = new TextBox();
            textBoxStreetAddress = new TextBox();
            textBoxPostalCode = new TextBox();
            textBoxPostalAddress = new TextBox();
            textBoxTelePhone = new TextBox();
            textBoxEmail = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            buttonUpdate = new Button();
            buttonSave = new Button();
            buttonDelete = new Button();
            listBoxContacts = new ListBox();
            SuspendLayout();
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(70, 472);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(153, 34);
            buttonSearch.TabIndex = 0;
            buttonSearch.Text = "Search";
            buttonSearch.UseVisualStyleBackColor = true;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(350, 68);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(295, 31);
            textBoxName.TabIndex = 1;
            // 
            // textBoxStreetAddress
            // 
            textBoxStreetAddress.Location = new Point(350, 123);
            textBoxStreetAddress.Name = "textBoxStreetAddress";
            textBoxStreetAddress.Size = new Size(295, 31);
            textBoxStreetAddress.TabIndex = 2;
            // 
            // textBoxPostalCode
            // 
            textBoxPostalCode.Location = new Point(350, 177);
            textBoxPostalCode.Name = "textBoxPostalCode";
            textBoxPostalCode.Size = new Size(295, 31);
            textBoxPostalCode.TabIndex = 3;
            // 
            // textBoxPostalAddress
            // 
            textBoxPostalAddress.Location = new Point(350, 236);
            textBoxPostalAddress.Name = "textBoxPostalAddress";
            textBoxPostalAddress.Size = new Size(295, 31);
            textBoxPostalAddress.TabIndex = 4;
            // 
            // textBoxTelePhone
            // 
            textBoxTelePhone.Location = new Point(350, 288);
            textBoxTelePhone.Name = "textBoxTelePhone";
            textBoxTelePhone.Size = new Size(295, 31);
            textBoxTelePhone.TabIndex = 5;
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(350, 341);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(295, 31);
            textBoxEmail.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(164, 68);
            label1.Name = "label1";
            label1.Size = new Size(59, 25);
            label1.TabIndex = 7;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(164, 126);
            label2.Name = "label2";
            label2.Size = new Size(127, 25);
            label2.TabIndex = 8;
            label2.Text = "Street Address";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(164, 183);
            label3.Name = "label3";
            label3.Size = new Size(106, 25);
            label3.TabIndex = 9;
            label3.Text = "Postal Code";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(164, 242);
            label4.Name = "label4";
            label4.Size = new Size(129, 25);
            label4.TabIndex = 10;
            label4.Text = "Postal Address";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(164, 294);
            label5.Name = "label5";
            label5.Size = new Size(91, 25);
            label5.TabIndex = 11;
            label5.Text = "TelePhone";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(164, 344);
            label6.Name = "label6";
            label6.Size = new Size(54, 25);
            label6.TabIndex = 12;
            label6.Text = "Email";
            // 
            // buttonUpdate
            // 
            buttonUpdate.Location = new Point(350, 472);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(139, 34);
            buttonUpdate.TabIndex = 13;
            buttonUpdate.Text = "Update";
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(646, 472);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(112, 34);
            buttonSave.TabIndex = 14;
            buttonSave.Text = "Save";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(894, 472);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(112, 34);
            buttonDelete.TabIndex = 15;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // listBoxContacts
            // 
            listBoxContacts.FormattingEnabled = true;
            listBoxContacts.ItemHeight = 25;
            listBoxContacts.Location = new Point(813, 68);
            listBoxContacts.Name = "listBoxContacts";
            listBoxContacts.Size = new Size(180, 204);
            listBoxContacts.TabIndex = 16;
            listBoxContacts.SelectedIndexChanged += listBoxContacts_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1043, 614);
            Controls.Add(listBoxContacts);
            Controls.Add(buttonDelete);
            Controls.Add(buttonSave);
            Controls.Add(buttonUpdate);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBoxEmail);
            Controls.Add(textBoxTelePhone);
            Controls.Add(textBoxPostalAddress);
            Controls.Add(textBoxPostalCode);
            Controls.Add(textBoxStreetAddress);
            Controls.Add(textBoxName);
            Controls.Add(buttonSearch);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonSearch;
        private TextBox textBoxName;
        private TextBox textBoxStreetAddress;
        private TextBox textBoxPostalCode;
        private TextBox textBoxPostalAddress;
        private TextBox textBoxTelePhone;
        private TextBox textBoxEmail;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button buttonUpdate;
        private Button buttonSave;
        private Button buttonDelete;
        private ListBox listBoxContacts;
    }
}
