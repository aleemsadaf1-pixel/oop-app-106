using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

// =====================================================================
//  HOSTEL MANAGEMENT SYSTEM — Windows Forms GUI
//  OOP Principles Demonstrated:
//    1) INHERITANCE:  Student & AdminUser inherit from abstract Person
//    2) ENCAPSULATION: Private fields with validated public properties
// =====================================================================


// =============================================================
//  ABSTRACT BASE CLASS — ENCAPSULATION + INHERITANCE
//  - Private fields cannot be accessed directly from outside
//  - Public properties provide controlled, validated access
//  - Virtual / abstract methods allow polymorphic overrides
// =============================================================
abstract class Person
{
    // ------- ENCAPSULATION: private backing fields -------
    private string _firstName = "";
    private string _lastName  = "";
    private string _password  = "";
    private string _gender    = "M";

    // ------- ENCAPSULATION: validated public properties -------
    public string FirstName
    {
        get => _firstName;
        set => _firstName = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("First name is required.")
            : value.Trim();
    }

    public string LastName
    {
        get => _lastName;
        set => _lastName = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Last name is required.")
            : value.Trim();
    }

    public string Password
    {
        get => _password;
        set => _password = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Password is required.")
            : value;
    }

    public string Gender
    {
        get => _gender;
        set
        {
            string v = value?.Trim().ToUpper() ?? "";
            _gender = (v == "M" || v == "F")
                ? v
                : throw new ArgumentException("Gender must be M or F.");
        }
    }

    // Virtual property — derived classes may override
    public virtual string Title => _gender == "M" ? "MR." : "MS.";

    // Abstract method — every derived class must provide its own role
    public abstract string GetRole();

    // Virtual method — derived classes can customise the display name
    public virtual string GetDisplayName() => $"{Title} {FirstName} {LastName}";
}


// =============================================================
//  STUDENT CLASS — INHERITANCE (extends Person)
//  Adds student-specific encapsulated properties and overrides
// =============================================================
class Student : Person                       // <-- INHERITANCE
{
    // ------- ENCAPSULATION: private fields -------
    private string _regNo = "";
    private string _hall  = "";
    private string _room  = "";
    private float  _bill;

    // ------- ENCAPSULATION: validated properties -------
    public string RegistrationNumber
    {
        get => _regNo;
        set => _regNo = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Registration number is required.")
            : value.Trim();
    }

    public string HallName
    {
        get => _hall;
        set => _hall = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Hall name is required.")
            : value.Trim();
    }

    public string RoomNumber
    {
        get => _room;
        set => _room = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Room number is required.")
            : value.Trim();
    }

    public float TotalBill
    {
        get => _bill;
        set => _bill = value >= 0 ? value : 0;
    }

    // INHERITANCE: overriding abstract method from Person
    public override string GetRole() => "Student";

    // INHERITANCE: overriding virtual method from Person
    public override string GetDisplayName()
        => $"{Title} {FirstName} ({RegistrationNumber})";

    // Serialise to pipe-delimited file format
    public override string ToString()
        => $"{RegistrationNumber}|{Password}|{FirstName}|{LastName}|{Gender}|{Title}|{HallName}|{RoomNumber}|{TotalBill}";

    // Deserialise from pipe-delimited file format
    public static Student? Parse(string line)
    {
        try
        {
            if (string.IsNullOrEmpty(line)) return null;
            var p = line.Split('|');
            if (p.Length < 9) return null;
            return new Student
            {
                RegistrationNumber = p[0],
                Password   = p[1],
                FirstName  = p[2],
                LastName   = p[3],
                Gender     = p[4],
                // p[5] = Title — skipped; it is computed from Gender
                HallName   = p[6],
                RoomNumber = p[7],
                TotalBill  = float.TryParse(p[8], out float b) ? b : 0
            };
        }
        catch { return null; }
    }
}


