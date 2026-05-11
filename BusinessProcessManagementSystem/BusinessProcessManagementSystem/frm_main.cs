using BusinessProcessManagementSystem.Accounts;
using BusinessProcessManagementSystem.Archive;
using BusinessProcessManagementSystem.Employee;
using BusinessProcessManagementSystem.Purches;
using BusinessProcessManagementSystem.sales;
using BusinessProcessManagementSystem.Sales;
using BusinessProcessManagementSystem.Setting;
using BusinessProcessManagementSystem.Stores;
using BusinessProcessManagementSystem.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BusinessProcessManagementSystem
{
    public partial class frm_main : Form
    {
       public static frm_main FrmMain;
        Boolean Netif = true;
        public frm_main()
        {
            InitializeComponent();
            FrmMain = this;
        }
        public void openForm(Form frmName, ToolStripButton btn_closepage)
        {

            //String str=frmName.Name;
            //var z = Application.OpenForms[str];
            //if (z == null)
            //{
            //    Form frm=new Form();
            //    frm=frmName;
            //    TabPage tabPage = new TabPage(frm.Text);
            //    TabControl1.TabPages.Add(tabPage);
            //    TabControl1.SelectedTab = tabPage;

            //}else
            //{
            //    TabControl1.TabPages[z].Select();
            //}
            FormPanel.BringToFront();
            foreach (TabPage page in TabControl1.TabPages)
            {
                if (page.Text == frmName.Text)
                {
                    TabControl1.SelectedTab = page;
                    return;
                }
            }
            TabPage tabPage = new TabPage(frmName.Text);
            TabControl1.TabPages.Add(tabPage);
            TabControl1.SelectedTab = tabPage;


            btn_closepage.Click += (sender, e) =>
            {

                TabControl1.TabPages.Remove(tabPage);
                if (TabControl1.TabPages.Count == 0)
                HomePanel.BringToFront();

             };

            frmName.TopLevel = false;
            frmName.Parent = tabPage;
            frmName.FormBorderStyle = FormBorderStyle.None;
            frmName.Dock = DockStyle.Fill;
            frmName.Show();

        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            labTime.Text = DateTime.Now.ToString("hh:mm:ss tt");
            labDate.Text = DateTime.Now.ToString("yyyy-MM-dd");


        }

        private void frm_main_Load(object sender, EventArgs e)
        {
            labTimeInLogen.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }

        private void labNotification_Click(object sender, EventArgs e)
        {

        }
        //فتح شاشة حسابات المستخدمين
        private void btnUserAccount_Click(object sender, EventArgs e)
        {
            frmUserAccounts frm= new frmUserAccounts(); 
            openForm(frm,frm.btnClose);  

        }
        //فتح شاشة دليل الفروع
        private void btnBranches_Click(object sender, EventArgs e)
        {
            FrmBranches frm= new FrmBranches();
            openForm(frm, frm.btnClose);
        }
        //فتح شاشة بيانات الشركة
        private void btnCompanyInfo_Click(object sender, EventArgs e)
        {
            FrmCompany frm = new FrmCompany();
            openForm(frm, frm.btnClose);
        }
        //فتح شاشة دليل العملات
        private void btnCurrencies_Click(object sender, EventArgs e)
        {
            FrmCurrencies frm= new FrmCurrencies();
            openForm(frm, frm.btnClose);
        }
        //فتح شاشة الحسابات الختامية
        private void btnReportType_Click(object sender, EventArgs e)
        {
            FrmFinalAccounts frm= new FrmFinalAccounts();
            openForm(frm, frm.btnClose);
        }
        //فتح شاشة الفترات المحاسبية
        private void btnDurations_Click(object sender, EventArgs e)
        {
            FrmFinancialYears frm= new FrmFinancialYears();
            openForm(frm, frm.btnClose);
        }
        //فتح شاشة مجموعات الحسابات
        private void btnAccountGroups_Click(object sender, EventArgs e)
        {
            FrmAccountGroups frm= new FrmAccountGroups();
            openForm(frm, frm.btnClose);
        }

        private void btnChangePassowrd_Click(object sender, EventArgs e)
        {
            FrmChangeUserPassword frm= new FrmChangeUserPassword();
            frm.ShowDialog();
        }
        //فتح الآله الحاسبة
        private void btn_calc_Click(object sender, EventArgs e)
        {
            Process.Start("calc.exe");
        }
        //فتح شاشة دليل الحسابات
        private void btnAccounts_Click(object sender, EventArgs e)
        {
            FrmAccounts frm= new FrmAccounts();
            openForm(frm, frm.btnClose);
        }
        //فتح شاشة دليل مراكز التكلفة
        private void btnCostCenter_Click(object sender, EventArgs e)
        {
            FrmCostCenter frm= new FrmCostCenter();
            openForm(frm, frm.btnClose);
        }
        //فتح شاشة دليل  الصناديق
        private void btnMonyboxes_Click(object sender, EventArgs e)
        {
            FrmMoneyBoxes frm = new FrmMoneyBoxes();
            openForm(frm, frm.btnClose);
        }
        //فتح شاشة دليل  البنوك
        private void btnBanks_Click(object sender, EventArgs e)
        { FrmBanks frm= new FrmBanks();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة دليل  المخازن
        private void btnStores_Click(object sender, EventArgs e)
        {
            FrmStores frm= new FrmStores();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة دليل  الموردين
        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            FrmSuppliers frm = new FrmSuppliers();
            openForm(frm, frm.btnClose);
        }
        //فتح شاشة دليل  العملاء
        private void btnCustomers_Click(object sender, EventArgs e)
        {
            FrmCustomers frm = new FrmCustomers();
            openForm(frm, frm.btnClose);
        }
        //فتح شاشة دليل  الموظفين
        private void btnEmployees_Click(object sender, EventArgs e)
        {
            FrmEmployees frm= new FrmEmployees();
            openForm(frm,frm.btnClose);
        }
        //فتح شاشة دليل  الاقسام

        private void btnDepartments_Click(object sender, EventArgs e)
        {
            FrmDepartments frm= new FrmDepartments();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة دليل  الوظائف

        private void btnJobs_Click(object sender, EventArgs e)
        {
            FrmJobs frm= new FrmJobs();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة دليل  الاجازات والاذونات

        private void btnLeaves_Click(object sender, EventArgs e)
        {
            FrmLeaves frm= new FrmLeaves();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة دليل  الأصناف

        private void btnItems_Click(object sender, EventArgs e)
        {
            FrmItems frm= new FrmItems();
            openForm(frm, frm.btnClose);

        }
        //إغلاق البرنامج

        private void btnClosProgram_Click(object sender, EventArgs e)
        { if(MessageBox.Show("هل تود إغلاق النظام","إغلاق",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
            Application.Exit();
        }
        //فتح شاشة وحدات الأصناف

        private void btnUnits_Click(object sender, EventArgs e)
        {
            FrmItemUnits f= new FrmItemUnits();
            f.Show(this);
        }
        //فتح شاشة مجموعات الأصناف

        private void btnItemGroup_Click(object sender, EventArgs e)
        {
            frmItemGroups frm= new frmItemGroups();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة  أضافة الارصدة الافتتاحية

        private void btnStartBalances_Click(object sender, EventArgs e)
        {
            FrmStartBalances frm= new FrmStartBalances();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة  تقارير الارصدة الافتتاحية

        private void btnStartBalanceReport_Click(object sender, EventArgs e)
        {
            FrmStartBalancesReport frm= new FrmStartBalancesReport();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة  سند قبض

        private void btnGabthSnd_Click(object sender, EventArgs e)
        {
            FrmGabthSnd frm= new FrmGabthSnd();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة سند صرف 

        private void btnSarfSnd_Click(object sender, EventArgs e)
        {
            FrmSarfSnd frm = new FrmSarfSnd();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة تقرير اسناد الصرف والقبض 

        private void btnSandReports_Click(object sender, EventArgs e)
        {
            FrmSndReport frm=new FrmSndReport();
            openForm(frm, frm.btnClose);
        }

        //فتح شاشة  القيود اليومية 
        private void btnDailyGaid_Click(object sender, EventArgs e)
        {
            FrmDailyGaid frm= new FrmDailyGaid();
            openForm(frm, frm.btnClose);

        }

        //فتح شاشة  تقرير  كشف حساب تفصيلي 
        private void btnKashefHesab_Click(object sender, EventArgs e)
        {
            FrmKashfHesab frm = new FrmKashfHesab();
            openForm(frm, frm.btnClose);
        }
        //فتح شاشة  تقرير  اليومية العامه 
        private void btnGeneralDiary_Click(object sender, EventArgs e)
        {
            FrmJournal frm= new FrmJournal();
            openForm(frm, frm.btnClose);


        }
        //فتح شاشة  تقرير  ارصدة الحسابات 
        private void btnBalances_Click(object sender, EventArgs e)
        {
            FrmAccountBalancesReport frm= new FrmAccountBalancesReport();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة  تقرير  حركة الصناديق والبنوك 
        private void btnBoxesAndBanksReport_Click(object sender, EventArgs e)
        {
            FrmFundMovementsReport frm= new FrmFundMovementsReport();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة  تقرير  مراكز التكلفة  
        private void btnCostCenterReport_Click(object sender, EventArgs e)
        {
            FrmCostCenterReport frm= new FrmCostCenterReport();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة  قائمة الدخل   

        private void btnIncomeList_Click(object sender, EventArgs e)
        {
            FrmIncomeList frm= new FrmIncomeList();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة  ميزان المراجعة   

        private void btnTrialBalances_Click(object sender, EventArgs e)
        {
            FrmTrialBalances frm = new FrmTrialBalances();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة  قائمة المركز المالي   

        private void btnFinancialCenter_Click(object sender, EventArgs e)
        {
            FrmFinancialStatement frm= new FrmFinancialStatement();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة  تحصيل الشيكات الواردة   

        private void btnInComingChecks_Click(object sender, EventArgs e)
        {
            FrmInComingchecks frm= new FrmInComingchecks();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة استحقاق الشيكات الصادرة   

        private void btnOutGoningChecks_Click(object sender, EventArgs e)
        { FrmOutGoningchecks frm = new FrmOutGoningchecks();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة ترحيل المستندات   

        private void btnPostingDocuments_Click(object sender, EventArgs e)
        {
            FrmPostDocuments frm= new FrmPostDocuments();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة الغاء ترحيل المستندات   

        private void btnCancelPosting_Click(object sender, EventArgs e)
        {
            FrmPostCancel frm= new FrmPostCancel();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة الورديات والمناوبات     

        private void btnShifts_Click(object sender, EventArgs e)
        {
            FrmShifts frm= new FrmShifts();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة  تسجيل الخضور والانصراف    

        private void btnCheckInOut_Click(object sender, EventArgs e)
        {
            FrmCheckInOut frm = new FrmCheckInOut();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة استيراد حركة الحضور والانصراف    

        private void btnImportFrom_Click(object sender, EventArgs e)
        {
            FrmImportFrom frm= new FrmImportFrom();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة تقرير حركة الحضور والانصراف تفصيلي    

        private void btnAttendanceReport_Click(object sender, EventArgs e)
        {
            FrmAttendanceReport frm = new FrmAttendanceReport();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة تقرير اجمالي حركة الحضور والانصراف     

        private void btnTotalAttendanceReport_Click(object sender, EventArgs e)
        {
            FrmTotalAttendanceReport frm= new FrmTotalAttendanceReport();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة تسجيل الاجازات والاذونات     

        private void btnLeaveRegistration_Click(object sender, EventArgs e)
        {
            FrmLeaveRegistration frm = new FrmLeaveRegistration();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة تقرير الاجازات والاذونات     

        private void btnLeavesReport_Click(object sender, EventArgs e)
        {
            FrmLeavesReport frm= new FrmLeavesReport();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة تقرير المرتبات التي تم صرفها        

        private void btnPaidSalariesReport_Click(object sender, EventArgs e)
        {
            FrmPaidSalariesReport frm=new FrmPaidSalariesReport();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة تقرير المرتبات         

        private void btnSalariesReport_Click(object sender, EventArgs e)
        {
            FrmSalariesReport frm = new FrmSalariesReport();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة تقرير الاستحقاقات والاستقطاعات        

        private void btnBenefitsDeductionsReport_Click(object sender, EventArgs e)
        {
            FrmBenefitsDeductionsReport frm =new FrmBenefitsDeductionsReport();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة تسجيل استقطاع او استحقاق        

        private void btnBenefitsDeductionsRegistration_Click(object sender, EventArgs e)
        {
            FrmBenefitsDeductionsRegistration frm=new FrmBenefitsDeductionsRegistration();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة دليل الاستحقاقات والاستقطاعات        

        private void btnBenefitsDeductions_Click(object sender, EventArgs e)
        {
            FrmBenefitsDeductions frm =new FrmBenefitsDeductions();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة دليل الملفات        

        private void btnFilesTree_Click(object sender, EventArgs e)
        {
            FrmArchive frm=new FrmArchive();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة اضافة ملف        

        private void btnAddFiles_Click(object sender, EventArgs e)
        {
            FrmAddFiles frm=new FrmAddFiles();
            openForm(frm, frm.btnClose);

        }
        //اظهار بانل شاشةالتنبيهات      

        private void btnNotification_Click(object sender, EventArgs e)
        {
            if (Netif == true)
            {
                HomePanel.BringToFront();
                NotiPanel.Visible = true;
                Netif = false;

            }
            else
            { if (TabControl1.TabPages.Count > 0)
                {
                    NotiPanel.Visible = false;
                    Netif = true;
                    FormPanel.BringToFront();
                }else
                {
                    NotiPanel.Visible = false;
                    Netif = true;
                }
            }
        }
        //فتح شاشة  تفعيل الصناديق والبنوك للمستخدمين        

        private void btnFundActivation_Click(object sender, EventArgs e)
        {
            FrmFundActivation frm=new FrmFundActivation();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة  صلاحيات المستخدمين        

        private void btnUserRoles_Click(object sender, EventArgs e)
        {
            FrmUserAccountRoles frm=new FrmUserAccountRoles();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة  تقرير حركة المستخدمين        

        private void btnUserMovReport_Click(object sender, EventArgs e)
        {
             FrmUser_MoveReport frm=new FrmUser_MoveReport();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة البيانات الافتتراضيه والمتغيرات العامه        

        private void btnDefaultData_Click(object sender, EventArgs e)
        {
            FrmDefaultData frm=new FrmDefaultData();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة  الحسابات والمجموعات الرئيسيه        

        private void btnMainAccountsGroups_Click(object sender, EventArgs e)
        {
            FrmMainAccountsGroups frm=new FrmMainAccountsGroups();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة اعدادات الحسابات        

        private void FrmAccountsSetting_Click(object sender, EventArgs e)
        {
            FrmAccountConnecting frm=new FrmAccountConnecting();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة تسوية تكلفة المخزون        

        private void btnCostAdjustment_Click(object sender, EventArgs e)
        {
            FrmCostAdjustment frm = new FrmCostAdjustment();
            openForm(frm, frm.btnClose);


        }
        //فتح شاشة  تواريخ الاصناف        

        private void btnItemExpireDates_Click(object sender, EventArgs e)
        {
            FrmItemExpireDates frm=new FrmItemExpireDates();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة  تقرير الاصناف التي وصلت حد الطلب        

        private void btnItemLimitDemand_Click(object sender, EventArgs e)
        {
            FrmItemLimitDemand frm =new FrmItemLimitDemand();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة  تقرير حركة الاصناف        

        private void btnItemMovements_Click(object sender, EventArgs e)
        {
            FrmItemMovements frm=new FrmItemMovements();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة توزيع الاصناف على الرفوف        

        private void btnItemOnShelfs_Click(object sender, EventArgs e)
        {
            FrmItemOnShelfs frm =new FrmItemOnShelfs();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة تسعيرة الأصناف        

        private void btnNewPrices_Click(object sender, EventArgs e)
        {
            FrmNewPrices frm=new FrmNewPrices();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة المخزون الافتتاحي        

        private void btnOpenStoreBalances_Click(object sender, EventArgs e)
        {
            FrmOpenStoreBalances frm =new FrmOpenStoreBalances();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة تقرير الارصدة الافتتاحيه للمخزون        

        private void btnOpenStoreBalancesRpt_Click(object sender, EventArgs e)
        {
            FrmOpenStoreBalancesRpt frm=new FrmOpenStoreBalancesRpt();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة تسوية كميات المخزون        

        private void btnQuantityAdjustment_Click(object sender, EventArgs e)
        {
            FrmQuantityAdjustment frm =new FrmQuantityAdjustment();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة تقرير ازامر الصرف المخزني        

        private void btnSarfOrderReport_Click(object sender, EventArgs e)
        {
            FrmSarfOrderReport frm =new FrmSarfOrderReport();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة دليل الرفوف        

        private void btnShelfs_Click(object sender, EventArgs e)
        {
            FrmShelfs frm=new FrmShelfs();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة تقرير الاصناف الراكدة        

        private void btnStaticItems_Click(object sender, EventArgs e)
        {
            FrmStaticItems frm = new FrmStaticItems();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة تقرير  تسوية المخزون        

        private void btnStoreAdjustmentReport_Click(object sender, EventArgs e)
        {
            FrmStoreAdjustmentReport frm=new FrmStoreAdjustmentReport();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة تقرير أرصدة المخازن        

        private void btnStoreBalancesReport_Click(object sender, EventArgs e)
        {
            FrmStoreBalancesReport frm=new FrmStoreBalancesReport();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة تقرير  تكلفة المخزون        

        private void btnStoreCostReport_Click(object sender, EventArgs e)
        {
            FrmStoreCostReport frm=new FrmStoreCostReport();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشة تقرير   الاستلام المخزني        

        private void btnStoreReceiptReport_Click(object sender, EventArgs e)
        {
            FrmStoreReceiptReport frm=new FrmStoreReceiptReport();
            openForm(frm, frm.btnClose);

        }
        //فتح شاشةالاستلام المخزني        

        private void btnStoreReceipts_Click(object sender, EventArgs e)
        {
            FrmStoreReceipts frm =new FrmStoreReceipts();
            openForm(frm, frm.btnClose);

        }
        //فتح  شاشة امر صرف مخزني        

        private void btnStoreSarfOrder_Click(object sender, EventArgs e)
        {
            FrmStoreSarfOrder frm=new FrmStoreSarfOrder();
            openForm(frm, frm.btnClose);

        }
        //فتح  شاشة تقرير التحويلات المخزنيه        

        private void btnStoreTransferReport_Click(object sender, EventArgs e)
        {
            FrmStoreTransferReport frm=new FrmStoreTransferReport();
            openForm(frm, frm.btnClose);

        }
        //فتح  شاشة  التحويل المخزني        

        private void btnStoreTransfers_Click(object sender, EventArgs e)
        {
            FrmStoreTransfers frm=new FrmStoreTransfers();
            openForm(frm, frm.btnClose);

        }
        //فتح  شاشة  امر توريد المخزني        

        private void btnTawreedOrder_Click(object sender, EventArgs e)
        {
            FrmTawreedOrder frm=new FrmTawreedOrder();
            openForm(frm, frm.btnClose);

        }
        //فتح  شاشة  تقرير اوامر التوريد المخزني        

        private void btnTawreedOrderReport_Click(object sender, EventArgs e)
        {
            FrmTawreedOrderReport frm=new FrmTawreedOrderReport();
            openForm(frm, frm.btnClose);

        }
        //فتح  شاشة  فاتورة مشتريات        

        private void btnBuyBill_Click(object sender, EventArgs e)
        {
            FrmBuyBill frm=new FrmBuyBill();
            openForm(frm, frm.btnClose);

        }

        private void btnRebuyBill_Click(object sender, EventArgs e)
        {
            FrmRebuyBill frm=new FrmRebuyBill();
            openForm(frm, frm.btnClose);

        }

        private void btnBuyReBuyBills_Click(object sender, EventArgs e)
        {
            FrmBuyReBuyBills frm=new FrmBuyReBuyBills();
            openForm(frm, frm.btnClose);

        }

        private void btnPurchaseReport_Click(object sender, EventArgs e)
        {
            FrmPurchaseReport frm=new FrmPurchaseReport();
            openForm(frm, frm.btnClose);

        }

        private void btnItemPruchasReport_Click(object sender, EventArgs e)
        {
            FrmItemPruchasReport frm=new FrmItemPruchasReport();
            openForm(frm, frm.btnClose);

        }

        private void btnSaleBill_Click(object sender, EventArgs e)
        {
            FrmSaleBill frm = new FrmSaleBill();
            openForm(frm, frm.btnClose);

        }

        private void btnReSaleBill_Click(object sender, EventArgs e)
        {
            FrmReSaleBill frm=new FrmReSaleBill();
            openForm(frm, frm.btnClose);

        }

        private void btnSaleReSaleBills_Click(object sender, EventArgs e)
        {
            FrmSaleReSaleBills frm= new FrmSaleReSaleBills();
            openForm(frm, frm.btnClose);

        }

        private void btnOfferInvoice_Click(object sender, EventArgs e)
        {
            FrmOfferInvoice frm=new FrmOfferInvoice();
            openForm(frm, frm.btnClose);

        }

        private void btnOffers_Click(object sender, EventArgs e)
        {
            FrmOffers frm=new FrmOffers();
            openForm(frm, frm.btnClose);

        }

        private void HomePanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel_Side_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void labDate_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_logout_Click(object sender, EventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void labTime_Click(object sender, EventArgs e)
        {

        }

        private void TopPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void الإعداداتوالتهيئهToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void البياناتالأساسيةToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator7_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator8_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator4_Click(object sender, EventArgs e)
        {

        }

        private void الإعداداتالعامةToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator9_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator10_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator5_Click(object sender, EventArgs e)
        {

        }

        private void إدارةقواعدالبياناتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator6_Click(object sender, EventArgs e)
        {

        }

        private void إقفالقاعدةالبياناتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void المستخدمينToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator2_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator3_Click(object sender, EventArgs e)
        {

        }

        private void الحساباتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void المدخلاتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator38_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator22_Click(object sender, EventArgs e)
        {

        }

        private void العملياتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator39_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator23_Click(object sender, EventArgs e)
        {

        }

        private void التقاريرToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator24_Click(object sender, EventArgs e)
        {

        }

        private void القوائمالماليةToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator25_Click(object sender, EventArgs e)
        {

        }

        private void إدارةالشيكاتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator26_Click(object sender, EventArgs e)
        {

        }

        private void إدارةالترحيلاتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void المخزونToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void المدخلاتToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator34_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator35_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator30_Click(object sender, EventArgs e)
        {

        }

        private void العملياتToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator36_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator37_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator31_Click(object sender, EventArgs e)
        {

        }

        private void التقاريرToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator40_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator41_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator32_Click(object sender, EventArgs e)
        {

        }

        private void ارصدةالمخزونToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator33_Click(object sender, EventArgs e)
        {

        }

        private void حركةالمخزونToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator42_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator43_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator44_Click(object sender, EventArgs e)
        {

        }

        private void المشترياتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator20_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator21_Click(object sender, EventArgs e)
        {

        }

        private void المبيعاتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator17_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator18_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator19_Click(object sender, EventArgs e)
        {

        }

        private void تقريرالمبيعاتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void الرسمالبيانيلحركةالمبيعاتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void تقريرالأرباحمنالأصنافToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void تقريرتواريخاستحقاقالفواتيرToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void تقريرضريبةالقيمةالمضافةToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void شؤونالموظفينToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator12_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator13_Click(object sender, EventArgs e)
        {

        }

        private void الحضوروالأنصرافToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator29_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator14_Click(object sender, EventArgs e)
        {

        }

        private void الإجازاتوالأذوناتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator27_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator15_Click(object sender, EventArgs e)
        {

        }

        private void الأستحقاقاتوالأستقطاعاتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator28_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator16_Click(object sender, EventArgs e)
        {

        }

        private void الأجوروالمرتباتToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void الارشيفToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator11_Click(object sender, EventArgs e)
        {

        }

        private void MainPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void NotiPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel11_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void toolStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void panel10_Paint(object sender, PaintEventArgs e)
        {

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripLabel1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripSeparator45_Click(object sender, EventArgs e)
        {

        }

        private void BottomPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void labTimeInLogen_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void labFinancialYear_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void labBranch_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void labCompanyName_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FormPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }
    }
}
