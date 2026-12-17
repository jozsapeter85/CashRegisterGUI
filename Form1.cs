namespace CashRegisterGUI
{
    public partial class FrmCashRegister : Form
    {
        public int db = 0;
        public int cost;
        public int payed;
        public int remains;
        public int change; 
        public FrmCashRegister()
        {
            InitializeComponent();
            btnexit.Click += Btnexit_Click;
            btnadd.Click += Btnadd_Click;
            btnpay.Click += Btnpay_Click;
        }

        private void Btnpay_Click(object? sender, EventArgs e)
        {
            if (lsxitems.Items.Count == 0) 
            {
                MessageBox.Show(
                   icon: MessageBoxIcon.Error,
                   caption: "hiba",
                   text: "nincs mit kifizetni!",
                   buttons: MessageBoxButtons.OK
                   );
                return;
            }
            if (!isconvertible)
            {
                MessageBox.Show(
                   icon: MessageBoxIcon.Error,
                   caption: "hiba",
                   text: "hibás érték!",
                   buttons: MessageBoxButtons.OK
                   );
                return;
            }
            remains =cost - payed; 
            change = payed - cost;
            if (cost > payed)
            {
                lblchange.Text = $"még {remains} ft hiányzik"
                ;
            }
            else 
            {
                lblchange.Text = $"visszajáró: {change} ft";
            }
        }

        private void Btnadd_Click(object? sender, EventArgs e)
        {
            if (tbname.Text==""||nudcost==null) 
            {
                MessageBox.Show(
                    icon:MessageBoxIcon.Error,
                    caption:"hiba",
                    text:"valamelyik érték hiányzik!",
                    buttons:MessageBoxButtons.OK
                    );
                return;
            }
            lsxitems.Items.Add($"{tbname.Text}-{nudcost.Value} ft");
            db++;
            cost += (int)nudcost.Value;
            lblcount.Text = $"tételek száma: {db}";
            lblowed.Text =$"összesen: {cost} ft";
            if (cost >= 10000) 
            {
                lblowed.ForeColor = Color.Green;
            }
            tbname.Text = string.Empty;

        }

        private void Btnexit_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
        
        public bool isconvertible
            => int.TryParse(tbpayed.Text, out payed);
    }
}