// =============================================================
//  ADMIN CLASS — INHERITANCE (extends Person)
//  Demonstrates polymorphism through method overriding
// =============================================================
class AdminUser : Person                     // <-- INHERITANCE
{
    // ENCAPSULATION: credentials are private and hidden
    private static readonly string _adminUser = "admin";
    private static readonly string _adminPass = "admin@123";

    public AdminUser()
    {
        FirstName = "System";
        LastName  = "Admin";
        Gender    = "M";
        Password  = _adminPass;
    }

    // INHERITANCE: overrides
    public override string GetRole()        => "Administrator";
    public override string GetDisplayName() => "Administrator";
    public override string Title            => "";

    // ENCAPSULATION: validation logic is hidden inside the class
    public static bool Validate(string user, string pass)
        => user == _adminUser && pass == _adminPass;
}


// =============================================================
//  COMPLAINT CLASS — ENCAPSULATION
// =============================================================
class Complaint
{
    // ENCAPSULATION: private backing fields
    private string _regNo = "";
    private string _name  = "";
    private string _msg   = "";
    private string _date  = "";

    public string RegNumber   { get => _regNo; set => _regNo = value ?? ""; }
    public string StudentName { get => _name;  set => _name  = value ?? ""; }
    public string Message     { get => _msg;   set => _msg   = value ?? ""; }
    public string Date        { get => _date;  set => _date  = value ?? ""; }

    public override string ToString()
        => $"{RegNumber}|{StudentName}|{Date}|{Message}";

    public static Complaint? Parse(string line)
    {
        try
        {
            if (string.IsNullOrEmpty(line)) return null;
            var p = line.Split('|');
            if (p.Length < 4) return null;
            return new Complaint
            {
                RegNumber   = p[0],
                StudentName = p[1],
                Date        = p[2],
                Message     = p[3]
            };
        }
        catch { return null; }
    }
}


// =============================================================
//  FILE MANAGER — ENCAPSULATION of all file I/O
//  External code never touches file paths or formats directly
// =============================================================
static class FileManager
{
    // ENCAPSULATION: file names are private constants
    private const string USERS      = "users.txt";
    private const string COMPLAINTS = "complaints.txt";

    public static void SaveStudent(Student s)
    {
        using var w = new StreamWriter(USERS, true);
        w.WriteLine(s.ToString());
    }

    public static bool Exists(string reg)
    {
        if (!File.Exists(USERS)) return false;
        foreach (var l in File.ReadAllLines(USERS))
        {
            var s = Student.Parse(l);
            if (s?.RegistrationNumber == reg) return true;
        }
        return false;
    }

    public static Student? Login(string reg, string pwd)
    {
        if (!File.Exists(USERS)) return null;
        foreach (var l in File.ReadAllLines(USERS))
        {
            var s = Student.Parse(l);
            if (s != null && s.RegistrationNumber == reg && s.Password == pwd)
                return s;
        }
        return null;
    }

    public static Student? FindByReg(string reg)
    {
        if (!File.Exists(USERS)) return null;
        foreach (var l in File.ReadAllLines(USERS))
        {
            var s = Student.Parse(l);
            if (s?.RegistrationNumber == reg) return s;
        }
        return null;
    }

    public static List<Student> AllStudents()
    {
        var list = new List<Student>();
        if (!File.Exists(USERS)) return list;
        foreach (var l in File.ReadAllLines(USERS))
        {
            var s = Student.Parse(l);
            if (s != null) list.Add(s);
        }
        return list;
    }

    public static void Update(Student updated)
    {
        if (!File.Exists(USERS)) return;
        var lines = File.ReadAllLines(USERS);
        using var w = new StreamWriter(USERS, false);
        foreach (var l in lines)
        {
            var s = Student.Parse(l);
            w.WriteLine(s?.RegistrationNumber == updated.RegistrationNumber
                ? updated.ToString() : l);
        }
    }

