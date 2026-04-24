using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

namespace HUERTO_LABEXAM1
{
    // Programmatic MDI MainForm - no Designer required
    public class MainForm : Form
    {
        private MenuStrip menuStrip;
        private ToolStrip toolStrip;
        private ContextMenuStrip contextMenu;

        public MainForm()
        {
            Text = "MainForm";
            Name = "MainForm";
            IsMdiContainer = true;
            WindowState = FormWindowState.Maximized;

            SetupMenus();
            SetupToolStrip();
            SetupContextMenu();
        }

        private void SetupMenus()
        {
            menuStrip = new MenuStrip();

            // Top-level menus
            var posCashier = new ToolStripMenuItem("POS Cashier");
            var posAdministrator = new ToolStripMenuItem("POS Administrator");
            var userAccount = new ToolStripMenuItem("User Account");
            var payroll = new ToolStripMenuItem("Payroll");
            var employeeInfo = new ToolStripMenuItem("Employee Information");
            var reports = new ToolStripMenuItem("Reports");
            var window = new ToolStripMenuItem("Window");

            // POS Cashier items
            var cashier_4JeePOSInc = new ToolStripMenuItem("4Jee POS Inc.");
            var cashier_4JeePOSOrdering = new ToolStripMenuItem("4Jee POS Ordering");
            var cashier_SimplePOS = new ToolStripMenuItem("Simple POS");
            var cashier_Logout = new ToolStripMenuItem("Logout");

            cashier_4JeePOSInc.Click += (s, e) => OpenChildForm<Example2>();
            cashier_4JeePOSOrdering.Click += (s, e) => OpenChildForm<Example4>();
            cashier_SimplePOS.Click += (s, e) => OpenChildForm<Example1>();
            cashier_Logout.Click += (s, e) => this.Close();

            posCashier.DropDownItems.AddRange(new ToolStripItem[]
            {
                cashier_4JeePOSInc,
                cashier_4JeePOSOrdering,
                cashier_SimplePOS,
                cashier_Logout
            });

            // POS Administrator items
            var admin_4JeePOSInc = new ToolStripMenuItem("4JeePOS Inc");
            var admin_4JeePOSOrdering = new ToolStripMenuItem("4JeePOS Ordering");

            admin_4JeePOSInc.Click += (s, e) => OpenChildForm<POS_Admin>();
            admin_4JeePOSOrdering.Click += (s, e) => OpenChildForm<Example4>();

            posAdministrator.DropDownItems.AddRange(new ToolStripItem[]
            {
                admin_4JeePOSInc,
                admin_4JeePOSOrdering
            });

            // User Account
            var userAccountPage = new ToolStripMenuItem("User Account Page");
            userAccountPage.Click += (s, e) => OpenChildForm<User_AccountFrm>();
            userAccount.DropDownItems.Add(userAccountPage);

            // Payroll
            var payrollApp = new ToolStripMenuItem("Payroll Application");
            payrollApp.Click += (s, e) => OpenChildForm<PayrollForm>();
            payroll.DropDownItems.Add(payrollApp);

            // Employee Information
            var empRegistration = new ToolStripMenuItem("Employee Registration Page");
            empRegistration.Click += (s, e) => OpenChildForm<EmployeeRegistrationForm>();
            employeeInfo.DropDownItems.Add(empRegistration);

            // Reports
            var salesReports = new ToolStripMenuItem("Sales Reports");
            var productReports = new ToolStripMenuItem("Product Reports");
            var employeesReports = new ToolStripMenuItem("Employees Reports");
            var payrollReports = new ToolStripMenuItem("Payroll Reports");
            var userReports = new ToolStripMenuItem("User Reports");

            salesReports.Click += (s, e) => OpenChildForm<ReportsPlaceholderForm>();
            productReports.Click += (s, e) => OpenChildForm<ReportsPlaceholderForm>();
            employeesReports.Click += (s, e) => OpenChildForm<ReportsPlaceholderForm>();
            payrollReports.Click += (s, e) => OpenChildForm<ReportsPlaceholderForm>();
            userReports.Click += (s, e) => OpenChildForm<ReportsPlaceholderForm>();

            reports.DropDownItems.AddRange(new ToolStripItem[]
            {
                salesReports,
                productReports,
                employeesReports,
                payrollReports,
                userReports
            });

            // Window layout items
            var tileVertical = new ToolStripMenuItem("Tile Vertical");
            var tileHorizontal = new ToolStripMenuItem("Tile Horizontal");
            var cascade = new ToolStripMenuItem("Cascade");

            tileVertical.Click += (s, e) => this.LayoutMdi(MdiLayout.TileVertical);
            tileHorizontal.Click += (s, e) => this.LayoutMdi(MdiLayout.TileHorizontal);
            cascade.Click += (s, e) => this.LayoutMdi(MdiLayout.Cascade);

            window.DropDownItems.AddRange(new ToolStripItem[]
            {
                tileVertical,
                tileHorizontal,
                cascade
            });

            // Add top-level menus to the menu strip
            menuStrip.Items.AddRange(new ToolStripItem[]
            {
                posCashier,
                posAdministrator,
                userAccount,
                payroll,
                employeeInfo,
                reports,
                window
            });

            menuStrip.Dock = DockStyle.Top;
            MainMenuStrip = menuStrip;
            Controls.Add(menuStrip);
        }

