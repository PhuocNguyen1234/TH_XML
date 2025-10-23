using System;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Baitap6
{
    public partial class Form1 : Form
    {
        string pathMaster = @"Data\master.xml";
        string pathDetail = @"Data\detail.xml";
        string pathItem = @"Data\item.xml";
        string pathCustomer = @"Data\customer.xml";

        XDocument xMaster, xDetail, xItem, xCustomer;

        public Form1()
        {
            InitializeComponent();
            InitCboOrderNo();
            InitCboCCode();
        }

        void InitCboOrderNo()
        {
            xMaster = XDocument.Load(pathMaster);
            var qr = (from e in xMaster.Descendants("order")
                      orderby e.Attribute("orderno").Value descending
                      select e.Attribute("orderno").Value).Distinct();
            cboOrder.Items.Clear();
            foreach (string s in qr)
                cboOrder.Items.Add(s);
        }

        void InitCboCCode()
        {
            xCustomer = XDocument.Load(pathCustomer);
            var qr = (from e in xCustomer.Descendants("customer")
                      orderby e.Attribute("ccode").Value
                      select e.Attribute("ccode").Value).Distinct();
            cboCCode.Items.Clear();
            foreach (string s in qr)
                cboCCode.Items.Add(s);
        }

        void InitGrid(string header, string width)
        {
            string[] hd = header.Split(',');
            string[] wd = width.Split(',');
            for (int i = 0; i < dgvData.ColumnCount; i++)
            {
                dgvData.Columns[i].HeaderText = hd[i];
                dgvData.Columns[i].Width = int.Parse(wd[i]);
            }
        }

        private void listCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            xCustomer = XDocument.Load(pathCustomer);
            var qr = from i in xCustomer.Descendants("customer")
                     select new
                     {
                         Ccode = i.Attribute("ccode").Value,
                         Cname = i.Attribute("cname").Value,
                         Address = i.Attribute("address").Value
                     };

            dgvData.DataSource = qr.ToList();
            InitGrid("Ccode,Cname,Address", "100,200,300");
            lblTotal.Text = qr.Count() + " khách hàng";
            // Reset combos
            InitCboOrderNo();
            InitCboCCode();
            lblCustomer.Text = "";
            labelNgay.Text = "";
        }

        private void listItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            xItem = XDocument.Load(pathItem);
            var qr = from i in xItem.Descendants("item")
                     select new
                     {
                         Icode = i.Attribute("icode").Value,
                         Iname = i.Attribute("iname").Value,
                         Price = i.Attribute("rate").Value
                     };

            dgvData.DataSource = qr.ToList();
            InitGrid("Icode,Iname,Price", "100,300,150");
            lblTotal.Text = qr.Count() + " mặt hàng";
            // Reset combos
            InitCboOrderNo();
            InitCboCCode();
            lblCustomer.Text = "";
            labelNgay.Text = "";
        }

        private void cboOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboOrder.SelectedItem != null)
            {
                string selectedOrderNo = cboOrder.Text;
                ViewOrderDetail(selectedOrderNo);
                UpdateCCodeFromOrderNo(selectedOrderNo);
            }
        }

        void ViewOrderDetail(string orderno)
        {
            xCustomer = XDocument.Load(pathCustomer);
            xMaster = XDocument.Load(pathMaster);
            xDetail = XDocument.Load(pathDetail);
            xItem = XDocument.Load(pathItem);

            // Tên khách hàng
            var customerName = (from c in xCustomer.Descendants("customer")
                                join m in xMaster.Descendants("order")
                                on c.Attribute("ccode").Value equals m.Attribute("ccode").Value
                                where m.Attribute("orderno").Value == orderno
                                select c.Attribute("cname").Value).FirstOrDefault();

            lblCustomer.Text = customerName ?? "(Không rõ)";

            // Ngày tháng từ master
            var orderDate = (from m in xMaster.Descendants("order")
                             where m.Attribute("orderno").Value == orderno
                             select m.Attribute("date").Value).FirstOrDefault();

            labelNgay.Text = orderDate ?? "(Không rõ)";

            // Chi tiết đơn hàng
            var qr = from d in xDetail.Descendants("item")
                     join i in xItem.Descendants("item")
                     on d.Attribute("icode").Value equals i.Attribute("icode").Value
                     where d.Attribute("orderno").Value == orderno
                     select new
                     {
                         Icode = d.Attribute("icode").Value,
                         Iname = i.Attribute("iname").Value,
                         Qty = d.Attribute("qty").Value,
                         Price = d.Attribute("price").Value,
                         Amount = (int.Parse(d.Attribute("qty").Value) * int.Parse(d.Attribute("price").Value))
                     };

            dgvData.DataSource = qr.ToList();
            InitGrid("Icode,Iname,Qty,Price,Amount", "100,250,80,80,100");

            int total = qr.Sum(x => x.Amount);
            lblTotal.Text = $"Tổng: {total} triệu đồng";
        }

        private void cboCCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCCode.SelectedItem != null)
            {
                string selectedCCode = cboCCode.Text;
                lblCustomer.Text = GetCustomerName(selectedCCode);
                UpdateOrderNoFromCCode(selectedCCode);
            }
        }

        string GetCustomerName(string ccode)
        {
            xCustomer = XDocument.Load(pathCustomer);
            var qr = from e in xCustomer.Descendants("customer")
                     where e.Attribute("ccode").Value == ccode
                     select e.Attribute("cname").Value;
            return qr.FirstOrDefault() ?? "";
        }

        void UpdateCCodeFromOrderNo(string orderNo)
        {
            xMaster = XDocument.Load(pathMaster);
            var ccode = (from m in xMaster.Descendants("order")
                         where m.Attribute("orderno").Value == orderNo
                         select m.Attribute("ccode").Value).FirstOrDefault();
            if (ccode != null)
            {
                cboCCode.SelectedItem = ccode;
            }
        }

        void UpdateOrderNoFromCCode(string ccode)
        {
            xMaster = XDocument.Load(pathMaster);
            var qr = (from m in xMaster.Descendants("order")
                      where m.Attribute("ccode").Value == ccode
                      orderby m.Attribute("orderno").Value descending
                      select m.Attribute("orderno").Value).Distinct();

            cboOrder.Items.Clear();
            foreach (string s in qr)
                cboOrder.Items.Add(s);

            if (cboOrder.Items.Count > 0)
            {
                cboOrder.SelectedIndex = 0;
            }
            else
            {
                dgvData.DataSource = null;
                lblTotal.Text = "Tổng: 0 triệu đồng";
                labelNgay.Text = "(Không rõ)";
                lblCustomer.Text = GetCustomerName(ccode);
            }
        }
    }
}