    public static void SaveComplaint(Complaint c)
    {
        using var w = new StreamWriter(COMPLAINTS, true);
        w.WriteLine(c.ToString());
    }

    public static List<Complaint> GetComplaints(string? reg = null)
    {
        var list = new List<Complaint>();
        if (!File.Exists(COMPLAINTS)) return list;
        foreach (var l in File.ReadAllLines(COMPLAINTS))
        {
            var c = Complaint.Parse(l);
            if (c != null && (reg == null || c.RegNumber == reg))
                list.Add(c);
        }
        return list;
    }
}


// =============================================================
//  MENU DATA — Weekly mess menu and bill calculation
// =============================================================
static class MenuData
{
    public static readonly (string Day, string Lunch, int LunchPrice,
                            string Dinner, int DinnerPrice)[] Items =
    {
        ("Monday",    "Achar Chicken",   130, "Daal Chawal",      110),
        ("Tuesday",   "Chicken Roast",   160, "Chicken Jalfraze", 130),
        ("Wednesday", "Chicken Biryani", 150, "Chicken Haleem",    90),
        ("Thursday",  "Channay",         100, "Surprise",         180),
        ("Friday",    "Chinese Rice",    150, "Vegetables",       100),
        ("Saturday",  "Chicken Aloo",    150, "Curry Pakora",     110),
        ("Sunday",    "Aloo Paratha",    120, "Channay Anda",     130),
    };

    public static float GetPrice(string day, string time)
    {
        day  = day.ToLower();
        time = time.ToLower();
        foreach (var m in Items)
            if (m.Day.ToLower() == day)
                return time == "lunch" ? m.LunchPrice : m.DinnerPrice;
        return 0;
    }
}


// =============================================================
//  MAIN FORM — GUI (Windows Forms)
//  Uses a panel-based approach: one content panel is cleared
//  and rebuilt for every "screen".
// =============================================================
class HostelForm : Form
{
    // ------- UI state -------
    private readonly Panel  _header;
    private readonly Label  _headerLbl;
    private readonly Panel  _content;
    private Student?        _loggedIn;
    private int             _y;            // vertical cursor for placing controls

    // ------- Colours -------
    private static readonly Color Green   = Color.FromArgb(39, 174, 96);
    private static readonly Color BgColor = Color.FromArgb(250, 250, 255);

    // ======================== CONSTRUCTOR ========================
    public HostelForm()
    {
        Text            = "Hostel Management System";
        Size            = new Size(720, 620);
        StartPosition   = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox     = false;
        BackColor       = BgColor;

        // Green header bar
        _header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Green };
        _headerLbl = new Label
        {
            Text      = "HOSTEL MANAGEMENT SYSTEM",
            Font      = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.White,
            Dock      = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        };
        _header.Controls.Add(_headerLbl);
        Controls.Add(_header);

        // Scrollable content area
        _content = new Panel
        {
            Location   = new Point(0, 56),
            Size       = new Size(720, 520),
            AutoScroll = true,
            BackColor  = BgColor
        };
        Controls.Add(_content);