        private void SetupToolStrip()
        {
            toolStrip = new ToolStrip();

            var btnNew = new ToolStripButton("New");
            var btnOpen = new ToolStripButton("Open");
            var btnExample1 = new ToolStripButton("Simple POS");
            var btnExample2 = new ToolStripButton("4Jee POS Inc.");
            var btnAdmin = new ToolStripButton("POS Admin");
            var btnUser = new ToolStripButton("User Account");

            btnNew.Click += (s, e) => { /* placeholder for New action */ };
            btnOpen.Click += (s, e) => { /* placeholder for Open action */ };
            btnExample1.Click += (s, e) => OpenChildForm<Example1>();
            btnExample2.Click += (s, e) => OpenChildForm<Example2>();
            btnAdmin.Click += (s, e) => OpenChildForm<POS_Admin>();
            btnUser.Click += (s, e) => OpenChildForm<User_AccountFrm>();

            toolStrip.Items.AddRange(new ToolStripItem[]
            {
                btnNew,
                btnOpen,
                new ToolStripSeparator(),
                btnExample1,
                btnExample2,
                new ToolStripSeparator(),
                btnAdmin,
                btnUser
            });

            toolStrip.Dock = DockStyle.Top;
            // Ensure ToolStrip is below MenuStrip
            toolStrip.Location = new System.Drawing.Point(0, menuStrip.Height);
            Controls.Add(toolStrip);
        }

        private void SetupContextMenu()
        {
            contextMenu = new ContextMenuStrip();
            var openExample1 = new ToolStripMenuItem("Open Simple POS");
            var closeAll = new ToolStripMenuItem("Close All");
            var tileVert = new ToolStripMenuItem("Tile Vertical");
            var tileHorz = new ToolStripMenuItem("Tile Horizontal");
            var cascade = new ToolStripMenuItem("Cascade");

            openExample1.Click += (s, e) => OpenChildForm<Example1>();
            closeAll.Click += (s, e) => CloseAllChildren();
            tileVert.Click += (s, e) => this.LayoutMdi(MdiLayout.TileVertical);
            tileHorz.Click += (s, e) => this.LayoutMdi(MdiLayout.TileHorizontal);
            cascade.Click += (s, e) => this.LayoutMdi(MdiLayout.Cascade);

            contextMenu.Items.AddRange(new ToolStripItem[]
            {
                openExample1,
                new ToolStripSeparator(),
                closeAll,
                new ToolStripSeparator(),
                tileVert,
                tileHorz,
                cascade
            });

            this.ContextMenuStrip = contextMenu;
        }

        // Generic helper to open an MDI child once
        private void OpenChildForm<T>() where T : Form, new()
        {
            // If already open, bring to front
            var existing = MdiChildren.OfType<T>().FirstOrDefault();
            if (existing != null)
            {
                existing.BringToFront();
                existing.Activate();
                return;
            }

            // Create a new instance, set MdiParent, and show
            var child = new T();
            child.MdiParent = this;
            child.Show();
        }

        private void CloseAllChildren()
        {
            foreach (var child in MdiChildren)
            {
                child.Close();
            }
        }
    }

