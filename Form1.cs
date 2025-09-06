using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyExpenseTracker
{
    public partial class Form1 : Form
    {
        ListViewItem Row;
        int IncomeAmount ;
        int ExpenseAmount;
       
        int totalIncomeAmount;
        int totalExpenseAmount;
        int totalBalance = 0;

        public Form1()
        {
            InitializeComponent();
        }



        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIncomeName.Text))
            {
                MessageBox.Show("Enter Income Name First! ");

            }
            else if (string.IsNullOrWhiteSpace(txtIncomeAmount.Text))
            {
                MessageBox.Show("Enter Income Amount First! ");
            }
            else
            {
                if (int.TryParse(txtIncomeAmount.Text, out IncomeAmount))
                {
                    Row = new ListViewItem(new[] {txtIncomeName.Text,
                    IncomeAmount.ToString() , dateTimePicker1.Text , dateTimePicker2.Text});
                    list.Items.Add(Row);
                    Row.ImageIndex = 0;
                    IncomeAmount+=IncomeAmount;
                }
                else
                {
                    MessageBox.Show("Please enter a valid amount.");
                }
            }

            Reset(txtIncomeName, txtIncomeAmount, dateTimePicker1, dateTimePicker2);
            Update(list);
        }

        void Reset(TextBox text1, TextBox text2, DateTimePicker Date1, DateTimePicker Date2 , ComboBox box=null)
        {
            text1.Clear();
            text2.Clear();
            Date1.Value = DateTime.Now;
            Date2.Value = DateTime.Now;


            if (box != null)
            {
               box.SelectedItem = null;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Delete(list);
            Update(list);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (list.SelectedItems.Count > 0)
            {
                Row = list.SelectedItems[0];
                if (!string.IsNullOrWhiteSpace(txtIncomeName.Text))
                {
                    Row.SubItems[0].Text = txtIncomeName.Text;

                }
                if (!string.IsNullOrWhiteSpace(txtIncomeAmount.Text))
                {
                    Row.SubItems[1].Text = txtIncomeAmount.Text;

                }

                Reset(txtIncomeName, txtIncomeAmount, dateTimePicker1, dateTimePicker2);
                Update(list);
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to clear all items ?",
                "confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
               == DialogResult.Yes)
            {
                list.Items.Clear();
                Reset(txtIncomeName, txtIncomeAmount, dateTimePicker1, dateTimePicker2);
            }
        }

        private void btnAddExpenses_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItem.Text))
            {
                MessageBox.Show("Enter Item First !!");
            }
            if (string.IsNullOrWhiteSpace(txtExpenseAmount.Text))
            {
                MessageBox.Show("Enter Amount First !!");
            }
            else
            {
                if (int.TryParse(txtExpenseAmount.Text, out ExpenseAmount))
                {
                    Row = new ListViewItem(new[] {txtItem.Text, ExpenseAmount.ToString() ,comboCatigory.SelectedItem.ToString(),
                   dateTimePicker3.Text , dateTimePicker4.Text});
                    ExpenseslistView.Items.Add(Row);
                    Row.ImageIndex = 1;
                    
                  
                }

            }
            Reset(txtItem, txtExpenseAmount, dateTimePicker3, dateTimePicker4, comboCatigory);
            Update(ExpenseslistView);

        }

        private void btnEdit2_Click(object sender, EventArgs e)
        {

            if (ExpenseslistView.SelectedItems.Count > 0)
            {
                Row = ExpenseslistView.SelectedItems[0];
                if (!string.IsNullOrWhiteSpace(txtItem.Text))
                {
                    Row.SubItems[0].Text = txtItem.Text;

                }
                if (!string.IsNullOrWhiteSpace(txtExpenseAmount.Text))
                {
                    Row.SubItems[1].Text = txtExpenseAmount.Text;

                }
                if (comboCatigory.SelectedItem != null)
                {
                    Row.SubItems[2].Text = comboCatigory.SelectedItem.ToString();

                }
              
                Reset(txtItem, txtExpenseAmount, dateTimePicker3, dateTimePicker4, comboCatigory);
                Update(ExpenseslistView);
            }
        }

        void Delete(ListView list1)
        {

            for (int i = list1.SelectedItems.Count - 1; i >= 0; i--)
            {
                if (list1.SelectedItems.Count > 0)
                {
                   list1.Items.Remove(list1.SelectedItems[i]);
                }
            }
        }

        private void btnDelete2_Click(object sender, EventArgs e)
        {
            Delete(ExpenseslistView);
            Update(ExpenseslistView);
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure you want to clear all items ?",
                "confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
               == DialogResult.Yes)
            {
               ExpenseslistView.Items.Clear();
                Reset(txtItem,txtExpenseAmount, dateTimePicker3, dateTimePicker4, comboCatigory);
            }
        }

       int Update(ListView list1)
        {
            int total = 0;
            foreach (ListViewItem item in list1.Items)
            {
               
                int amount;
                if (int.TryParse(item.SubItems[1].Text, out amount))
                {
                    total += amount;
                   
                }
            }
            return total;
        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void lblTotalIncom_Click(object sender, EventArgs e)
        {

            totalIncomeAmount = Update(list);   
            lblTotalIncom.Text = totalIncomeAmount.ToString();
        }

        private void lblTotalExpence_Click(object sender, EventArgs e)
        {
           totalExpenseAmount = Update(ExpenseslistView);
            lblTotalExpence.Text = totalExpenseAmount.ToString();

        }

        private void lblTotalBalance_Click(object sender, EventArgs e)
        {
            totalBalance = totalIncomeAmount - totalExpenseAmount;
            lblTotalBalance.Text = totalBalance.ToString();
            dateTimePicker5.Value = DateTime.Now;
            dateTimePicker6.Value = DateTime.Now;
            dateTimePicker7.Value = DateTime.Now;
           
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
