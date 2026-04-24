namespace Food_ManagamentSystem
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.AutoScroll = true;
            this.Text = "Form1";
            // create controls used by the example
            this.quantitytxtbox = new System.Windows.Forms.TextBox();
            this.pricetextbox = new System.Windows.Forms.TextBox();
            this.discounttextbox = new System.Windows.Forms.TextBox();
            this.discountedtxtbox = new System.Windows.Forms.TextBox();
            this.itemnametxtbox = new System.Windows.Forms.TextBox();
            this.buttonCompute = new System.Windows.Forms.Button();
            this.buttonClear = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();

            // set simple positions and sizes
            this.quantitytxtbox.Location = new System.Drawing.Point(20, 20);
            this.quantitytxtbox.Size = new System.Drawing.Size(120, 23);
            this.quantitytxtbox.Name = "quantitytxtbox";

            this.pricetextbox.Location = new System.Drawing.Point(20, 50);
            this.pricetextbox.Size = new System.Drawing.Size(120, 23);
            this.pricetextbox.Name = "pricetextbox";

            this.itemnametxtbox.Location = new System.Drawing.Point(20, 80);
            this.itemnametxtbox.Size = new System.Drawing.Size(200, 23);
            this.itemnametxtbox.Name = "itemnametxtbox";

            this.discounttextbox.Location = new System.Drawing.Point(20, 110);
            this.discounttextbox.Size = new System.Drawing.Size(120, 23);
            this.discounttextbox.Name = "discounttextbox";

            this.discountedtxtbox.Location = new System.Drawing.Point(20, 140);
            this.discountedtxtbox.Size = new System.Drawing.Size(120, 23);
            this.discountedtxtbox.Name = "discountedtxtbox";

            this.buttonCompute.Location = new System.Drawing.Point(20, 180);
            this.buttonCompute.Size = new System.Drawing.Size(120, 30);
            this.buttonCompute.Text = "Compute";
            this.buttonCompute.Name = "buttonCompute";
            this.buttonCompute.Click += new System.EventHandler(this.buttonCompute_Click);

            this.buttonClear.Location = new System.Drawing.Point(150, 180);
            this.buttonClear.Size = new System.Drawing.Size(120, 30);
            this.buttonClear.Text = "Clear Qty";
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);

            // picture boxes
            this.pictureBox1.Location = new System.Drawing.Point(220, 20);
            this.pictureBox1.Size = new System.Drawing.Size(100, 80);
            this.pictureBox1.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);

            this.pictureBox2.Location = new System.Drawing.Point(340, 20);
            this.pictureBox2.Size = new System.Drawing.Size(100, 80);
            this.pictureBox2.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);

            this.pictureBox3.Location = new System.Drawing.Point(460, 20);
            this.pictureBox3.Size = new System.Drawing.Size(100, 80);
            this.pictureBox3.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Click += new System.EventHandler(this.pictureBox3_Click);

            this.pictureBox4.Location = new System.Drawing.Point(580, 20);
            this.pictureBox4.Size = new System.Drawing.Size(100, 80);
            this.pictureBox4.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Click += new System.EventHandler(this.pictureBox4_Click);

            this.pictureBox5.Location = new System.Drawing.Point(700, 20);
            this.pictureBox5.Size = new System.Drawing.Size(100, 80);
            this.pictureBox5.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Click += new System.EventHandler(this.pictureBox5_Click);

            // additional picture boxes (6..20) - initialize individually to keep designer happy
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.pictureBox6.Size = new System.Drawing.Size(100, 80);
            this.pictureBox6.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox6.Location = new System.Drawing.Point(220, 140);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Click += new System.EventHandler(this.genericPictureBox_Click);

            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.pictureBox7.Size = new System.Drawing.Size(100, 80);
            this.pictureBox7.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox7.Location = new System.Drawing.Point(340, 140);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Click += new System.EventHandler(this.genericPictureBox_Click);

            this.pictureBox8 = new System.Windows.Forms.PictureBox();
            this.pictureBox8.Size = new System.Drawing.Size(100, 80);
            this.pictureBox8.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox8.Location = new System.Drawing.Point(460, 140);
            this.pictureBox8.Name = "pictureBox8";
            this.pictureBox8.Click += new System.EventHandler(this.genericPictureBox_Click);

            this.pictureBox9 = new System.Windows.Forms.PictureBox();
            this.pictureBox9.Size = new System.Drawing.Size(100, 80);
            this.pictureBox9.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox9.Location = new System.Drawing.Point(580, 140);
            this.pictureBox9.Name = "pictureBox9";
            this.pictureBox9.Click += new System.EventHandler(this.genericPictureBox_Click);

            this.pictureBox10 = new System.Windows.Forms.PictureBox();
            this.pictureBox10.Size = new System.Drawing.Size(100, 80);
            this.pictureBox10.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox10.Location = new System.Drawing.Point(700, 140);
            this.pictureBox10.Name = "pictureBox10";
            this.pictureBox10.Click += new System.EventHandler(this.genericPictureBox_Click);

            this.pictureBox11 = new System.Windows.Forms.PictureBox();
            this.pictureBox11.Size = new System.Drawing.Size(100, 80);
            this.pictureBox11.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox11.Location = new System.Drawing.Point(220, 260);
            this.pictureBox11.Name = "pictureBox11";
            this.pictureBox11.Click += new System.EventHandler(this.genericPictureBox_Click);

            this.pictureBox12 = new System.Windows.Forms.PictureBox();
            this.pictureBox12.Size = new System.Drawing.Size(100, 80);
            this.pictureBox12.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox12.Location = new System.Drawing.Point(340, 260);
            this.pictureBox12.Name = "pictureBox12";
            this.pictureBox12.Click += new System.EventHandler(this.genericPictureBox_Click);

            this.pictureBox13 = new System.Windows.Forms.PictureBox();
            this.pictureBox13.Size = new System.Drawing.Size(100, 80);
            this.pictureBox13.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox13.Location = new System.Drawing.Point(460, 260);
            this.pictureBox13.Name = "pictureBox13";
            this.pictureBox13.Click += new System.EventHandler(this.genericPictureBox_Click);

            this.pictureBox14 = new System.Windows.Forms.PictureBox();
            this.pictureBox14.Size = new System.Drawing.Size(100, 80);
            this.pictureBox14.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox14.Location = new System.Drawing.Point(580, 260);
            this.pictureBox14.Name = "pictureBox14";
            this.pictureBox14.Click += new System.EventHandler(this.genericPictureBox_Click);

            this.pictureBox15 = new System.Windows.Forms.PictureBox();
            this.pictureBox15.Size = new System.Drawing.Size(100, 80);
            this.pictureBox15.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox15.Location = new System.Drawing.Point(700, 260);
            this.pictureBox15.Name = "pictureBox15";
            this.pictureBox15.Click += new System.EventHandler(this.genericPictureBox_Click);

            this.pictureBox16 = new System.Windows.Forms.PictureBox();
            this.pictureBox16.Size = new System.Drawing.Size(100, 80);
            this.pictureBox16.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox16.Location = new System.Drawing.Point(220, 380);
            this.pictureBox16.Name = "pictureBox16";
            this.pictureBox16.Click += new System.EventHandler(this.genericPictureBox_Click);

            this.pictureBox17 = new System.Windows.Forms.PictureBox();
            this.pictureBox17.Size = new System.Drawing.Size(100, 80);
            this.pictureBox17.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox17.Location = new System.Drawing.Point(340, 380);
            this.pictureBox17.Name = "pictureBox17";
            this.pictureBox17.Click += new System.EventHandler(this.genericPictureBox_Click);

            this.pictureBox18 = new System.Windows.Forms.PictureBox();
            this.pictureBox18.Size = new System.Drawing.Size(100, 80);
            this.pictureBox18.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox18.Location = new System.Drawing.Point(460, 380);
            this.pictureBox18.Name = "pictureBox18";
            this.pictureBox18.Click += new System.EventHandler(this.genericPictureBox_Click);

            this.pictureBox19 = new System.Windows.Forms.PictureBox();
            this.pictureBox19.Size = new System.Drawing.Size(100, 80);
            this.pictureBox19.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox19.Location = new System.Drawing.Point(580, 380);
            this.pictureBox19.Name = "pictureBox19";
            this.pictureBox19.Click += new System.EventHandler(this.genericPictureBox_Click);

            this.pictureBox20 = new System.Windows.Forms.PictureBox();
            this.pictureBox20.Size = new System.Drawing.Size(100, 80);
            this.pictureBox20.BackColor = System.Drawing.Color.LightGray;
            this.pictureBox20.Location = new System.Drawing.Point(700, 380);
            this.pictureBox20.Name = "pictureBox20";
            this.pictureBox20.Click += new System.EventHandler(this.genericPictureBox_Click);

            // add controls to form
            this.Controls.Add(this.quantitytxtbox);
            this.Controls.Add(this.pricetextbox);
            this.Controls.Add(this.itemnametxtbox);
            this.Controls.Add(this.discounttextbox);
            this.Controls.Add(this.discountedtxtbox);
            this.Controls.Add(this.buttonCompute);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.pictureBox5);
            // add extra picture boxes
            this.Controls.Add(this.pictureBox6);
            this.Controls.Add(this.pictureBox7);
            this.Controls.Add(this.pictureBox8);
            this.Controls.Add(this.pictureBox9);
            this.Controls.Add(this.pictureBox10);
            this.Controls.Add(this.pictureBox11);
            this.Controls.Add(this.pictureBox12);
            this.Controls.Add(this.pictureBox13);
            this.Controls.Add(this.pictureBox14);
            this.Controls.Add(this.pictureBox15);
            this.Controls.Add(this.pictureBox16);
            this.Controls.Add(this.pictureBox17);
            this.Controls.Add(this.pictureBox18);
            this.Controls.Add(this.pictureBox19);
            this.Controls.Add(this.pictureBox20);

            // radio buttons for discounts
            this.regularRbtn = new System.Windows.Forms.RadioButton();
            this.employeeRbtn = new System.Windows.Forms.RadioButton();
            this.noTaxRbtn = new System.Windows.Forms.RadioButton();
            this.seniorRbtn = new System.Windows.Forms.RadioButton();
            this.discCardRbtn = new System.Windows.Forms.RadioButton();

            this.regularRbtn.Location = new System.Drawing.Point(20, 230);
            this.regularRbtn.Text = "Regular";
            this.regularRbtn.CheckedChanged += new System.EventHandler(this.regularRbtn_CheckedChanged);

            this.employeeRbtn.Location = new System.Drawing.Point(100, 230);
            this.employeeRbtn.Text = "Employee";
            this.employeeRbtn.CheckedChanged += new System.EventHandler(this.employeeRbtn_CheckedChanged);

            this.noTaxRbtn.Location = new System.Drawing.Point(200, 230);
            this.noTaxRbtn.Text = "No Discount";
            this.noTaxRbtn.CheckedChanged += new System.EventHandler(this.noTaxRbtn_CheckedChanged);

            this.seniorRbtn.Location = new System.Drawing.Point(300, 230);
            this.seniorRbtn.Text = "Senior";
            this.seniorRbtn.CheckedChanged += new System.EventHandler(this.seniorRbtn_CheckedChanged);

            this.discCardRbtn.Location = new System.Drawing.Point(380, 230);
            this.discCardRbtn.Text = "Disc Card";
            this.discCardRbtn.CheckedChanged += new System.EventHandler(this.discCardRbtn_CheckedChanged);

            this.Controls.Add(this.regularRbtn);
            this.Controls.Add(this.employeeRbtn);
            this.Controls.Add(this.noTaxRbtn);
            this.Controls.Add(this.seniorRbtn);
            this.Controls.Add(this.discCardRbtn);

            // create item name labels (name1lbl..name20lbl)
            this.name1lbl = new System.Windows.Forms.Label();
            this.name2lbl = new System.Windows.Forms.Label();
            this.name3lbl = new System.Windows.Forms.Label();
            this.name4lbl = new System.Windows.Forms.Label();
            this.name5lbl = new System.Windows.Forms.Label();
            this.name6lbl = new System.Windows.Forms.Label();
            this.name7lbl = new System.Windows.Forms.Label();
            this.name8lbl = new System.Windows.Forms.Label();
            this.name9lbl = new System.Windows.Forms.Label();
            this.name10lbl = new System.Windows.Forms.Label();
            this.name11lbl = new System.Windows.Forms.Label();
            this.name12lbl = new System.Windows.Forms.Label();
            this.name13lbl = new System.Windows.Forms.Label();
            this.name14lbl = new System.Windows.Forms.Label();
            this.name15lbl = new System.Windows.Forms.Label();
            this.name16lbl = new System.Windows.Forms.Label();
            this.name17lbl = new System.Windows.Forms.Label();
            this.name18lbl = new System.Windows.Forms.Label();
            this.name19lbl = new System.Windows.Forms.Label();
            this.name20lbl = new System.Windows.Forms.Label();

            this.name1lbl.AutoSize = true;
            this.name1lbl.Location = new System.Drawing.Point(300, 90);
            this.name1lbl.Text = "Name1";
            this.Controls.Add(this.name1lbl);

            this.name2lbl.AutoSize = true;
            this.name2lbl.Location = new System.Drawing.Point(330, 90);
            this.name2lbl.Text = "Name2";
            this.Controls.Add(this.name2lbl);

            this.name3lbl.AutoSize = true;
            this.name3lbl.Location = new System.Drawing.Point(360, 90);
            this.name3lbl.Text = "Name3";
            this.Controls.Add(this.name3lbl);

            this.name4lbl.AutoSize = true;
            this.name4lbl.Location = new System.Drawing.Point(390, 90);
            this.name4lbl.Text = "Name4";
            this.Controls.Add(this.name4lbl);

            this.name5lbl.AutoSize = true;
            this.name5lbl.Location = new System.Drawing.Point(420, 90);
            this.name5lbl.Text = "Name5";
            this.Controls.Add(this.name5lbl);

            this.name6lbl.AutoSize = true;
            this.name6lbl.Location = new System.Drawing.Point(450, 90);
            this.name6lbl.Text = "Name6";
            this.Controls.Add(this.name6lbl);

            this.name7lbl.AutoSize = true;
            this.name7lbl.Location = new System.Drawing.Point(480, 90);
            this.name7lbl.Text = "Name7";
            this.Controls.Add(this.name7lbl);

            this.name8lbl.AutoSize = true;
            this.name8lbl.Location = new System.Drawing.Point(510, 90);
            this.name8lbl.Text = "Name8";
            this.Controls.Add(this.name8lbl);

            this.name9lbl.AutoSize = true;
            this.name9lbl.Location = new System.Drawing.Point(540, 90);
            this.name9lbl.Text = "Name9";
            this.Controls.Add(this.name9lbl);

            this.name10lbl.AutoSize = true;
            this.name10lbl.Location = new System.Drawing.Point(570, 90);
            this.name10lbl.Text = "Name10";
            this.Controls.Add(this.name10lbl);

            this.name11lbl.AutoSize = true;
            this.name11lbl.Location = new System.Drawing.Point(600, 90);
            this.name11lbl.Text = "Name11";
            this.Controls.Add(this.name11lbl);

            this.name12lbl.AutoSize = true;
            this.name12lbl.Location = new System.Drawing.Point(630, 90);
            this.name12lbl.Text = "Name12";
            this.Controls.Add(this.name12lbl);

            this.name13lbl.AutoSize = true;
            this.name13lbl.Location = new System.Drawing.Point(660, 90);
            this.name13lbl.Text = "Name13";
            this.Controls.Add(this.name13lbl);

            this.name14lbl.AutoSize = true;
            this.name14lbl.Location = new System.Drawing.Point(690, 90);
            this.name14lbl.Text = "Name14";
            this.Controls.Add(this.name14lbl);

            this.name15lbl.AutoSize = true;
            this.name15lbl.Location = new System.Drawing.Point(720, 90);
            this.name15lbl.Text = "Name15";
            this.Controls.Add(this.name15lbl);

            this.name16lbl.AutoSize = true;
            this.name16lbl.Location = new System.Drawing.Point(750, 90);
            this.name16lbl.Text = "Name16";
            this.Controls.Add(this.name16lbl);

            this.name17lbl.AutoSize = true;
            this.name17lbl.Location = new System.Drawing.Point(780, 90);
            this.name17lbl.Text = "Name17";
            this.Controls.Add(this.name17lbl);

            this.name18lbl.AutoSize = true;
            this.name18lbl.Location = new System.Drawing.Point(810, 90);
            this.name18lbl.Text = "Name18";
            this.Controls.Add(this.name18lbl);

            this.name19lbl.AutoSize = true;
            this.name19lbl.Location = new System.Drawing.Point(840, 90);
            this.name19lbl.Text = "Name19";
            this.Controls.Add(this.name19lbl);

            this.name20lbl.AutoSize = true;
            this.name20lbl.Location = new System.Drawing.Point(870, 90);
            this.name20lbl.Text = "Name20";
            this.Controls.Add(this.name20lbl);
        }

        #endregion
    }
}