    // Placeholder child forms
    public class Example1 : Form
    {
        public Example1()
        {
            Text = "Simple POS";
            Width = 900;
            Height = 600;
            StartPosition = FormStartPosition.CenterParent;

            var header = new Label
            {
                Text = "PRODUCTS",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 32,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };

            var container = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            // create a grid of product tiles (4 columns x 3 rows)
            int cols = 4, rows = 3;
            int tileW = 180, tileH = 140;
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    var tile = new Panel
                    {
                        Width = tileW,
                        Height = tileH,
                        Left = c * (tileW + 10),
                        Top = r * (tileH + 10),
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    var pb = new PictureBox
                    {
                        Size = new Size(tileW - 20, 70),
                        Top = 8,
                        Left = 10,
                        SizeMode = PictureBoxSizeMode.CenterImage,
                        BackColor = Color.LightGray
                    };
                    var lblName = new Label { Text = "NO IMAGE", Top = pb.Bottom + 6, Left = 8, Width = tileW - 16 };
                    var lblPrice = new Label { Text = "Price: 0.00", Top = lblName.Bottom + 2, Left = 8, Width = tileW - 16, ForeColor = Color.DarkBlue };

                    tile.Controls.Add(pb);
                    tile.Controls.Add(lblName);
                    tile.Controls.Add(lblPrice);
                    container.Controls.Add(tile);
                }
            }

            // allow scrolling if needed
            container.AutoScroll = true;

