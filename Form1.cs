using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Food_ManagamentSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializePictureMappings();
        }

        private void InitializePictureMappings()
        {
            // explicit mappings based on the book images; adjust names/prices as needed
            pictureMappings = new Dictionary<string, (string, string)>()
            {
                { "picturebox1", ("Combo Meal A", "89.50") },
                { "picturebox2", ("Combo Meal B", "101.50") },
                { "picturebox3", ("Item 3", "100.50") },
                { "picturebox4", ("Item 4", "111.50") },
                { "picturebox5", ("Item 5", "120.50") },
                { "picturebox6", ("Item 6", "90.50") },
                { "picturebox7", ("Item 7", "101.50") },
                { "picturebox8", ("Item 8", "123.50") },
                { "picturebox9", ("Item 9", "188.00") },
                { "picturebox10", ("Item 10", "680.50") },
                { "picturebox11", ("Item 11", "199.50") },
                { "picturebox12", ("Item 12", "99.00") },
                { "picturebox13", ("Item 13", "190.50") },
                { "picturebox14", ("Item 14", "121.50") },
                { "picturebox15", ("Item 15", "599.50") },
                { "picturebox16", ("Item 16", "91.50") },
                { "picturebox17", ("Item 17", "81.50") },
                { "picturebox18", ("Item 18", "71.50") },
                { "picturebox19", ("Item 19", "211.50") },
                { "picturebox20", ("Item 20", "576.00") },
            };
            // populate name labels if present
            TryPopulateNameLabels();
        }

        private void TryPopulateNameLabels()
        {
            try
            {
                foreach (var kv in pictureMappings)
                {
                    string pname = kv.Key; // e.g., picturebox1
                    var mapping = kv.Value;
                    // try to find a corresponding label field by convention nameNlbl
                    string numStr = new string(pname.Where(char.IsDigit).ToArray());
                    if (int.TryParse(numStr, out int num))
                    {
                        string labelField = "name" + num + "lbl";
                        var field = this.GetType().GetField(labelField, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                        if (field != null)
                        {
                            var lbl = field.GetValue(this) as System.Windows.Forms.Label;
                            if (lbl != null)
                                lbl.Text = mapping.itemName;
                        }
                    }
                }
            }
            catch { }
        }

        // fields used by designer additions
        private System.Windows.Forms.TextBox quantitytxtbox;
        private System.Windows.Forms.TextBox pricetextbox;
        private System.Windows.Forms.TextBox discounttextbox;
        private System.Windows.Forms.TextBox discountedtxtbox;
        private System.Windows.Forms.TextBox itemnametxtbox;
        private System.Windows.Forms.Button buttonCompute;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.PictureBox pictureBox7;
        private System.Windows.Forms.PictureBox pictureBox8;
        private System.Windows.Forms.PictureBox pictureBox9;
        private System.Windows.Forms.PictureBox pictureBox10;
        private System.Windows.Forms.PictureBox pictureBox11;
        private System.Windows.Forms.PictureBox pictureBox12;
        private System.Windows.Forms.PictureBox pictureBox13;
        private System.Windows.Forms.PictureBox pictureBox14;
        private System.Windows.Forms.PictureBox pictureBox15;
        private System.Windows.Forms.PictureBox pictureBox16;
        private System.Windows.Forms.PictureBox pictureBox17;
        private System.Windows.Forms.PictureBox pictureBox18;
        private System.Windows.Forms.PictureBox pictureBox19;
        private System.Windows.Forms.PictureBox pictureBox20;

        private System.Windows.Forms.RadioButton regularRbtn;
        private System.Windows.Forms.RadioButton employeeRbtn;
        private System.Windows.Forms.RadioButton noTaxRbtn;
        private System.Windows.Forms.RadioButton seniorRbtn;
        private System.Windows.Forms.RadioButton discCardRbtn;

        // labels for item names (name1lbl..name20lbl)
        private System.Windows.Forms.Label name1lbl;
        private System.Windows.Forms.Label name2lbl;
        private System.Windows.Forms.Label name3lbl;
        private System.Windows.Forms.Label name4lbl;
        private System.Windows.Forms.Label name5lbl;
        private System.Windows.Forms.Label name6lbl;
        private System.Windows.Forms.Label name7lbl;
        private System.Windows.Forms.Label name8lbl;
        private System.Windows.Forms.Label name9lbl;
        private System.Windows.Forms.Label name10lbl;
        private System.Windows.Forms.Label name11lbl;
        private System.Windows.Forms.Label name12lbl;
        private System.Windows.Forms.Label name13lbl;
        private System.Windows.Forms.Label name14lbl;
        private System.Windows.Forms.Label name15lbl;
        private System.Windows.Forms.Label name16lbl;
        private System.Windows.Forms.Label name17lbl;
        private System.Windows.Forms.Label name18lbl;
        private System.Windows.Forms.Label name19lbl;
        private System.Windows.Forms.Label name20lbl;

        // mapping from picturebox name to (item name, price)
        private Dictionary<string, (string itemName, string price)> pictureMappings;

        private int qty;
        private double price;
        private double discount_amt;

        // helper methods from book
        private void quantityTextbox()
        {
            this.quantitytxtbox.Clear();
            this.quantitytxtbox.Focus();
        }

        private bool TryQuantityPriceConvert()
        {
            // validate quantity and price using TryParse to avoid exceptions
            qty = 0;
            price = 0;
            if (string.IsNullOrWhiteSpace(this.quantitytxtbox.Text) || string.IsNullOrWhiteSpace(this.pricetextbox.Text))
                return false;

            bool okQty = int.TryParse(this.quantitytxtbox.Text, out qty);
            // allow both comma and dot decimal separators by using current culture
            bool okPrice = double.TryParse(this.pricetextbox.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.CurrentCulture, out price)
                           || double.TryParse(this.pricetextbox.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out price);

            return okQty && okPrice;
        }

        private void computation_Formula_and_DisplayData()
        {
            double discounted_amt = (qty * price) - discount_amt;
            this.discounttextbox.Text = discount_amt.ToString("n2");
            this.discountedtxtbox.Text = discounted_amt.ToString("n2");
        }

        public void price_item_TextValue(string itemname, string priceStr)
        {
            this.itemnametxtbox.Text = itemname;
            this.pricetextbox.Text = priceStr;
        }

        // event handlers
        private void buttonCompute_Click(object sender, EventArgs e)
        {
            if (!TryQuantityPriceConvert())
            {
                MessageBox.Show("Invalid quantity or price. Please enter valid values.");
                quantityTextbox();
                return;
            }

            computation_Formula_and_DisplayData();
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            quantityTextbox();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            price_item_TextValue("Combo Meal A", "89.50");
            quantityTextbox();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            price_item_TextValue("Combo Meal B", "101.50");
            quantityTextbox();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            price_item_TextValue("Item 3", "100.50");
            quantityTextbox();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            price_item_TextValue("Item 4", "111.50");
            quantityTextbox();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            price_item_TextValue("Item 5", "120.50");
            quantityTextbox();
        }

        private void genericPictureBox_Click(object sender, EventArgs e)
        {
            // Determine which picturebox and map to a price for the example
            if (!(sender is PictureBox pb)) return;
            string name = pb.Name.ToLower();
            // prefer explicit mapping
            if (pictureMappings != null && pictureMappings.TryGetValue(name, out var mapping))
            {
                price_item_TextValue(mapping.itemName, mapping.price);
            }
            else
            {
                // simple mapping by number found in the name
                string digits = new string(name.Where(char.IsDigit).ToArray());
                if (int.TryParse(digits, out int num))
                {
                    string item = "Item " + num;
                    string priceStr = (80 + num * 3).ToString("F2");
                    price_item_TextValue(item, priceStr);
                }
                else
                {
                    price_item_TextValue("Item", "0.00");
                }
            }
            quantityTextbox();
        }

        // radio button handlers for discounts
        private void regularRbtn_CheckedChanged(object sender, EventArgs e)
        {
            if (regularRbtn.Checked)
            {
                discount_amt = 0.0;
            }
        }

        private void employeeRbtn_CheckedChanged(object sender, EventArgs e)
        {
            if (employeeRbtn.Checked)
            {
                if (!TryQuantityPriceConvert())
                {
                    MessageBox.Show("Enter valid quantity and price before selecting Employee discount.");
                    employeeRbtn.Checked = false;
                    return;
                }
                // 15% discount
                discount_amt = (qty * price) * 0.15;
                computation_Formula_and_DisplayData();
            }
        }

        private void noTaxRbtn_CheckedChanged(object sender, EventArgs e)
        {
            if (noTaxRbtn.Checked)
            {
                discount_amt = 0.0;
            }
        }

        private void seniorRbtn_CheckedChanged(object sender, EventArgs e)
        {
            if (seniorRbtn.Checked)
            {
                if (!TryQuantityPriceConvert())
                {
                    MessageBox.Show("Enter valid quantity and price before selecting Senior discount.");
                    seniorRbtn.Checked = false;
                    return;
                }
                // 30% discount
                discount_amt = (qty * price) * 0.30;
                computation_Formula_and_DisplayData();
            }
        }

        private void discCardRbtn_CheckedChanged(object sender, EventArgs e)
        {
            if (discCardRbtn.Checked)
            {
                if (!TryQuantityPriceConvert())
                {
                    MessageBox.Show("Enter valid quantity and price before selecting Disc Card discount.");
                    discCardRbtn.Checked = false;
                    return;
                }
                discount_amt = (qty * price) * 0.30;
                computation_Formula_and_DisplayData();
            }
        }
    }
}
