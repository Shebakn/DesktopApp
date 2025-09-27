using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        float CalculateToppingsPrice()
        {
            float ToppingsTotalPrice = 0;
            if (chkExtraChees.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkExtraChees.Tag);
            if (chkMushrooms.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkMushrooms.Tag);
            if (chkTomatos.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkTomatos.Tag);
            if (chkOnions.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkOnions.Tag);
            if (chkOlvies.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkOlvies.Tag);
            if (chkGreenPeppers.Checked)
                ToppingsTotalPrice += Convert.ToSingle(chkGreenPeppers.Tag);
            return ToppingsTotalPrice;
        }
        float CalculateCrustTypePrice()
        {
            if (rdThickCrust.Checked)
                return Convert.ToSingle(rdThickCrust.Tag);
            else
                return Convert.ToSingle(rdThinCrust.Tag);
        }
        float CalculateSizePrice()
        {
            if (rdbSmall.Checked)
                return Convert.ToSingle(rdbSmall.Tag);
            else if (rdMadium.Checked)
                return Convert.ToSingle(rdMadium.Tag);
            else
                return Convert.ToSingle(rdLarge.Tag);
        }

        float CalculateTotalPrice()
        {
            return CalculateSizePrice() + CalculateToppingsPrice() + CalculateCrustTypePrice();
        }
        void UpdateTotalPrice()
        {
            labPrice.Text = $"${CalculateTotalPrice()}";
        }
        void UpdateSize()
        {
            UpdateTotalPrice();
            if (rdbSmall.Checked)
            {
                labPizzaSize.Text = rdbSmall.Text;
                return;
            }
            if (rdLarge.Checked)
            {
                labPizzaSize.Text = rdLarge.Text;
                return;
            }
            if (rdMadium.Checked)
            {
                labPizzaSize.Text = rdMadium.Text;
                return;
            }
        }
        
        void UpdateCrust()
        {
            UpdateTotalPrice();
            if (rdThickCrust.Checked)
            {
                labPizzaCrustType.Text = "Thick Crust";
                return;
            }
            if (rdThinCrust.Checked)
            {
                labPizzaCrustType.Text = rdThinCrust.Text;
                return;
            }
        }
        void UpdateWhereToEat()
        {
            UpdateTotalPrice() ;
            if (rdbEatIn.Checked)
            {
                labPizzaWhereToEat.Text = rdbEatIn.Text;
                return;
            }
            if (rdbTakeOut.Checked)
            {
                labPizzaWhereToEat.Text = rdbTakeOut.Text;
                return;
            }
        }
        void UpdateToppings()
        {
            UpdateTotalPrice() ;
            string sToppings = "";

            if (chkExtraChees.Checked)
                sToppings += "Extra Chees";
            if (chkMushrooms.Checked)
                sToppings += ", Mushrooms";
            if (chkTomatos.Checked)
                sToppings += ", Tomatos";
            if (chkOnions.Checked)
                sToppings += ", Onions";
            if (chkOlvies.Checked)
                sToppings += ", Olivis";
            if (chkGreenPeppers.Checked)
                sToppings += ", Green Peppers";

            if(sToppings.StartsWith(", "))
            {
                sToppings = sToppings.Substring(1, sToppings.Length -1).Trim();
            }

            labTopping.Text = sToppings;
        }

        void restForm()
        {
            foreach (Control ctrl in this.Controls)
            {
                ctrl.Enabled = true;
            }
            rdMadium.Checked = true;
            rdbEatIn.Checked = true;
            rdThickCrust.Checked = true;
            btnOrder.Enabled = true;

            chkExtraChees.Checked = false;
            chkMushrooms.Checked = false;
            chkTomatos.Checked = false;
            chkOnions.Checked = false;
            chkOlvies.Checked = false;
            chkGreenPeppers.Checked = false;

            UpdateTotalPrice();
        }
        private void buttonsEnabled(bool status)
        {
            {
                foreach (Control ctrl in this.Controls)
                {
                    // لو الكنترول GroupBox نفتح اللي داخله
                    if (ctrl is GroupBox gb)
                    {
                        foreach (Control c in gb.Controls)
                        {
                            if (c is RadioButton rb)
                            {
                                rb.Enabled = status;
                            }
                            else if (c is CheckBox cb)
                            {
                                cb.Enabled = status;
                            }
                        }
                    }
                }
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Intial Values
            rdMadium.Checked = true;
            rdbEatIn.Checked = true;
            rdThickCrust.Checked = true;
        }

        private void chkSize_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {
            
        }

        private void rdSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rdMadium_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rdLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();   
        }

        private void rdThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rdThickCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void chkExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkTomatos_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void rddEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void rdbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void chkGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOlvies_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOnins_CheckedChanged(object sender, EventArgs e)
        {
        UpdateToppings();
        }

        private void labPizzaSize_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            buttonsEnabled(false);
            if (MessageBox.Show("Do you want to confirm order", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("Order done secussfuly");
                btnOrder.Enabled = false;
                grbToppings.Enabled = false;
                grbPizzaSize.Enabled = false;
                grbWhereToEat.Enabled = false;
                grbCrustType.Enabled = false;
            }
            buttonsEnabled(true);
        }

        private void grToppings_Enter(object sender, EventArgs e)
        {

        }

        private void labPizzaCrustType_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            restForm();
        }

        private void labPizzaWhereToEat_Click(object sender, EventArgs e)
        {
           
        }

        private void labTopping_Click(object sender, EventArgs e)
        {

        }

        private void lapTopping2_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
