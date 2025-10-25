using EntityProject.Models;
using System.Windows.Forms.VisualStyles;

namespace EntityProject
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
            components = new System.ComponentModel.Container();
            baseTabControl = new TabControl();
            homeTab = new TabPage();
            pagelabel = new Label();
            nextbtn = new Button();
            prevbtn = new Button();
            pagebox = new ComboBox();
            label27 = new Label();
            resetbtn = new Button();
            searchbtn = new Button();
            searchBar = new TextBox();
            crud = new TabControl();
            readTab = new TabPage();
            readCategorybox = new ComboBox();
            readUserbox = new ComboBox();
            label17 = new Label();
            label16 = new Label();
            readPrioritybox = new ComboBox();
            label14 = new Label();
            readStatusbox = new ComboBox();
            readDatepicker = new DateTimePicker();
            label5 = new Label();
            label4 = new Label();
            readDesctxt = new TextBox();
            label3 = new Label();
            readTitletxt = new TextBox();
            label2 = new Label();
            createTab = new TabPage();
            createCategorybox = new ComboBox();
            createUserbox = new ComboBox();
            label18 = new Label();
            label19 = new Label();
            createPrioritybox = new ComboBox();
            label15 = new Label();
            createbtn = new Button();
            createStatusbox = new ComboBox();
            createDatepicker = new DateTimePicker();
            label6 = new Label();
            label7 = new Label();
            createDesctxt = new TextBox();
            label8 = new Label();
            createTitletxt = new TextBox();
            label9 = new Label();
            udTab = new TabPage();
            udPrioritybox = new ComboBox();
            label22 = new Label();
            udCategorybox = new ComboBox();
            udUserbox = new ComboBox();
            label20 = new Label();
            label21 = new Label();
            deletebtn = new Button();
            label13 = new Label();
            updatebtn = new Button();
            udStatusbox = new ComboBox();
            udDatepicker = new DateTimePicker();
            label10 = new Label();
            label11 = new Label();
            udDesctxt = new TextBox();
            udTitletxt = new TextBox();
            label12 = new Label();
            homeGrid = new DataGridView();
            label1 = new Label();
            filterTab = new TabPage();
            highbtn = new Button();
            mediumbtn = new Button();
            lowbtn = new Button();
            label26 = new Label();
            descenbtn = new Button();
            ascenbtn = new Button();
            label25 = new Label();
            button1 = new Button();
            completedbtn = new Button();
            inprogressbtn = new Button();
            pendingbtn = new Button();
            label24 = new Label();
            filterGrid = new DataGridView();
            label23 = new Label();
            tabPage1 = new TabPage();
            avgTimebtn = new Button();
            groupPrioritybtn = new Button();
            overduebtn = new Button();
            button2 = new Button();
            reportGrid = new DataGridView();
            label28 = new Label();
            reportbtn = new Button();
            tabPage2 = new TabPage();
            tabControl1 = new TabControl();
            tabPage4 = new TabPage();
            addUserbtn = new Button();
            emailAddtxt = new TextBox();
            userNameAddtxt = new TextBox();
            label41 = new Label();
            label42 = new Label();
            tabPage5 = new TabPage();
            userEmailUDtxt = new TextBox();
            userUDtxt = new TextBox();
            label29 = new Label();
            label30 = new Label();
            deleteUserbtn = new Button();
            updateUserbtn = new Button();
            usersGrid = new DataGridView();
            label50 = new Label();
            tabPage6 = new TabPage();
            tabControl2 = new TabControl();
            tabPage7 = new TabPage();
            addCatebtn = new Button();
            addCatetxt = new TextBox();
            label44 = new Label();
            tabPage8 = new TabPage();
            deleteCatebtn = new Button();
            udCatetxt = new TextBox();
            label46 = new Label();
            updateCatebtn = new Button();
            cateGrid = new DataGridView();
            label47 = new Label();
            taskItemBindingSource = new BindingSource(components);
            overdueTimer = new System.Windows.Forms.Timer(components);
            baseTabControl.SuspendLayout();
            homeTab.SuspendLayout();
            crud.SuspendLayout();
            readTab.SuspendLayout();
            createTab.SuspendLayout();
            udTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)homeGrid).BeginInit();
            filterTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)filterGrid).BeginInit();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)reportGrid).BeginInit();
            tabPage2.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage4.SuspendLayout();
            tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)usersGrid).BeginInit();
            tabPage6.SuspendLayout();
            tabControl2.SuspendLayout();
            tabPage7.SuspendLayout();
            tabPage8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cateGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)taskItemBindingSource).BeginInit();
            SuspendLayout();
            // 
            // baseTabControl
            // 
            baseTabControl.Controls.Add(homeTab);
            baseTabControl.Controls.Add(filterTab);
            baseTabControl.Controls.Add(tabPage1);
            baseTabControl.Controls.Add(tabPage2);
            baseTabControl.Controls.Add(tabPage6);
            baseTabControl.Location = new Point(1, 1);
            baseTabControl.Name = "baseTabControl";
            baseTabControl.SelectedIndex = 0;
            baseTabControl.Size = new Size(1228, 584);
            baseTabControl.TabIndex = 0;
            // 
            // homeTab
            // 
            homeTab.Controls.Add(pagelabel);
            homeTab.Controls.Add(nextbtn);
            homeTab.Controls.Add(prevbtn);
            homeTab.Controls.Add(pagebox);
            homeTab.Controls.Add(label27);
            homeTab.Controls.Add(resetbtn);
            homeTab.Controls.Add(searchbtn);
            homeTab.Controls.Add(searchBar);
            homeTab.Controls.Add(crud);
            homeTab.Controls.Add(homeGrid);
            homeTab.Controls.Add(label1);
            homeTab.Location = new Point(4, 29);
            homeTab.Name = "homeTab";
            homeTab.Padding = new Padding(3);
            homeTab.Size = new Size(1220, 551);
            homeTab.TabIndex = 0;
            homeTab.Text = "Home";
            homeTab.UseVisualStyleBackColor = true;
            // 
            // pagelabel
            // 
            pagelabel.AutoSize = true;
            pagelabel.Location = new Point(293, 510);
            pagelabel.Name = "pagelabel";
            pagelabel.Size = new Size(39, 20);
            pagelabel.TabIndex = 10;
            pagelabel.Text = "0 / 0";
            // 
            // nextbtn
            // 
            nextbtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            nextbtn.Location = new Point(338, 506);
            nextbtn.Name = "nextbtn";
            nextbtn.Size = new Size(94, 29);
            nextbtn.TabIndex = 9;
            nextbtn.Text = "Next";
            nextbtn.UseVisualStyleBackColor = true;
            nextbtn.Click += nextbtn_Click;
            // 
            // prevbtn
            // 
            prevbtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            prevbtn.Location = new Point(193, 506);
            prevbtn.Name = "prevbtn";
            prevbtn.Size = new Size(94, 29);
            prevbtn.TabIndex = 8;
            prevbtn.Text = "Previous";
            prevbtn.UseVisualStyleBackColor = true;
            prevbtn.Click += prevbtn_Click;
            // 
            // pagebox
            // 
            pagebox.FormattingEnabled = true;
            pagebox.Items.AddRange(new object[] { "5", "10", "15" });
            pagebox.Location = new Point(538, 20);
            pagebox.Name = "pagebox";
            pagebox.Size = new Size(151, 28);
            pagebox.TabIndex = 7;
            pagebox.SelectedIndexChanged += pagebox_SelectedIndexChanged;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label27.Location = new Point(538, -3);
            label27.Name = "label27";
            label27.Size = new Size(112, 20);
            label27.TabIndex = 6;
            label27.Text = "Tasks Per Page";
            // 
            // resetbtn
            // 
            resetbtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            resetbtn.Location = new Point(438, 16);
            resetbtn.Name = "resetbtn";
            resetbtn.Size = new Size(94, 29);
            resetbtn.TabIndex = 5;
            resetbtn.Text = "Reset";
            resetbtn.UseVisualStyleBackColor = true;
            resetbtn.Click += resetbtn_Click;
            // 
            // searchbtn
            // 
            searchbtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            searchbtn.Location = new Point(338, 15);
            searchbtn.Name = "searchbtn";
            searchbtn.Size = new Size(94, 29);
            searchbtn.TabIndex = 4;
            searchbtn.Text = "Search";
            searchbtn.UseVisualStyleBackColor = true;
            searchbtn.Click += searchbtn_Click;
            // 
            // searchBar
            // 
            searchBar.Location = new Point(86, 16);
            searchBar.Name = "searchBar";
            searchBar.Size = new Size(246, 27);
            searchBar.TabIndex = 3;
            // 
            // crud
            // 
            crud.Controls.Add(readTab);
            crud.Controls.Add(createTab);
            crud.Controls.Add(udTab);
            crud.Location = new Point(702, 12);
            crud.Name = "crud";
            crud.SelectedIndex = 0;
            crud.Size = new Size(510, 533);
            crud.TabIndex = 2;
            // 
            // readTab
            // 
            readTab.Controls.Add(readCategorybox);
            readTab.Controls.Add(readUserbox);
            readTab.Controls.Add(label17);
            readTab.Controls.Add(label16);
            readTab.Controls.Add(readPrioritybox);
            readTab.Controls.Add(label14);
            readTab.Controls.Add(readStatusbox);
            readTab.Controls.Add(readDatepicker);
            readTab.Controls.Add(label5);
            readTab.Controls.Add(label4);
            readTab.Controls.Add(readDesctxt);
            readTab.Controls.Add(label3);
            readTab.Controls.Add(readTitletxt);
            readTab.Controls.Add(label2);
            readTab.Location = new Point(4, 29);
            readTab.Name = "readTab";
            readTab.Padding = new Padding(3);
            readTab.Size = new Size(502, 500);
            readTab.TabIndex = 0;
            readTab.Text = "Read";
            readTab.UseVisualStyleBackColor = true;
            // 
            // readCategorybox
            // 
            readCategorybox.Enabled = false;
            readCategorybox.FormattingEnabled = true;
            readCategorybox.Location = new Point(233, 386);
            readCategorybox.Name = "readCategorybox";
            readCategorybox.Size = new Size(210, 28);
            readCategorybox.TabIndex = 16;
            // 
            // readUserbox
            // 
            readUserbox.Enabled = false;
            readUserbox.FormattingEnabled = true;
            readUserbox.Location = new Point(233, 309);
            readUserbox.Name = "readUserbox";
            readUserbox.Size = new Size(210, 28);
            readUserbox.TabIndex = 15;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label17.Location = new Point(233, 355);
            label17.Name = "label17";
            label17.Size = new Size(109, 28);
            label17.TabIndex = 14;
            label17.Text = "Category :";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label16.Location = new Point(233, 278);
            label16.Name = "label16";
            label16.Size = new Size(65, 28);
            label16.TabIndex = 13;
            label16.Text = "User :";
            // 
            // readPrioritybox
            // 
            readPrioritybox.Enabled = false;
            readPrioritybox.FormattingEnabled = true;
            readPrioritybox.Items.AddRange(new object[] { "Low", "Medium", "High" });
            readPrioritybox.Location = new Point(13, 309);
            readPrioritybox.Name = "readPrioritybox";
            readPrioritybox.Size = new Size(158, 28);
            readPrioritybox.TabIndex = 12;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label14.Location = new Point(13, 278);
            label14.Name = "label14";
            label14.Size = new Size(94, 28);
            label14.TabIndex = 11;
            label14.Text = "Priority :";
            // 
            // readStatusbox
            // 
            readStatusbox.Enabled = false;
            readStatusbox.FormattingEnabled = true;
            readStatusbox.Items.AddRange(new object[] { Status.Pending, Status.InProgress, Status.Completed });
            readStatusbox.Location = new Point(13, 386);
            readStatusbox.Name = "readStatusbox";
            readStatusbox.Size = new Size(158, 28);
            readStatusbox.TabIndex = 10;
            // 
            // readDatepicker
            // 
            readDatepicker.CalendarFont = new Font("Segoe UI", 12F);
            readDatepicker.Enabled = false;
            readDatepicker.Font = new Font("Segoe UI", 12F);
            readDatepicker.Format = DateTimePickerFormat.Short;
            readDatepicker.Location = new Point(13, 222);
            readDatepicker.Name = "readDatepicker";
            readDatepicker.Size = new Size(158, 34);
            readDatepicker.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.Location = new Point(13, 355);
            label5.Name = "label5";
            label5.Size = new Size(82, 28);
            label5.TabIndex = 7;
            label5.Text = "Status :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(13, 191);
            label4.Name = "label4";
            label4.Size = new Size(158, 28);
            label4.TabIndex = 5;
            label4.Text = "Deadline Date :";
            // 
            // readDesctxt
            // 
            readDesctxt.Enabled = false;
            readDesctxt.Location = new Point(13, 126);
            readDesctxt.Multiline = true;
            readDesctxt.Name = "readDesctxt";
            readDesctxt.Size = new Size(430, 50);
            readDesctxt.TabIndex = 4;
            readDesctxt.Text = "\r\n\r\n";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(13, 95);
            label3.Name = "label3";
            label3.Size = new Size(132, 28);
            label3.TabIndex = 3;
            label3.Text = "Description :";
            // 
            // readTitletxt
            // 
            readTitletxt.Enabled = false;
            readTitletxt.Location = new Point(13, 48);
            readTitletxt.Name = "readTitletxt";
            readTitletxt.Size = new Size(430, 27);
            readTitletxt.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(6, 17);
            label2.Name = "label2";
            label2.Size = new Size(66, 28);
            label2.TabIndex = 1;
            label2.Text = "Title :";
            // 
            // createTab
            // 
            createTab.Controls.Add(createCategorybox);
            createTab.Controls.Add(createUserbox);
            createTab.Controls.Add(label18);
            createTab.Controls.Add(label19);
            createTab.Controls.Add(createPrioritybox);
            createTab.Controls.Add(label15);
            createTab.Controls.Add(createbtn);
            createTab.Controls.Add(createStatusbox);
            createTab.Controls.Add(createDatepicker);
            createTab.Controls.Add(label6);
            createTab.Controls.Add(label7);
            createTab.Controls.Add(createDesctxt);
            createTab.Controls.Add(label8);
            createTab.Controls.Add(createTitletxt);
            createTab.Controls.Add(label9);
            createTab.Location = new Point(4, 29);
            createTab.Name = "createTab";
            createTab.Padding = new Padding(3);
            createTab.Size = new Size(502, 500);
            createTab.TabIndex = 1;
            createTab.Text = "Create";
            createTab.UseVisualStyleBackColor = true;
            // 
            // createCategorybox
            // 
            createCategorybox.FormattingEnabled = true;
            createCategorybox.Location = new Point(258, 381);
            createCategorybox.Name = "createCategorybox";
            createCategorybox.Size = new Size(210, 28);
            createCategorybox.TabIndex = 25;
            // 
            // createUserbox
            // 
            createUserbox.FormattingEnabled = true;
            createUserbox.Location = new Point(258, 313);
            createUserbox.Name = "createUserbox";
            createUserbox.Size = new Size(210, 28);
            createUserbox.TabIndex = 24;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label18.Location = new Point(258, 350);
            label18.Name = "label18";
            label18.Size = new Size(109, 28);
            label18.TabIndex = 23;
            label18.Text = "Category :";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label19.Location = new Point(258, 282);
            label19.Name = "label19";
            label19.Size = new Size(65, 28);
            label19.TabIndex = 22;
            label19.Text = "User :";
            // 
            // createPrioritybox
            // 
            createPrioritybox.FormattingEnabled = true;
            createPrioritybox.Items.AddRange(new object[] { "Low", "Medium", "High" });
            createPrioritybox.Location = new Point(22, 313);
            createPrioritybox.Name = "createPrioritybox";
            createPrioritybox.Size = new Size(158, 28);
            createPrioritybox.TabIndex = 21;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label15.Location = new Point(15, 282);
            label15.Name = "label15";
            label15.Size = new Size(94, 28);
            label15.TabIndex = 20;
            label15.Text = "Priority :";
            // 
            // createbtn
            // 
            createbtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            createbtn.Location = new Point(177, 430);
            createbtn.Name = "createbtn";
            createbtn.Size = new Size(146, 64);
            createbtn.TabIndex = 19;
            createbtn.Text = "Create";
            createbtn.UseVisualStyleBackColor = true;
            createbtn.Click += createbtn_Click;
            // 
            // createStatusbox
            // 
            createStatusbox.FormattingEnabled = true;
            createStatusbox.Items.AddRange(new object[] { Status.Pending, Status.InProgress, Status.Completed });
            createStatusbox.Location = new Point(22, 381);
            createStatusbox.Name = "createStatusbox";
            createStatusbox.Size = new Size(158, 28);
            createStatusbox.TabIndex = 18;
            // 
            // createDatepicker
            // 
            createDatepicker.CalendarFont = new Font("Segoe UI", 12F);
            createDatepicker.Font = new Font("Segoe UI", 12F);
            createDatepicker.Format = DateTimePickerFormat.Short;
            createDatepicker.Location = new Point(22, 227);
            createDatepicker.Name = "createDatepicker";
            createDatepicker.Size = new Size(158, 34);
            createDatepicker.TabIndex = 17;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.Location = new Point(15, 350);
            label6.Name = "label6";
            label6.Size = new Size(82, 28);
            label6.TabIndex = 15;
            label6.Text = "Status :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.Location = new Point(15, 196);
            label7.Name = "label7";
            label7.Size = new Size(158, 28);
            label7.TabIndex = 14;
            label7.Text = "Deadline Date :";
            // 
            // createDesctxt
            // 
            createDesctxt.Location = new Point(22, 134);
            createDesctxt.Multiline = true;
            createDesctxt.Name = "createDesctxt";
            createDesctxt.Size = new Size(430, 50);
            createDesctxt.TabIndex = 13;
            createDesctxt.Text = "\r\n\r\n";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label8.Location = new Point(15, 103);
            label8.Name = "label8";
            label8.Size = new Size(132, 28);
            label8.TabIndex = 12;
            label8.Text = "Description :";
            // 
            // createTitletxt
            // 
            createTitletxt.Location = new Point(22, 56);
            createTitletxt.Name = "createTitletxt";
            createTitletxt.Size = new Size(430, 27);
            createTitletxt.TabIndex = 11;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label9.Location = new Point(15, 25);
            label9.Name = "label9";
            label9.Size = new Size(66, 28);
            label9.TabIndex = 10;
            label9.Text = "Title :";
            // 
            // udTab
            // 
            udTab.Controls.Add(udPrioritybox);
            udTab.Controls.Add(label22);
            udTab.Controls.Add(udCategorybox);
            udTab.Controls.Add(udUserbox);
            udTab.Controls.Add(label20);
            udTab.Controls.Add(label21);
            udTab.Controls.Add(deletebtn);
            udTab.Controls.Add(label13);
            udTab.Controls.Add(updatebtn);
            udTab.Controls.Add(udStatusbox);
            udTab.Controls.Add(udDatepicker);
            udTab.Controls.Add(label10);
            udTab.Controls.Add(label11);
            udTab.Controls.Add(udDesctxt);
            udTab.Controls.Add(udTitletxt);
            udTab.Controls.Add(label12);
            udTab.Location = new Point(4, 29);
            udTab.Name = "udTab";
            udTab.Padding = new Padding(3);
            udTab.Size = new Size(502, 500);
            udTab.TabIndex = 2;
            udTab.Text = "Update/Delete";
            udTab.UseVisualStyleBackColor = true;
            // 
            // udPrioritybox
            // 
            udPrioritybox.FormattingEnabled = true;
            udPrioritybox.Items.AddRange(new object[] { "Low", "Medium", "High" });
            udPrioritybox.Location = new Point(24, 292);
            udPrioritybox.Name = "udPrioritybox";
            udPrioritybox.Size = new Size(158, 28);
            udPrioritybox.TabIndex = 35;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label22.Location = new Point(24, 261);
            label22.Name = "label22";
            label22.Size = new Size(94, 28);
            label22.TabIndex = 34;
            label22.Text = "Priority :";
            // 
            // udCategorybox
            // 
            udCategorybox.FormattingEnabled = true;
            udCategorybox.Location = new Point(267, 363);
            udCategorybox.Name = "udCategorybox";
            udCategorybox.Size = new Size(210, 28);
            udCategorybox.TabIndex = 33;
            // 
            // udUserbox
            // 
            udUserbox.FormattingEnabled = true;
            udUserbox.Location = new Point(267, 292);
            udUserbox.Name = "udUserbox";
            udUserbox.Size = new Size(210, 28);
            udUserbox.TabIndex = 32;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label20.Location = new Point(267, 332);
            label20.Name = "label20";
            label20.Size = new Size(109, 28);
            label20.TabIndex = 31;
            label20.Text = "Category :";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label21.Location = new Point(267, 261);
            label21.Name = "label21";
            label21.Size = new Size(65, 28);
            label21.TabIndex = 30;
            label21.Text = "User :";
            // 
            // deletebtn
            // 
            deletebtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            deletebtn.Location = new Point(299, 415);
            deletebtn.Name = "deletebtn";
            deletebtn.Size = new Size(146, 64);
            deletebtn.TabIndex = 29;
            deletebtn.Text = "Delete";
            deletebtn.UseVisualStyleBackColor = true;
            deletebtn.Click += deletebtn_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label13.Location = new Point(24, 83);
            label13.Name = "label13";
            label13.Size = new Size(132, 28);
            label13.TabIndex = 28;
            label13.Text = "Description :";
            // 
            // updatebtn
            // 
            updatebtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            updatebtn.Location = new Point(56, 415);
            updatebtn.Name = "updatebtn";
            updatebtn.Size = new Size(146, 64);
            updatebtn.TabIndex = 27;
            updatebtn.Text = "Update";
            updatebtn.UseVisualStyleBackColor = true;
            updatebtn.Click += updatebtn_Click;
            // 
            // udStatusbox
            // 
            udStatusbox.FormattingEnabled = true;
            udStatusbox.Items.AddRange(new object[] { Status.Pending, Status.InProgress, Status.Completed });
            udStatusbox.Location = new Point(24, 363);
            udStatusbox.Name = "udStatusbox";
            udStatusbox.Size = new Size(158, 28);
            udStatusbox.TabIndex = 26;
            // 
            // udDatepicker
            // 
            udDatepicker.CalendarFont = new Font("Segoe UI", 12F);
            udDatepicker.Font = new Font("Segoe UI", 12F);
            udDatepicker.Format = DateTimePickerFormat.Short;
            udDatepicker.Location = new Point(24, 213);
            udDatepicker.Name = "udDatepicker";
            udDatepicker.Size = new Size(158, 34);
            udDatepicker.TabIndex = 25;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label10.Location = new Point(24, 332);
            label10.Name = "label10";
            label10.Size = new Size(82, 28);
            label10.TabIndex = 24;
            label10.Text = "Status :";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label11.Location = new Point(24, 182);
            label11.Name = "label11";
            label11.Size = new Size(158, 28);
            label11.TabIndex = 23;
            label11.Text = "Deadline Date :";
            // 
            // udDesctxt
            // 
            udDesctxt.Location = new Point(24, 114);
            udDesctxt.Multiline = true;
            udDesctxt.Name = "udDesctxt";
            udDesctxt.Size = new Size(430, 50);
            udDesctxt.TabIndex = 22;
            udDesctxt.Text = "\r\n\r\n";
            // 
            // udTitletxt
            // 
            udTitletxt.Location = new Point(24, 44);
            udTitletxt.Name = "udTitletxt";
            udTitletxt.Size = new Size(430, 27);
            udTitletxt.TabIndex = 21;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label12.Location = new Point(24, 13);
            label12.Name = "label12";
            label12.Size = new Size(66, 28);
            label12.TabIndex = 20;
            label12.Text = "Title :";
            // 
            // homeGrid
            // 
            homeGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            homeGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            homeGrid.Location = new Point(7, 54);
            homeGrid.Name = "homeGrid";
            homeGrid.RowHeadersWidth = 51;
            homeGrid.Size = new Size(665, 446);
            homeGrid.TabIndex = 1;
            homeGrid.CellClick += homeGrid_CellClick;
            homeGrid.CellFormatting += homeGrid_CellFormatting;
            homeGrid.RowPrePaint += homeGrid_RowPrePaint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Underline);
            label1.Location = new Point(7, 12);
            label1.Name = "label1";
            label1.Size = new Size(73, 28);
            label1.TabIndex = 0;
            label1.Text = "Tasks :";
            // 
            // filterTab
            // 
            filterTab.Controls.Add(highbtn);
            filterTab.Controls.Add(mediumbtn);
            filterTab.Controls.Add(lowbtn);
            filterTab.Controls.Add(label26);
            filterTab.Controls.Add(descenbtn);
            filterTab.Controls.Add(ascenbtn);
            filterTab.Controls.Add(label25);
            filterTab.Controls.Add(button1);
            filterTab.Controls.Add(completedbtn);
            filterTab.Controls.Add(inprogressbtn);
            filterTab.Controls.Add(pendingbtn);
            filterTab.Controls.Add(label24);
            filterTab.Controls.Add(filterGrid);
            filterTab.Controls.Add(label23);
            filterTab.Location = new Point(4, 29);
            filterTab.Name = "filterTab";
            filterTab.Padding = new Padding(3);
            filterTab.Size = new Size(1220, 551);
            filterTab.TabIndex = 1;
            filterTab.Text = "Filter";
            filterTab.UseVisualStyleBackColor = true;
            // 
            // highbtn
            // 
            highbtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            highbtn.Location = new Point(1044, 286);
            highbtn.Name = "highbtn";
            highbtn.Size = new Size(146, 44);
            highbtn.TabIndex = 32;
            highbtn.Text = "High";
            highbtn.UseVisualStyleBackColor = true;
            highbtn.Click += highbtn_Click;
            // 
            // mediumbtn
            // 
            mediumbtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            mediumbtn.Location = new Point(874, 286);
            mediumbtn.Name = "mediumbtn";
            mediumbtn.Size = new Size(146, 44);
            mediumbtn.TabIndex = 31;
            mediumbtn.Text = "Medium";
            mediumbtn.UseVisualStyleBackColor = true;
            mediumbtn.Click += mediumbtn_Click;
            // 
            // lowbtn
            // 
            lowbtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lowbtn.Location = new Point(694, 286);
            lowbtn.Name = "lowbtn";
            lowbtn.Size = new Size(146, 44);
            lowbtn.TabIndex = 30;
            lowbtn.Text = "Low";
            lowbtn.UseVisualStyleBackColor = true;
            lowbtn.Click += lowbtn_Click;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label26.Location = new Point(691, 230);
            label26.Name = "label26";
            label26.Size = new Size(163, 28);
            label26.TabIndex = 28;
            label26.Text = "Sort by Priority:";
            // 
            // descenbtn
            // 
            descenbtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            descenbtn.Location = new Point(973, 152);
            descenbtn.Name = "descenbtn";
            descenbtn.Size = new Size(146, 44);
            descenbtn.TabIndex = 26;
            descenbtn.Text = "Descending";
            descenbtn.UseVisualStyleBackColor = true;
            descenbtn.Click += descenbtn_Click;
            // 
            // ascenbtn
            // 
            ascenbtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            ascenbtn.Location = new Point(746, 152);
            ascenbtn.Name = "ascenbtn";
            ascenbtn.Size = new Size(146, 44);
            ascenbtn.TabIndex = 25;
            ascenbtn.Text = "Ascending";
            ascenbtn.UseVisualStyleBackColor = true;
            ascenbtn.Click += ascenbtn_Click;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label25.Location = new Point(694, 121);
            label25.Name = "label25";
            label25.Size = new Size(176, 28);
            label25.TabIndex = 24;
            label25.Text = "Sort by Deadline:";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.Location = new Point(578, 6);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 23;
            button1.Text = "Reset";
            button1.UseVisualStyleBackColor = true;
            button1.Click += resetbtn_Click;
            // 
            // completedbtn
            // 
            completedbtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            completedbtn.Location = new Point(1044, 47);
            completedbtn.Name = "completedbtn";
            completedbtn.Size = new Size(146, 44);
            completedbtn.TabIndex = 22;
            completedbtn.Text = "Completed";
            completedbtn.UseVisualStyleBackColor = true;
            completedbtn.Click += completedbtn_Click;
            // 
            // inprogressbtn
            // 
            inprogressbtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            inprogressbtn.Location = new Point(874, 47);
            inprogressbtn.Name = "inprogressbtn";
            inprogressbtn.Size = new Size(146, 44);
            inprogressbtn.TabIndex = 21;
            inprogressbtn.Text = "In Progress";
            inprogressbtn.UseVisualStyleBackColor = true;
            inprogressbtn.Click += inprogressbtn_Click;
            // 
            // pendingbtn
            // 
            pendingbtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            pendingbtn.Location = new Point(694, 47);
            pendingbtn.Name = "pendingbtn";
            pendingbtn.Size = new Size(146, 44);
            pendingbtn.TabIndex = 20;
            pendingbtn.Text = "Pending";
            pendingbtn.UseVisualStyleBackColor = true;
            pendingbtn.Click += pendingbtn_Click;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label24.Location = new Point(694, 16);
            label24.Name = "label24";
            label24.Size = new Size(160, 28);
            label24.TabIndex = 16;
            label24.Text = "Filter by Status:";
            // 
            // filterGrid
            // 
            filterGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            filterGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            filterGrid.Location = new Point(7, 45);
            filterGrid.Name = "filterGrid";
            filterGrid.RowHeadersWidth = 51;
            filterGrid.Size = new Size(665, 487);
            filterGrid.TabIndex = 7;
            filterGrid.CellFormatting += filterGrid_CellFormatting;
            filterGrid.RowPrePaint += filterGrid_RowPrePaint;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Underline);
            label23.Location = new Point(7, 3);
            label23.Name = "label23";
            label23.Size = new Size(73, 28);
            label23.TabIndex = 6;
            label23.Text = "Tasks :";
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(avgTimebtn);
            tabPage1.Controls.Add(groupPrioritybtn);
            tabPage1.Controls.Add(overduebtn);
            tabPage1.Controls.Add(button2);
            tabPage1.Controls.Add(reportGrid);
            tabPage1.Controls.Add(label28);
            tabPage1.Controls.Add(reportbtn);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1220, 551);
            tabPage1.TabIndex = 2;
            tabPage1.Text = "Report";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // avgTimebtn
            // 
            avgTimebtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            avgTimebtn.Location = new Point(828, 419);
            avgTimebtn.Name = "avgTimebtn";
            avgTimebtn.Size = new Size(232, 79);
            avgTimebtn.TabIndex = 42;
            avgTimebtn.Text = "Average\nCompletion Time";
            avgTimebtn.UseVisualStyleBackColor = true;
            avgTimebtn.Click += avgTimebtn_Click;
            // 
            // groupPrioritybtn
            // 
            groupPrioritybtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            groupPrioritybtn.Location = new Point(828, 165);
            groupPrioritybtn.Name = "groupPrioritybtn";
            groupPrioritybtn.Size = new Size(232, 75);
            groupPrioritybtn.TabIndex = 41;
            groupPrioritybtn.Text = "Report Priorities";
            groupPrioritybtn.UseVisualStyleBackColor = true;
            groupPrioritybtn.Click += groupPrioritybtn_Click;
            // 
            // overduebtn
            // 
            overduebtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            overduebtn.Location = new Point(828, 294);
            overduebtn.Name = "overduebtn";
            overduebtn.Size = new Size(232, 75);
            overduebtn.TabIndex = 40;
            overduebtn.Text = "Overdue Tasks";
            overduebtn.UseVisualStyleBackColor = true;
            overduebtn.Click += overduebtn_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button2.Location = new Point(578, 10);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 39;
            button2.Text = "Reset";
            button2.UseVisualStyleBackColor = true;
            button2.Click += resetbtn_Click;
            // 
            // reportGrid
            // 
            reportGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            reportGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            reportGrid.Location = new Point(7, 49);
            reportGrid.Name = "reportGrid";
            reportGrid.RowHeadersWidth = 51;
            reportGrid.Size = new Size(665, 487);
            reportGrid.TabIndex = 38;
            reportGrid.CellFormatting += reportGrid_CellFormatting;
            reportGrid.RowPrePaint += reportGrid_RowPrePaint;
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Underline);
            label28.Location = new Point(7, 7);
            label28.Name = "label28";
            label28.Size = new Size(73, 28);
            label28.TabIndex = 37;
            label28.Text = "Tasks :";
            // 
            // reportbtn
            // 
            reportbtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            reportbtn.Location = new Point(828, 28);
            reportbtn.Name = "reportbtn";
            reportbtn.Size = new Size(232, 79);
            reportbtn.TabIndex = 36;
            reportbtn.Text = "Report\nCompleted vs Pending";
            reportbtn.UseVisualStyleBackColor = true;
            reportbtn.Click += reportbtn_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(tabControl1);
            tabPage2.Controls.Add(usersGrid);
            tabPage2.Controls.Add(label50);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1220, 551);
            tabPage2.TabIndex = 3;
            tabPage2.Text = "Users";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Controls.Add(tabPage5);
            tabControl1.Location = new Point(703, 9);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(510, 533);
            tabControl1.TabIndex = 5;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(addUserbtn);
            tabPage4.Controls.Add(emailAddtxt);
            tabPage4.Controls.Add(userNameAddtxt);
            tabPage4.Controls.Add(label41);
            tabPage4.Controls.Add(label42);
            tabPage4.Location = new Point(4, 29);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(502, 500);
            tabPage4.TabIndex = 1;
            tabPage4.Text = "Create";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // addUserbtn
            // 
            addUserbtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            addUserbtn.Location = new Point(175, 322);
            addUserbtn.Name = "addUserbtn";
            addUserbtn.Size = new Size(146, 64);
            addUserbtn.TabIndex = 19;
            addUserbtn.Text = "Add";
            addUserbtn.UseVisualStyleBackColor = true;
            addUserbtn.Click += addUserbtn_Click;
            // 
            // emailAddtxt
            // 
            emailAddtxt.Font = new Font("Segoe UI", 12F);
            emailAddtxt.Location = new Point(22, 218);
            emailAddtxt.Name = "emailAddtxt";
            emailAddtxt.Size = new Size(430, 34);
            emailAddtxt.TabIndex = 13;
            emailAddtxt.Text = "\r\n\r\n";
            // 
            // userNameAddtxt
            // 
            userNameAddtxt.Font = new Font("Segoe UI", 12F);
            userNameAddtxt.Location = new Point(18, 73);
            userNameAddtxt.Name = "userNameAddtxt";
            userNameAddtxt.Size = new Size(430, 34);
            userNameAddtxt.TabIndex = 11;
            // 
            // label41
            // 
            label41.AutoSize = true;
            label41.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label41.Location = new Point(18, 187);
            label41.Name = "label41";
            label41.Size = new Size(77, 28);
            label41.TabIndex = 12;
            label41.Text = "E-mail:";
            // 
            // label42
            // 
            label42.AutoSize = true;
            label42.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label42.Location = new Point(18, 42);
            label42.Name = "label42";
            label42.Size = new Size(73, 28);
            label42.TabIndex = 10;
            label42.Text = "Name:";
            // 
            // tabPage5
            // 
            tabPage5.Controls.Add(userEmailUDtxt);
            tabPage5.Controls.Add(userUDtxt);
            tabPage5.Controls.Add(label29);
            tabPage5.Controls.Add(label30);
            tabPage5.Controls.Add(deleteUserbtn);
            tabPage5.Controls.Add(updateUserbtn);
            tabPage5.Location = new Point(4, 29);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(3);
            tabPage5.Size = new Size(502, 500);
            tabPage5.TabIndex = 2;
            tabPage5.Text = "Update/Delete";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // userEmailUDtxt
            // 
            userEmailUDtxt.Font = new Font("Segoe UI", 12F);
            userEmailUDtxt.Location = new Point(30, 234);
            userEmailUDtxt.Name = "userEmailUDtxt";
            userEmailUDtxt.Size = new Size(430, 34);
            userEmailUDtxt.TabIndex = 33;
            userEmailUDtxt.Text = "\r\n\r\n";
            // 
            // userUDtxt
            // 
            userUDtxt.Font = new Font("Segoe UI", 12F);
            userUDtxt.Location = new Point(26, 89);
            userUDtxt.Name = "userUDtxt";
            userUDtxt.Size = new Size(430, 34);
            userUDtxt.TabIndex = 31;
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label29.Location = new Point(26, 203);
            label29.Name = "label29";
            label29.Size = new Size(77, 28);
            label29.TabIndex = 32;
            label29.Text = "E-mail:";
            // 
            // label30
            // 
            label30.AutoSize = true;
            label30.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label30.Location = new Point(26, 58);
            label30.Name = "label30";
            label30.Size = new Size(73, 28);
            label30.TabIndex = 30;
            label30.Text = "Name:";
            // 
            // deleteUserbtn
            // 
            deleteUserbtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            deleteUserbtn.Location = new Point(292, 316);
            deleteUserbtn.Name = "deleteUserbtn";
            deleteUserbtn.Size = new Size(146, 64);
            deleteUserbtn.TabIndex = 29;
            deleteUserbtn.Text = "Delete";
            deleteUserbtn.UseVisualStyleBackColor = true;
            deleteUserbtn.Click += deleteUserbtn_Click;
            // 
            // updateUserbtn
            // 
            updateUserbtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            updateUserbtn.Location = new Point(58, 316);
            updateUserbtn.Name = "updateUserbtn";
            updateUserbtn.Size = new Size(146, 64);
            updateUserbtn.TabIndex = 27;
            updateUserbtn.Text = "Update";
            updateUserbtn.UseVisualStyleBackColor = true;
            updateUserbtn.Click += updateUserbtn_Click;
            // 
            // usersGrid
            // 
            usersGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            usersGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            usersGrid.Location = new Point(8, 51);
            usersGrid.Name = "usersGrid";
            usersGrid.RowHeadersWidth = 51;
            usersGrid.Size = new Size(665, 487);
            usersGrid.TabIndex = 4;
            usersGrid.CellClick += usersGrid_CellClick;
            // 
            // label50
            // 
            label50.AutoSize = true;
            label50.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Underline);
            label50.Location = new Point(8, 9);
            label50.Name = "label50";
            label50.Size = new Size(74, 28);
            label50.TabIndex = 3;
            label50.Text = "Users :";
            // 
            // tabPage6
            // 
            tabPage6.Controls.Add(tabControl2);
            tabPage6.Controls.Add(cateGrid);
            tabPage6.Controls.Add(label47);
            tabPage6.Location = new Point(4, 29);
            tabPage6.Name = "tabPage6";
            tabPage6.Padding = new Padding(3);
            tabPage6.Size = new Size(1220, 551);
            tabPage6.TabIndex = 4;
            tabPage6.Text = "Categories";
            tabPage6.UseVisualStyleBackColor = true;
            // 
            // tabControl2
            // 
            tabControl2.Controls.Add(tabPage7);
            tabControl2.Controls.Add(tabPage8);
            tabControl2.Location = new Point(703, 9);
            tabControl2.Name = "tabControl2";
            tabControl2.SelectedIndex = 0;
            tabControl2.Size = new Size(510, 533);
            tabControl2.TabIndex = 8;
            // 
            // tabPage7
            // 
            tabPage7.Controls.Add(addCatebtn);
            tabPage7.Controls.Add(addCatetxt);
            tabPage7.Controls.Add(label44);
            tabPage7.Location = new Point(4, 29);
            tabPage7.Name = "tabPage7";
            tabPage7.Padding = new Padding(3);
            tabPage7.Size = new Size(502, 500);
            tabPage7.TabIndex = 1;
            tabPage7.Text = "Create";
            tabPage7.UseVisualStyleBackColor = true;
            // 
            // addCatebtn
            // 
            addCatebtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            addCatebtn.Location = new Point(173, 325);
            addCatebtn.Name = "addCatebtn";
            addCatebtn.Size = new Size(146, 64);
            addCatebtn.TabIndex = 20;
            addCatebtn.Text = "Add";
            addCatebtn.UseVisualStyleBackColor = true;
            addCatebtn.Click += addCatebtn_Click;
            // 
            // addCatetxt
            // 
            addCatetxt.Font = new Font("Segoe UI", 12F);
            addCatetxt.Location = new Point(27, 159);
            addCatetxt.Name = "addCatetxt";
            addCatetxt.Size = new Size(430, 34);
            addCatetxt.TabIndex = 11;
            // 
            // label44
            // 
            label44.AutoSize = true;
            label44.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label44.Location = new Point(30, 131);
            label44.Name = "label44";
            label44.Size = new Size(73, 28);
            label44.TabIndex = 10;
            label44.Text = "Name:";
            // 
            // tabPage8
            // 
            tabPage8.Controls.Add(deleteCatebtn);
            tabPage8.Controls.Add(udCatetxt);
            tabPage8.Controls.Add(label46);
            tabPage8.Controls.Add(updateCatebtn);
            tabPage8.Location = new Point(4, 29);
            tabPage8.Name = "tabPage8";
            tabPage8.Padding = new Padding(3);
            tabPage8.Size = new Size(502, 500);
            tabPage8.TabIndex = 2;
            tabPage8.Text = "Update/Delete";
            tabPage8.UseVisualStyleBackColor = true;
            // 
            // deleteCatebtn
            // 
            deleteCatebtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            deleteCatebtn.Location = new Point(278, 316);
            deleteCatebtn.Name = "deleteCatebtn";
            deleteCatebtn.Size = new Size(146, 64);
            deleteCatebtn.TabIndex = 32;
            deleteCatebtn.Text = "Delete";
            deleteCatebtn.UseVisualStyleBackColor = true;
            deleteCatebtn.Click += deleteCatebtn_Click;
            // 
            // udCatetxt
            // 
            udCatetxt.Font = new Font("Segoe UI", 12F);
            udCatetxt.Location = new Point(37, 158);
            udCatetxt.Name = "udCatetxt";
            udCatetxt.Size = new Size(430, 34);
            udCatetxt.TabIndex = 31;
            // 
            // label46
            // 
            label46.AutoSize = true;
            label46.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label46.Location = new Point(37, 127);
            label46.Name = "label46";
            label46.Size = new Size(73, 28);
            label46.TabIndex = 30;
            label46.Text = "Name:";
            // 
            // updateCatebtn
            // 
            updateCatebtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            updateCatebtn.Location = new Point(58, 316);
            updateCatebtn.Name = "updateCatebtn";
            updateCatebtn.Size = new Size(146, 64);
            updateCatebtn.TabIndex = 27;
            updateCatebtn.Text = "Update";
            updateCatebtn.UseVisualStyleBackColor = true;
            updateCatebtn.Click += updateCatebtn_Click;
            // 
            // cateGrid
            // 
            cateGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            cateGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            cateGrid.Location = new Point(8, 51);
            cateGrid.Name = "cateGrid";
            cateGrid.RowHeadersWidth = 51;
            cateGrid.Size = new Size(665, 487);
            cateGrid.TabIndex = 7;
            cateGrid.CellClick += cateGrid_CellClick;
            // 
            // label47
            // 
            label47.AutoSize = true;
            label47.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Underline);
            label47.Location = new Point(8, 9);
            label47.Name = "label47";
            label47.Size = new Size(117, 28);
            label47.TabIndex = 6;
            label47.Text = "Categories:";
            // 
            // taskItemBindingSource
            // 
            taskItemBindingSource.DataSource = typeof(TaskItem);
            // 
            // overdueTimer
            // 
            overdueTimer.Interval = 10;
            overdueTimer.Tick += overdueTimer_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1229, 588);
            Controls.Add(baseTabControl);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            baseTabControl.ResumeLayout(false);
            homeTab.ResumeLayout(false);
            homeTab.PerformLayout();
            crud.ResumeLayout(false);
            readTab.ResumeLayout(false);
            readTab.PerformLayout();
            createTab.ResumeLayout(false);
            createTab.PerformLayout();
            udTab.ResumeLayout(false);
            udTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)homeGrid).EndInit();
            filterTab.ResumeLayout(false);
            filterTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)filterGrid).EndInit();
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)reportGrid).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            tabPage5.ResumeLayout(false);
            tabPage5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)usersGrid).EndInit();
            tabPage6.ResumeLayout(false);
            tabPage6.PerformLayout();
            tabControl2.ResumeLayout(false);
            tabPage7.ResumeLayout(false);
            tabPage7.PerformLayout();
            tabPage8.ResumeLayout(false);
            tabPage8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cateGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)taskItemBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl baseTabControl;
        private TabPage homeTab;
        private TabPage filterTab;
        private TabControl crud;
        private TabPage readTab;
        private TabPage createTab;
        private DataGridView homeGrid;
        private Label label1;
        private Label label2;
        private TextBox readTitletxt;
        private Label label4;
        private TextBox readDesctxt;
        private Label label3;
        private Label label5;
        private DateTimePicker readDatepicker;
        private TabPage udTab;
        private DateTimePicker createDatepicker;
        private Label label6;
        private Label label7;
        private TextBox createDesctxt;
        private Label label8;
        private TextBox createTitletxt;
        private Label label9;
        private ComboBox readStatusbox;
        private ComboBox createStatusbox;
        private BindingSource taskItemBindingSource;
        private Button createbtn;
        private Button deletebtn;
        private Label label13;
        private Button updatebtn;
        private ComboBox udStatusbox;
        private DateTimePicker udDatepicker;
        private Label label10;
        private Label label11;
        private TextBox udDesctxt;
        private TextBox udTitletxt;
        private Label label12;
        private ComboBox readPrioritybox;
        private Label label14;
        private Button resetbtn;
        private Button searchbtn;
        private TextBox searchBar;
        private Label label15;
        private ComboBox createPrioritybox;
        private Label label16;
        private Label label17;
        private ComboBox readCategorybox;
        private ComboBox readUserbox;
        private ComboBox createCategorybox;
        private ComboBox createUserbox;
        private Label label18;
        private Label label19;
        private ComboBox udPrioritybox;
        private Label label22;
        private ComboBox udCategorybox;
        private ComboBox udUserbox;
        private Label label20;
        private Label label21;
        private DataGridView filterGrid;
        private Label label23;
        private Button completedbtn;
        private Button inprogressbtn;
        private Button pendingbtn;
        private Label label24;
        private Button button1;
        private Button descenbtn;
        private Button ascenbtn;
        private Label label25;
        private Button highbtn;
        private Button mediumbtn;
        private Button lowbtn;
        private Label label26;
        private Label label27;
        private ComboBox pagebox;
        private Label pagelabel;
        private Button nextbtn;
        private Button prevbtn;
        private TabPage tabPage1;
        private Button button2;
        private DataGridView reportGrid;
        private Label label28;
        private Button reportbtn;
        private Button overduebtn;
        private System.Windows.Forms.Timer overdueTimer;
        private Button groupPrioritybtn;
        private Button avgTimebtn;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private Label label29;
        private Label label30;
        private ComboBox comboBox3;
        private Label label31;
        private ComboBox comboBox4;
        private DateTimePicker dateTimePicker1;
        private Label label32;
        private Label label33;
        private TextBox udCatetxt;
        private Label label34;
        private TextBox textBox2;
        private Label label35;
        private ComboBox comboBox5;
        private ComboBox comboBox6;
        private Label label36;
        private Label label37;
        private ComboBox comboBox7;
        private Label label38;
        private ComboBox comboBox8;
        private DateTimePicker dateTimePicker2;
        private Label label39;
        private Label label40;
        private DataGridView usersGrid;
        private Label label50;
        private TabControl tabControl1;
        private TabPage tabPage4;
        private Button addUserbtn;
        private TextBox emailAddtxt;
        private TextBox userNameAddtxt;
        private Label label41;
        private Label label42;
        private TabPage tabPage5;
        private TextBox userEmailUDtxt;
        private TextBox userUDtxt;
        private Button deleteUserbtn;
        private Button updateUserbtn;
        private TabPage tabPage6;
        private TabControl tabControl2;
        private TabPage tabPage7;
        private Button deleteCatebtn;
        private TextBox textBox3;
        private TextBox addCatetxt;
        private Label label43;
        private Label label44;
        private TabPage tabPage8;
        private TextBox textBox5;
        private TextBox textBox6;
        private Label label45;
        private Label label46;
        private Button button4;
        private Button updateCatebtn;
        private DataGridView cateGrid;
        private Label label47;
        private Button addCatebtn;
    }
}