            Controls.Add(container);
            Controls.Add(header);
        }
    }

    public class Example2 : Form
    {
        public Example2()
        {
            Text = "4Jee POS - Cashier";
            Width = 1000;
            Height = 700;
            StartPosition = FormStartPosition.CenterParent;

            // Header
            var header = new Label
            {
                Text = "4JEE FOODS INC. POINT OF SALE",
                Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };

            // Left panel for order inputs
            var leftPanel = new Panel { Dock = DockStyle.Left, Width = 680, Padding = new Padding(10), AutoScroll = true };

            var lblItem = new Label { Text = "Name of an Item:", Top = 10, Left = 0, Width = 120 };
            var txtItem = new TextBox { Top = lblItem.Bottom + 2, Left = 0, Width = 450 };

            var lblQty = new Label { Text = "Quantity:", Top = txtItem.Bottom + 10, Left = 0, Width = 80 };
            var txtQty = new TextBox { Top = lblQty.Bottom + 2, Left = 0, Width = 80 };

            var lblPrice = new Label { Text = "Price:", Top = txtQty.Bottom + 10, Left = 0, Width = 80 };
            var txtPrice = new TextBox { Top = lblPrice.Bottom + 2, Left = 0, Width = 120 };

            var lblDiscount = new Label { Text = "Discount Amount:", Top = txtPrice.Bottom + 10, Left = 0, Width = 120 };
            var txtDiscount = new TextBox { Top = lblDiscount.Bottom + 2, Left = 0, Width = 120, ReadOnly = true };

            var lblDiscAmount = new Label { Text = "Discounted Amount:", Top = txtDiscount.Bottom + 10, Left = 0, Width = 140 };
            var txtDiscAmount = new TextBox { Top = lblDiscAmount.Bottom + 2, Left = 0, Width = 120, ReadOnly = true };

            // Discount options
            var grpDiscount = new GroupBox { Text = "Discount", Top = txtPrice.Bottom + 10, Left = 300, Width = 260, Height = 120 };
            var rbSenior = new RadioButton { Text = "Senior Citizen", Top = 20, Left = 10 };
            var rbDiscCard = new RadioButton { Text = "With Disc. Card", Top = 40, Left = 10 };
            var rbEmployee = new RadioButton { Text = "Employee Disc.", Top = 60, Left = 10 };
            var rbNone = new RadioButton { Text = "No Discount", Top = 80, Left = 10, Checked = true };
            grpDiscount.Controls.AddRange(new Control[] { rbSenior, rbDiscCard, rbEmployee, rbNone });

            // Action buttons
            var btnCalculate = new Button { Text = "CALCULATE", Top = grpDiscount.Bottom + 10, Left = 300, Width = 100 };
            var btnNew = new Button { Text = "NEW", Top = btnCalculate.Top, Left = btnCalculate.Right + 10, Width = 80 };
            var btnCancel = new Button { Text = "CANCEL", Top = btnCalculate.Top, Left = btnNew.Right + 10, Width = 80 };
            var btnExit = new Button { Text = "EXIT", Top = btnCalculate.Top, Left = btnCancel.Right + 10, Width = 80 };

            btnExit.Click += (s, e) => this.Close();

            // Summary area
            var lblSummary = new Label { Text = "Summary", Top = btnCalculate.Bottom + 20, Left = 0, Width = 200, Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold) };
            var lblTotalQty = new Label { Text = "Total Quantity:", Top = lblSummary.Bottom + 6, Left = 0, Width = 120 };
            var txtTotalQty = new TextBox { Top = lblTotalQty.Bottom + 2, Left = 0, Width = 120, ReadOnly = true };

            var lblTotalDiscount = new Label { Text = "Total Discount Given:", Top = txtTotalQty.Bottom + 10, Left = 0, Width = 140 };
            var txtTotalDiscount = new TextBox { Top = lblTotalDiscount.Bottom + 2, Left = 0, Width = 200, ReadOnly = true };

            var lblTotalDiscAmount = new Label { Text = "Total Discounted Amount:", Top = txtTotalDiscount.Bottom + 10, Left = 0, Width = 160 };
            var txtTotalDiscAmount = new TextBox { Top = lblTotalDiscAmount.Bottom + 2, Left = 0, Width = 200, ReadOnly = true };

            // Cash rendered and change
            var lblCash = new Label { Text = "Cash Rendered:", Top = txtTotalDiscAmount.Bottom + 12, Left = 0, Width = 120 };
            var txtCash = new TextBox { Top = lblCash.Bottom + 2, Left = 0, Width = 120 };
            var lblChange = new Label { Text = "Change:", Top = txtCash.Bottom + 10, Left = 0, Width = 80 };
            var txtChange = new TextBox { Top = lblChange.Bottom + 2, Left = 0, Width = 120, ReadOnly = true };

            leftPanel.Controls.AddRange(new Control[] {
                lblItem, txtItem,
                lblQty, txtQty,
                lblPrice, txtPrice,
                lblDiscount, txtDiscount,
                lblDiscAmount, txtDiscAmount,
                grpDiscount,
                btnCalculate, btnNew, btnCancel, btnExit,
                lblSummary, lblTotalQty, txtTotalQty,
                lblTotalDiscount, txtTotalDiscount,
                lblTotalDiscAmount, txtTotalDiscAmount,
                lblCash, txtCash, lblChange, txtChange
            });

            // Right placeholder panel (could hold list of products or receipt)
            var rightPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            var receiptBox = new TextBox { Multiline = true, ReadOnly = true, Dock = DockStyle.Fill, Text = "Receipt / Order details appear here..." };
            rightPanel.Controls.Add(receiptBox);

            Controls.Add(rightPanel);
            Controls.Add(leftPanel);
            Controls.Add(header);
        }
    }

    public class Example4 : Form
    {
        public Example4()
        {
            Text = "Products - Ordering";
            Width = 900;
            Height = 600;
            StartPosition = FormStartPosition.CenterParent;

            var header = new Label
            {
                Text = "PRODUCTS - ORDERING",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 32,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };

            var container = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            // create a grid of product tiles (5 columns x 3 rows) to resemble book screenshot
            int cols = 5, rows = 3;
            int tileW = 140, tileH = 120;
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    var tile = new Panel
                    {
                        Width = tileW,
                        Height = tileH,
                        Left = c * (tileW + 10),
                        Top = r * (tileH + 10),
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    var pb = new PictureBox
                    {
                        Size = new Size(tileW - 16, 60),
                        Top = 6,
                        Left = 8,
                        SizeMode = PictureBoxSizeMode.CenterImage,
                        BackColor = Color.LightGray
                    };
                    var lblName = new Label { Text = "NO IMAGE", Top = pb.Bottom + 6, Left = 8, Width = tileW - 16 };
                    var lblPrice = new Label { Text = "Price: 0.00", Top = lblName.Bottom + 2, Left = 8, Width = tileW - 16, ForeColor = Color.DarkGreen };

                    tile.Controls.Add(pb);
                    tile.Controls.Add(lblName);
                    tile.Controls.Add(lblPrice);
                    container.Controls.Add(tile);
                }
            }

            container.AutoScroll = true;

            Controls.Add(container);
            Controls.Add(header);
        }
    }

    public class POS_Admin : Form
    {
        public POS_Admin()
        {
            Text = "frmPOSAdmin";
            Width = 900;
            Height = 600;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.Gray;

            // Main layout: left area for entries, right area for action buttons
            var mainPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };

            // Grid of entry panels: 3 columns x 2 rows
            var grid = new TableLayoutPanel
            {
                ColumnCount = 3,
                RowCount = 2,
                Dock = DockStyle.Fill,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.None,
            };
            // equal column widths
            grid.ColumnStyles.Clear();
            for (int i = 0; i < 3; i++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            grid.RowStyles.Clear();
            for (int r = 0; r < 2; r++) grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            for (int r = 0; r < 2; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    var cell = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

                    var lblName = new Label { Text = "Name:", AutoSize = true, Left = 0, Top = 6, ForeColor = Color.Black };
                    var txtName = new TextBox { Left = 60, Top = 0, Width = 180, Anchor = AnchorStyles.Left | AnchorStyles.Top };

                    var lblPrice = new Label { Text = "Price:", AutoSize = true, Left = 0, Top = 36, ForeColor = Color.Black };
                    var txtPrice = new TextBox { Left = 60, Top = 30, Width = 120, Anchor = AnchorStyles.Left | AnchorStyles.Top };

                    cell.Controls.Add(lblName);
                    cell.Controls.Add(txtName);
                    cell.Controls.Add(lblPrice);
                    cell.Controls.Add(txtPrice);

                    grid.Controls.Add(cell, c, r);
                }
            }

            // Right-side actions panel
            var rightPanel = new Panel { Dock = DockStyle.Right, Width = 140, Padding = new Padding(10) };
            var btnSearch = new Button { Text = "SEARCH", Width = 100, Height = 30, Left = 10, Top = 40 };
            var btnSave = new Button { Text = "SAVE", Width = 100, Height = 30, Left = 10, Top = btnSearch.Bottom + 20 };
            var btnUpdate = new Button { Text = "UPDATE", Width = 100, Height = 30, Left = 10, Top = btnSave.Bottom + 20 };
            var btnDelete = new Button { Text = "DELETE", Width = 100, Height = 30, Left = 10, Top = btnUpdate.Bottom + 20 };

            // Simple placeholders for actions
            btnSearch.Click += (s, e) => MessageBox.Show("Search clicked", "POS Admin");
            btnSave.Click += (s, e) => MessageBox.Show("Save clicked", "POS Admin");
            btnUpdate.Click += (s, e) => MessageBox.Show("Update clicked", "POS Admin");
            btnDelete.Click += (s, e) => MessageBox.Show("Delete clicked", "POS Admin");

            rightPanel.Controls.Add(btnSearch);
            rightPanel.Controls.Add(btnSave);
            rightPanel.Controls.Add(btnUpdate);
            rightPanel.Controls.Add(btnDelete);

            mainPanel.Controls.Add(grid);

            Controls.Add(rightPanel);
            Controls.Add(mainPanel);
        }
    }

    public class User_AccountFrm : Form
    {
        public User_AccountFrm()
        {
            Text = "User Account";
            Width = 600;
            Height = 400;
            var lbl = new Label
            {
                Text = "User Account Page (User_AccountFrm)",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            Controls.Add(lbl);
        }
    }

    public class OrderingPOS_Admin : Form
    {
        public OrderingPOS_Admin()
        {
            Text = "OrderingPOS_Admin";
            Width = 800;
            Height = 600;
            var lbl = new Label
            {
                Text = "Ordering (OrderingPOS_Admin)",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            Controls.Add(lbl);
        }
    }

    public class PayrollForm : Form
    {
        public PayrollForm()
        {
            Text = "Payroll Application";
            Width = 700;
            Height = 500;
            var lbl = new Label
            {
                Text = "Payroll Application (placeholder)",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            Controls.Add(lbl);
        }
    }

    public class EmployeeRegistrationForm : Form
    {
        public EmployeeRegistrationForm()
        {
            Text = "Employee Registration";
            Width = 700;
            Height = 500;
            var lbl = new Label
            {
                Text = "Employee Registration Page (placeholder)",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            Controls.Add(lbl);
        }
    }

    public class ReportsPlaceholderForm : Form
    {
        public ReportsPlaceholderForm()
        {
            Text = "Reports";
            Width = 700;
            Height = 500;
            var lbl = new Label
            {
                Text = "Reports (placeholder)",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            Controls.Add(lbl);
        }
    }
}