        ShowMainMenu();
    }

    // ==================== UI HELPER METHODS =====================

    private void ClearScreen(string title = "")
    {
        _content.Controls.Clear();
        _y = 20;
        if (title != "") AddTitle(title);
    }

    private Label AddTitle(string text)
    {
        var l = new Label
        {
            Text      = text,
            Location  = new Point(30, _y),
            AutoSize  = true,
            Font      = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Green
        };
        _content.Controls.Add(l);
        _y += 42;
        return l;
    }

    private Label AddLabel(string text, bool bold = false)
    {
        var l = new Label
        {
            Text      = text,
            Location  = new Point(30, _y),
            AutoSize  = true,
            Font      = new Font("Segoe UI", 10, bold ? FontStyle.Bold : FontStyle.Regular),
            ForeColor = Color.FromArgb(50, 50, 50)
        };
        _content.Controls.Add(l);
        _y += 26;
        return l;
    }

    private TextBox AddTextBox(string label, bool password = false)
    {
        AddLabel(label);
        var t = new TextBox
        {
            Location    = new Point(30, _y),
            Size        = new Size(320, 28),
            Font        = new Font("Segoe UI", 10),
            BorderStyle = BorderStyle.FixedSingle
        };
        if (password) t.PasswordChar = '\u25CF';   // ●
        _content.Controls.Add(t);
        _y += 36;
        return t;
    }

    private ComboBox AddComboBox(string label, string[] items)
    {
        AddLabel(label);
        var c = new ComboBox
        {
            Location      = new Point(30, _y),
            Size          = new Size(320, 28),
            Font          = new Font("Segoe UI", 10),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        c.Items.AddRange(items);
        if (c.Items.Count > 0) c.SelectedIndex = 0;
        _content.Controls.Add(c);
        _y += 36;
        return c;
    }

    private Button AddButton(string text, EventHandler click, bool primary = true)
    {
        var b = new Button
        {
            Text      = text,
            Location  = new Point(30, _y),
            Size      = new Size(220, 38),
            Font      = new Font("Segoe UI", 10, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            BackColor = primary ? Green : Color.FromArgb(180, 180, 180),
            ForeColor = primary ? Color.White : Color.Black,
            Cursor    = Cursors.Hand
        };
        b.FlatAppearance.BorderSize = 0;
        b.Click += click;
        _content.Controls.Add(b);
        _y += 48;
        return b;
    }

    private DataGridView AddGrid(string[] columns, int height = 200)
    {
        var g = new DataGridView
        {
            Location            = new Point(30, _y),
            Size                = new Size(640, height),
            ReadOnly            = true,
            AllowUserToAddRows  = false,
            AllowUserToDeleteRows = false,
            BackgroundColor     = Color.White,
            BorderStyle         = BorderStyle.FixedSingle,
            RowHeadersVisible   = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            Font                = new Font("Segoe UI", 9),
            SelectionMode       = DataGridViewSelectionMode.FullRowSelect
        };
        g.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 9, FontStyle.Bold);
        g.ColumnHeadersDefaultCellStyle.BackColor  = Green;
        g.ColumnHeadersDefaultCellStyle.ForeColor  = Color.White;
        g.EnableHeadersVisualStyles                = false;
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 255, 240);

        foreach (var col in columns)
            g.Columns.Add(col, col);

        _content.Controls.Add(g);
        _y += height + 10;
        return g;
    }

    private void AddSpacer(int h = 10) { _y += h; }

    private static void ShowInfo(string text)
        => MessageBox.Show(text, "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private static void ShowError(string text)
        => MessageBox.Show(text, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


    // ======================= SCREENS ============================

    // ---------- MAIN MENU ----------
    private void ShowMainMenu()
    {
        ClearScreen("Welcome to Hostel Management!");
        AddSpacer(5);
        AddLabel("Please select an option below:", true);
        AddSpacer(5);
        AddButton("Sign Up",          (s, e) => ShowSignUp());
        AddButton("Login",            (s, e) => ShowLogin());
        AddButton("Change Password",  (s, e) => ShowChangePassword());
        AddButton("Admin Login",      (s, e) => ShowAdminLogin());
        AddButton("Exit",             (s, e) => Close(), false);
    }

    // ---------- SIGN UP ----------
    private void ShowSignUp()
    {
        ClearScreen("Sign Up - Create Your Account");
        var fn   = AddTextBox("First Name:");
        var ln   = AddTextBox("Last Name:");
        var gen  = AddComboBox("Gender:", new[] { "M", "F" });
        var hall = AddTextBox("Hostel Name:");
        var room = AddTextBox("Room Number:");
        var reg  = AddTextBox("Registration Number:");
        var pwd  = AddTextBox("Password:", true);
        AddSpacer(5);

        AddButton("Sign Up", (s, e) =>
        {
            try
            {
                if (FileManager.Exists(reg.Text.Trim()))
                { ShowError("This registration number is already registered!"); return; }

                var student = new Student
                {
                    FirstName          = fn.Text,
                    LastName           = ln.Text,
                    Gender             = gen.SelectedItem?.ToString() ?? "M",
                    HallName           = hall.Text,
                    RoomNumber         = room.Text,
                    RegistrationNumber = reg.Text,
                    Password           = pwd.Text,
                    TotalBill          = 0
                };

                FileManager.SaveStudent(student);
                ShowInfo("Congratulations! Account created successfully.\nYou can now login.");
                ShowMainMenu();
            }
            catch (ArgumentException ex) { ShowError(ex.Message); }
            catch (Exception ex)         { ShowError("Error: " + ex.Message); }
        });

        AddButton("Back", (s, e) => ShowMainMenu(), false);
    }

    // ---------- LOGIN ----------
    private void ShowLogin()
    {
        ClearScreen("Login - Welcome Back!");
        var reg = AddTextBox("Registration Number:");
        var pwd = AddTextBox("Password:", true);
        AddSpacer(5);

        AddButton("Login", (s, e) =>
        {
            var student = FileManager.Login(reg.Text.Trim(), pwd.Text);
            if (student != null)
            {
                _loggedIn = student;
                // POLYMORPHISM: GetDisplayName() is called on a Student object
                // but defined virtually in the Person base class
                ShowInfo($"Welcome back, {student.GetDisplayName()}!\nRole: {student.GetRole()}");
                ShowHomePage();
            }
            else
            {
                ShowError("Wrong registration number or password!");
            }
        });

        AddButton("Back", (s, e) => ShowMainMenu(), false);
    }

    // ---------- CHANGE PASSWORD ----------
    private void ShowChangePassword()
    {
        ClearScreen("Change Password");
        AddLabel("Verify your identity to reset your password.");
        AddSpacer(5);
        var reg   = AddTextBox("Registration Number:");
        var fname = AddTextBox("Your First Name (verification):");
        var hall  = AddTextBox("Your Hostel Name (verification):");
        var room  = AddTextBox("Your Room Number (verification):");
        var np    = AddTextBox("New Password:", true);
        var cp    = AddTextBox("Confirm Password:", true);
        AddSpacer(5);

        AddButton("Change Password", (s, e) =>
        {
            var student = FileManager.FindByReg(reg.Text.Trim());
            if (student == null)  { ShowError("Student not found!");        return; }
            if (fname.Text.Trim() != student.FirstName)
                                  { ShowError("Wrong first name!");         return; }
            if (hall.Text.Trim()  != student.HallName)
                                  { ShowError("Wrong hostel name!");        return; }
            if (room.Text.Trim()  != student.RoomNumber)
                                  { ShowError("Wrong room number!");        return; }
            if (np.Text != cp.Text)
                                  { ShowError("Passwords do not match!");   return; }
            if (string.IsNullOrWhiteSpace(np.Text))
                                  { ShowError("Password cannot be empty!"); return; }

            student.Password = np.Text;
            FileManager.Update(student);
            ShowInfo("Password changed successfully!\nYou can now login with your new password.");
            ShowMainMenu();
        });

        AddButton("Back", (s, e) => ShowMainMenu(), false);
    }

    // ---------- HOME PAGE (after student login) ----------
    private void ShowHomePage()
    {
        ClearScreen($"Welcome, {_loggedIn!.GetDisplayName()}!");
        AddSpacer(5);
        AddLabel($"Role: {_loggedIn.GetRole()}   |   Hall: {_loggedIn.HallName}   |   Room: {_loggedIn.RoomNumber}", true);
        AddSpacer(10);
        AddButton("Check Menu",       (s, e) => ShowMenu());
        AddButton("Confirm Haazri",   (s, e) => ShowHaazri());
        AddButton("Mess Total",       (s, e) => ShowMessTotal());
        AddButton("Complaints",       (s, e) => ShowComplaints());
        AddButton("Logout",           (s, e) => { _loggedIn = null; ShowMainMenu(); }, false);
    }

    // ---------- WEEKLY MENU ----------
    private void ShowMenu()
    {
        ClearScreen("Weekly Mess Menu");
        var g = AddGrid(new[] { "Day", "Lunch", "Price (Rs)", "Dinner", "Price (Rs)" }, 220);
        foreach (var m in MenuData.Items)
            g.Rows.Add(m.Day, m.Lunch, m.LunchPrice, m.Dinner, m.DinnerPrice);
        AddSpacer(5);
        AddButton("Back", (s, e) => ShowHomePage(), false);
    }

    // ---------- HAAZRI (Attendance) ----------
    private void ShowHaazri()
    {
        ClearScreen("Record Your Haazri");
        var days = MenuData.Items.Select(m => m.Day).ToArray();
        var day  = AddComboBox("Select Day:", days);
        var time = AddComboBox("Select Meal:", new[] { "Lunch", "Dinner" });
        var qty  = AddTextBox("Quantity:");
        AddSpacer(5);

        AddButton("Record Haazri", (s, e) =>
        {
            if (!int.TryParse(qty.Text, out int q) || q <= 0)
            { ShowError("Please enter a valid quantity!"); return; }

            float price = MenuData.GetPrice(day.SelectedItem!.ToString()!,
                                            time.SelectedItem!.ToString()!);
            float bill = price * q;
            _loggedIn!.TotalBill += bill;
            FileManager.Update(_loggedIn);
            ShowInfo($"Haazri recorded!\n\nMeal: {day.SelectedItem} {time.SelectedItem}" +
                     $"\nQuantity: {q}\nBill: Rs {bill}");
        });

        AddButton("Back", (s, e) => ShowHomePage(), false);
    }

    // ---------- MESS TOTAL ----------
    private void ShowMessTotal()
    {
        ClearScreen("Your Mess Bill");
        AddSpacer(10);
        AddLabel($"Student: {_loggedIn!.GetDisplayName()}", true);
        AddSpacer(5);
        AddTitle($"Total Bill: Rs {_loggedIn.TotalBill}");
        AddSpacer(10);
        AddButton("Back", (s, e) => ShowHomePage(), false);
    }

    // ---------- COMPLAINTS ----------
    private void ShowComplaints()
    {
        ClearScreen("Complaints");

        var complaints = FileManager.GetComplaints(_loggedIn!.RegistrationNumber);
        if (complaints.Count > 0)
        {
            AddLabel("Your Complaints:", true);
            var g = AddGrid(new[] { "Date", "Complaint" }, 150);
            foreach (var c in complaints)
                g.Rows.Add(c.Date, c.Message);
        }
        else
        {
            AddLabel("You have no complaints yet.");
        }

        AddSpacer(10);
        AddLabel("Submit a New Complaint:", true);
        var msg = AddTextBox("Your complaint:");
        AddSpacer(5);

        AddButton("Submit Complaint", (s, e) =>
        {
            if (string.IsNullOrWhiteSpace(msg.Text))
            { ShowError("Please enter your complaint!"); return; }

            FileManager.SaveComplaint(new Complaint
            {
                RegNumber   = _loggedIn.RegistrationNumber,
                StudentName = _loggedIn.FirstName,
                Message     = msg.Text.Trim(),
                Date        = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            });
            ShowInfo("Complaint submitted successfully!");
            ShowComplaints();   // refresh the screen
        });

        AddButton("Back", (s, e) => ShowHomePage(), false);
    }

    // ---------- ADMIN LOGIN ----------
    private void ShowAdminLogin()
    {
        ClearScreen("Admin Login");
        var usr = AddTextBox("Username:");
        var pwd = AddTextBox("Password:", true);
        AddSpacer(5);

        AddButton("Admin Login", (s, e) =>
        {
            // ENCAPSULATION: AdminUser.Validate hides the actual credentials
            if (AdminUser.Validate(usr.Text, pwd.Text))
                ShowAdminPanel();
            else
                ShowError("Invalid admin credentials!");
        });

        AddButton("Back", (s, e) => ShowMainMenu(), false);
    }

    // ---------- ADMIN PANEL ----------
    private void ShowAdminPanel()
    {
        ClearScreen("Admin Panel");
        AddSpacer(5);
        AddLabel("Manage the hostel system:", true);
        AddSpacer(5);
        AddButton("View All Students",       (s, e) => ShowAllStudents());
        AddButton("Reset Student Password",  (s, e) => ShowResetPassword());
        AddButton("Clear Student Bill",      (s, e) => ShowClearBill());
        AddButton("View All Complaints",     (s, e) => ShowAllComplaints());
        AddButton("Back to Main Menu",       (s, e) => ShowMainMenu(), false);
    }

    // ---------- VIEW ALL STUDENTS ----------
    private void ShowAllStudents()
    {
        ClearScreen("All Registered Students");
        var students = FileManager.AllStudents();

        if (students.Count == 0)
        {
            AddLabel("No students registered yet.");
        }
        else
        {
            var g = AddGrid(new[] { "Reg No", "Name", "Hall", "Room", "Bill (Rs)" }, 280);
            foreach (var st in students)
                g.Rows.Add(st.RegistrationNumber,
                           $"{st.FirstName} {st.LastName}",
                           st.HallName, st.RoomNumber, st.TotalBill);
        }

        AddSpacer(5);
        AddButton("Back", (s, e) => ShowAdminPanel(), false);
    }

    // ---------- RESET STUDENT PASSWORD ----------
    private void ShowResetPassword()
    {
        ClearScreen("Reset Student Password");
        var reg = AddTextBox("Student Registration Number:");
        var np  = AddTextBox("New Password:", true);
        AddSpacer(5);

        AddButton("Reset Password", (s, e) =>
        {
            var student = FileManager.FindByReg(reg.Text.Trim());
            if (student == null)
            { ShowError("Student not found!"); return; }
            if (string.IsNullOrWhiteSpace(np.Text))
            { ShowError("Password cannot be empty!"); return; }

            student.Password = np.Text;
            FileManager.Update(student);
            ShowInfo($"Password reset for {student.GetDisplayName()}!");
        });

        AddButton("Back", (s, e) => ShowAdminPanel(), false);
    }

    // ---------- CLEAR STUDENT BILL ----------
    private void ShowClearBill()
    {
        ClearScreen("Clear Student Bill");
        var reg = AddTextBox("Student Registration Number:");
        AddSpacer(5);

        AddButton("Clear Bill", (s, e) =>
        {
            var student = FileManager.FindByReg(reg.Text.Trim());
            if (student == null)
            { ShowError("Student not found!"); return; }

            student.TotalBill = 0;
            FileManager.Update(student);
            ShowInfo($"Bill cleared for {student.GetDisplayName()}!");
        });

        AddButton("Back", (s, e) => ShowAdminPanel(), false);
    }

    // ---------- VIEW ALL COMPLAINTS ----------
    private void ShowAllComplaints()
    {
        ClearScreen("All Complaints");
        var complaints = FileManager.GetComplaints();

        if (complaints.Count == 0)
        {
            AddLabel("No complaints submitted yet.");
        }
        else
        {
            var g = AddGrid(new[] { "Student", "Reg No", "Date", "Complaint" }, 300);
            foreach (var c in complaints)
                g.Rows.Add(c.StudentName, c.RegNumber, c.Date, c.Message);
        }

        AddSpacer(5);
        AddButton("Back", (s, e) => ShowAdminPanel(), false);
    }
}


// =============================================================
//  PROGRAM ENTRY POINT
// =============================================================
static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new HostelForm());
    }
}
